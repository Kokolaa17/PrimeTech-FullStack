import { Component, computed, inject, input, OnInit, signal } from "@angular/core";
import { FormBuilder, ReactiveFormsModule, Validators } from "@angular/forms";
import { ApiConnectionService } from "../../Services/api-connection-service";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-add-category-page",
  imports: [ReactiveFormsModule, TranslateModule],
  templateUrl: "./add-category-page.html",
  styleUrl: "./add-category-page.scss",
})
export class AddCategoryPage implements OnInit {
  private readonly _fb = inject(FormBuilder);
  private readonly _http = inject(ApiConnectionService);

  categoryAddMessage = signal("");
  categoryAddStatus = signal<boolean | null>(null);
  categories = signal<any[]>([]);
  selectedCategoryId: number | null = null;

  resolvedData = input<any[] | undefined>(undefined, { alias: "categories" });

  categoryForm = this._fb.group({
    name: ["", [Validators.required, Validators.minLength(2)]],
    image: ["", [Validators.pattern("https?://.+")]],
  });

  imagePreview = computed(() => {
    const url = this.categoryForm.get("image")?.value;
    return url?.trim() || null;
  });

  ngOnInit(): void {
    const data = this.resolvedData();
    if (data) {
      this.categories.set(data);
    }
  }

  onImageError(): void {
    this.categoryForm.get("image")?.setValue("");
  }

  onSubmit(): void {
    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }

    const formData = {
      id: this.selectedCategoryId!,
      name: this.categoryForm.value.name ?? "",
      image: this.categoryForm.value.image ?? "",
    };

    if (this.selectedCategoryId !== null) {
      this._http.editCategory(this.selectedCategoryId, formData).subscribe({
        next: (res: any) => {
          if (!res.success) {
            this.categoryAddMessage.set(
              res.message === "Category with this name already exists."
                ? "addCategory.messages.alreadyExists"
                : "addCategory.messages.genericError"
            );
            this.categoryAddStatus.set(false);
            setTimeout(() => {
              this.categoryAddStatus.set(null);
              this.categoryAddMessage.set("");
            }, 3000);
            return;
          }
          this.categoryAddStatus.set(true);
          this.categoryAddMessage.set("addCategory.messages.updateSuccess");
          this.selectedCategoryId = null;
          this.categoryForm.reset();
          this.getCategories();
          setTimeout(() => {
            this.categoryAddStatus.set(null);
            this.categoryAddMessage.set("");
          }, 3000);
        },
        error: () => {
          this.categoryAddStatus.set(false);
          this.categoryAddMessage.set("addCategory.messages.genericError");
          setTimeout(() => {
            this.categoryAddStatus.set(null);
            this.categoryAddMessage.set("");
          }, 3000);
        },
      });
    } else {
      this._http.addCategory(formData).subscribe({
        next: (res: any) => {
          if (!res.success) {
            this.categoryAddMessage.set(
              res.message === "Category with this name already exists."
                ? "addCategory.messages.alreadyExists"
                : "addCategory.messages.genericError"
            );
            this.categoryAddStatus.set(false);
            setTimeout(() => {
              this.categoryAddStatus.set(null);
              this.categoryAddMessage.set("");
            }, 3000);
            return;
          }
          this.categoryAddStatus.set(true);
          this.categoryAddMessage.set("addCategory.messages.success");
          this.categoryForm.reset();
          this.getCategories();
          setTimeout(() => {
            this.categoryAddStatus.set(null);
            this.categoryAddMessage.set("");
          }, 3000);
        },
        error: () => {
          this.categoryAddStatus.set(false);
          this.categoryAddMessage.set("addCategory.messages.genericError");
        },
      });
    }
  }

  getCategories(): void {
    this._http.getAllCategories().subscribe({
      next: (res: any) => this.categories.set(res.data),
      error: (err) => console.log(err),
    });
  }

  onCardImageError(event: Event): void {
    const img = event.target as HTMLImageElement;
    img.style.display = "none";
  }

  onEdit(cat: any): void {
    this.selectedCategoryId = cat.id;
    this.categoryForm.patchValue({
      name: cat.name,
      image: cat.image ?? "",
    });
    window.scrollTo({ top: 0, behavior: "smooth" });
  }

  onDelete(id: number): void {
    if (!confirm("Delete this category?")) return;
    this._http.deleteCategory(id).subscribe({
      next: () => this.categories.update((list) => list.filter((c) => c.id !== id)),
      error: (err) => console.error(err),
    });
  }
}