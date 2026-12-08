import { Component, inject, signal, computed, OnInit, OnDestroy } from '@angular/core';
import { CommonModule, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { ApiConnectionService } from '../../Services/api-connection-service';
import { ModalService } from '../../Services/modal-service';

export interface ProductFilters {
  search?: string;
  categoryId?: number;
  brandId?: number;
  minPrice?: number;
  maxPrice?: number;
  inStock?: boolean;
  minRating?: number;
  sortBy?: string;
  page?: number;
  pageSize?: number;
}

export interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  oldPrice: number | null;
  discountPrice?: number;
  categoryId: number;
  categoryName: string;
  brandId: number;
  brandName: string;
  stock: number;
  warrantyMonths: number;
  images: string[];
  thumbnailURL?: string;
  averageRating: number;
  reviewsCount: number;
  salesCount: number;
  status: string;
  createdAt: string;
}

export const SORT_OPTIONS = [
  { label: 'Default',           value: '' },
  { label: 'Price: Low → High', value: 'price_asc' },
  { label: 'Price: High → Low', value: 'price_desc' },
  { label: 'Newest First',      value: 'newest' },
  { label: 'Top Rated',         value: 'top_rated' },
  { label: 'Most Popular',      value: 'most_popular' },
];

@Component({
  selector: 'app-shop',
  standalone: true,
  imports: [CommonModule, FormsModule, DecimalPipe],
  templateUrl: './shop-page.html',
  styleUrl: './shop-page.scss',
})
export class shopPage implements OnInit, OnDestroy {
  private readonly _http = inject(ApiConnectionService);
  private readonly _modal = inject(ModalService);
  private readonly _router = inject(Router);
  private readonly _route = inject(ActivatedRoute);
  private readonly _destroy$ = new Subject<void>();

  products = signal<Product[]>([]);
  categories = signal<any[]>([]);
  brands = signal<any[]>([]);
  loading = signal(false);
  totalCount = signal(0);

  filters = signal<ProductFilters>({
    page: 1,
    pageSize: 12, 
    sortBy: '',
  });

  // სექციების გახსნა/დაკეტვა
  openSections = signal<Record<string, boolean>>({
    sort: true,
    category: true,
    brand: false,
    price: false,
    rating: false,
    toggles: true, 
  });

  readonly sortOptions = SORT_OPTIONS;
  readonly pageSizes = [12, 24, 48];
  readonly ratingOptions = [1, 2, 3, 4];

  totalPages = computed(() => {
    const total = this.totalCount();
    const size = this.filters().pageSize ?? 12;
    return Math.ceil(total / size);
  });

  pageNumbers = computed(() => {
    const pages = this.totalPages();
    return Array.from({ length: pages }, (_, i) => i + 1);
  });

  addToCartErrors = signal<Map<number, string>>(new Map());
  addToCartSuccess = signal<Map<number, string>>(new Map());

  ngOnInit(): void {
    this._route.queryParams
      .pipe(takeUntil(this._destroy$))
      .subscribe(params => {
        this.filters.update(f => ({
          ...f,
          search: params['search'] || undefined,
          categoryId: params['category'] ? +params['category'] : undefined,
          page: 1 
        }));

        if (params['category']) {
          this.openSections.update(s => ({ ...s, category: true }));
        }

        this.loadMetadata();
        this.loadProducts();
      });
  }

  ngOnDestroy(): void {
    this._destroy$.next();
    this._destroy$.complete();
  }

  private loadMetadata(): void {
    this._http.getAllCategories?.().subscribe((res: any) => this.categories.set(res?.data ?? res ?? []));
    this._http.getAllBrands?.().subscribe((res: any) => this.brands.set(res?.data ?? res ?? []));
  }

  updateFilterField(field: keyof ProductFilters, value: any): void {
    this.filters.update(f => ({ ...f, [field]: value }));
  }

  loadProducts(): void {
    this.loading.set(true);
    this._http.getAllProducts(this.filters()).subscribe({
      next: (res: any) => {
        const rawData = res?.data?.data ?? [];
        this.products.set(rawData);
        this.totalCount.set(res?.data?.totalCount ?? 0);
        
        this.filters.update(f => ({
          ...f,
          page: res?.data?.page ?? f.page ?? 1
        }));

        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

  onFilterChange(): void {
    this.filters.update(f => ({ ...f, page: 1 }));
    this.loadProducts();
  }

  changePageSize(size: number): void {
    this.filters.update(f => ({ ...f, pageSize: size, page: 1 }));
    this.loadProducts();
  }

  toggleSection(key: string): void {
    this.openSections.update(s => ({ ...s, [key]: !s[key] }));
  }

  setCategory(id: number | undefined): void {
    this.filters.update(f => ({ ...f, categoryId: id, page: 1 }));
    this.loadProducts();
  }

  setBrand(id: number | undefined): void {
    this.filters.update(f => ({ ...f, brandId: id, page: 1 }));
    this.loadProducts();
  }

  setRating(val: number | undefined): void {
    this.filters.update(f => ({ ...f, minRating: val, page: 1 }));
    this.loadProducts();
  }

  setSort(val: string): void {
    this.filters.update(f => ({ ...f, sortBy: val || undefined }));
    this.loadProducts();
  }

  setPage(page: number): void {
    if (page < 1 || page > this.totalPages()) return;
    this.filters.update(f => ({ ...f, page: page }));
    this.loadProducts();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  clearFilters(): void {
    this.filters.set({ page: 1, pageSize: 12, sortBy: '' });

    this._router.navigate([], {
      relativeTo: this._route,
      queryParams: {},
      replaceUrl: true
    });

    this.loadProducts();
  }

  effectivePrice(p: Product): number {
    return p.discountPrice && p.discountPrice > 0 ? p.discountPrice : p.price;
  }

  getDiscountPercent(p: Product): number {
    const old = p.oldPrice ?? p.price;
    const cur = p.discountPrice && p.discountPrice > 0 ? p.discountPrice : p.price;
    if (!old || old <= cur) return 0;
    return Math.round(((old - cur) / old) * 100);
  }

  getStars(rating: number): string {
    const full = Math.round(rating ?? 0);
    return '★'.repeat(full) + '☆'.repeat(5 - full);
  }

  isNew(createdAt: string): boolean {
    const days = (Date.now() - new Date(createdAt).getTime()) / 86_400_000;
    return days < 7;
  }

  goToDetails(id: number): void {
    this._router.navigate(['/product', id]);
  }

  addToCart(productId: number): void {
    const userId = this._modal.loggedInUserId();
    if (!userId) {
      this._modal.openLogInModal();
      return;
    }

    this._http.addToCart(userId, productId).subscribe({
      next: (res: any) => {
        if (res.success) {
          this._modal.openCartModal();
          this._modal.triggerCartRefresh();
          this.addToCartSuccess.update(m => new Map(m).set(productId, 'added'));
          setTimeout(() => {
            this.addToCartSuccess.update(m => { const n = new Map(m); n.delete(productId); return n; });
          }, 2000);
        } else {
          this.addToCartErrors.update(m => new Map(m).set(productId, res.message ?? 'Failed'));
        }
      },
      error: (err) => {
        this.addToCartErrors.update(m => new Map(m).set(productId, err.error?.message ?? 'Error'));
      },
    });
  }
}