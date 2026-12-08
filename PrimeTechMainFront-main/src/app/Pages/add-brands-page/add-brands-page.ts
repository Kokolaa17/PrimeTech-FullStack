import { Component, inject, input, OnInit, signal } from "@angular/core";
import { FormBuilder, Validators, ReactiveFormsModule } from "@angular/forms";
import { ApiConnectionService } from "../../Services/api-connection-service";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-add-brands-page",
  standalone: true,
  imports: [ReactiveFormsModule, TranslateModule],
  templateUrl: "./add-brands-page.html",
  styleUrl: "./add-brands-page.scss",
})
export class AddBrandsPage implements OnInit {
  private readonly _fb = inject(FormBuilder);
  private readonly _http = inject(ApiConnectionService);

  brandAddMessage = signal("");
  brandAddStatus = signal<boolean | null>(null);
  brands = signal<any[]>([]);
  selectedBrandId: number | null = null;

  resolvedData = input<any[] | undefined>(undefined, {
    alias: "brands",
  });

  brandForm = this._fb.group({
    name: ["", [Validators.required, Validators.minLength(2)]],
  });

  ngOnInit(): void {
    const data = this.resolvedData();
    if (data) {
      this.brands.set(data);
    }
  }

  onSubmit(): void {
    if (this.brandForm.invalid) {
      this.brandForm.markAllAsTouched();
      return;
    }

    const brandName = (this.brandForm.value.name ?? "").trim();

    const isDuplicate = this.brands().some(brand => 
      brand.name.toLowerCase() === brandName.toLowerCase() && brand.id !== this.selectedBrandId
    );

    if (isDuplicate) {
      this.showNotification(false, "addBrand.messages.alreadyExists");
      return;
    }

    if (this.selectedBrandId !== null) {
      const updatePayload = {
        id: this.selectedBrandId,
        name: brandName,
      };

      this._http.editBrand(this.selectedBrandId, updatePayload).subscribe({
        next: () => {
          this.showNotification(true, "addBrand.messages.updateSuccess");
          this.selectedBrandId = null;
          this.brandForm.reset();
          this.getBrands();
        },
        error: (err) => {
          const errorMsg = err.status === 409 || err.error?.message?.includes('exist') 
            ? "addBrand.messages.alreadyExists" 
            : "addBrand.messages.updateError";
            
          this.showNotification(false, errorMsg);
        },
      });
    } else {
      const createPayload = { name: brandName };

      this._http.addBrand(createPayload).subscribe({
        next: () => {
          this.showNotification(true, "addBrand.messages.addSuccess");
          this.brandForm.reset();
          this.getBrands();
        },
        error: (err) => {
          const errorMsg = err.status === 409 || err.error?.message?.includes('exist') 
            ? "addBrand.messages.alreadyExists" 
            : "addBrand.messages.addError";

          this.showNotification(false, errorMsg);
        },
      });
    }
  }

  private showNotification(status: boolean, messageKey: string): void {
    this.brandAddStatus.set(status);
    this.brandAddMessage.set(messageKey);

    setTimeout(() => {
      this.brandAddStatus.set(null);
      this.brandAddMessage.set("");
    }, 3000);
  }

  getBrands(): void {
    this._http.getAllBrands().subscribe({
      next: (res: any) => {
        this.brands.set(res.data || res);
      },
      error: (err) => console.error(err),
    });
  }

  onEdit(brand: any): void {
    this.selectedBrandId = brand.id;
    this.brandForm.patchValue({
      name: brand.name,
    });

    window.scrollTo({
      top: 0,
      behavior: "smooth",
    });
  }

  onDelete(id: number): void {
    if (!confirm("Delete this brand?")) return;

    this._http.deleteBrand(id).subscribe({
      next: () => {
        this.brands.update((list) => list.filter((b) => b.id !== id));
        if (this.selectedBrandId === id) {
          this.selectedBrandId = null;
          this.brandForm.reset();
        }
      },
      error: (err) => console.error(err),
    });
  }
}