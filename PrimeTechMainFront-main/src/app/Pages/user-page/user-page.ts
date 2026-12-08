import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { CurrencyPipe, DecimalPipe, DatePipe, NgClass } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';
import { CookieService } from 'ngx-cookie-service';

import { UpdateUserInterface } from '../../Interfaces/update-user-interface';
import { ModalService } from '../../Services/modal-service';
import { ApiConnectionService } from '../../Services/api-connection-service';
import { Product } from '../shop-page/shop-page';

const ORDER_STATUS = {
  PENDING: 0,
  PAID: 1,
  SHIPPED: 2,
  DELIVERED: 3,
  CANCELLED: 4,
  COMPLETED: 5,
} as const;

@Component({
  selector: 'app-user-page',
  imports: [RouterModule, TranslateModule, ReactiveFormsModule, DatePipe, NgClass, DecimalPipe],
  templateUrl: './user-page.html',
  styleUrl: './user-page.scss',
})
export class UserPage implements OnInit {
  // ── Services ──────────────────────────────────────────────────
  private readonly _router = inject(Router);
  private readonly _activatedR = inject(ActivatedRoute);
  private readonly _modalService = inject(ModalService);
  private readonly _cookieService = inject(CookieService);
  private readonly _http = inject(ApiConnectionService);
  private readonly _modal = inject(ModalService)

  // ── Streams & Data Signals ────────────────────────────────────
  public allProducts = toSignal(
    this._http.getAllProducts().pipe(map((res: any) => res.data.data)),
    { initialValue: [] }
  );

  public userProfile = signal<any | null>(null);
  public pendingOrders  = signal<any[]>([]);
  public paidOrders     = signal<any[]>([]);
  public shippedOrders  = signal<any[]>([]);
  addToCartErrors = signal<Map<number, string>>(new Map());
  addToCartSuccess = signal<Map<number, string>>(new Map());

  public myOrders = computed(() => this.userProfile()?.orders ?? []);

  public lowStockProducts = computed(() =>
    this.allProducts().filter((product: any) => product.stock <= 10)
  );

  public isEditUserModalOpen  = computed(() => this._modalService.isEditUserModalOpen());
  public isDepositModalOpen   = computed(() => this._modalService.isDepositModalOpen());

  public managerNotifCount = computed(() =>
    this.pendingOrders().length +
    this.paidOrders().length +
    this.lowStockProducts().length
  );

  public myOrderNotifications = computed(() =>
    this.myOrders()
      .filter((order: any) =>
        order.status !== ORDER_STATUS.DELIVERED &&
        order.status !== ORDER_STATUS.CANCELLED &&
        order.status !== ORDER_STATUS.COMPLETED
      )
      .map((order: any) => this._mapOrderToNotification(order))
  );

  // ── Recommended Products ──────────────────────────────────────
  public recommendedProducts = computed(() => {
    const orders = this.myOrders();
    const all = this.allProducts();

    if (!all.length) return [];

    const boughtIds = new Set<number>(
      orders.flatMap((o: any) => o.items?.map((i: any) => i.productId) ?? [])
    );

    if (!orders?.length) {
      return all.filter((p: any) => p.stock > 0).slice(0, 6);
    }

    const boughtCategoryIds = new Set<number>(
      all.filter((p: any) => boughtIds.has(p.id)).map((p: any) => p.categoryId)
    );

    const boughtBrandIds = new Set<number>(
      all.filter((p: any) => boughtIds.has(p.id)).map((p: any) => p.brandId)
    );

    const scored = all
      .filter((p: any) => !boughtIds.has(p.id) && p.stock > 0)
      .map((p: any) => ({
        ...p,
        _score:
          (boughtCategoryIds.has(p.categoryId) ? 2 : 0) +
          (boughtBrandIds.has(p.brandId) ? 1 : 0),
      }))
      .filter((p : any) => p._score > 0) 
      .sort((a: any, b: any) => b._score - a._score);

    return scored.length >= 6 
      ? scored.slice(0, 6) 
      : [...scored, ...all.filter((p: any) => !boughtIds.has(p.id) && p.stock > 0).slice(0, 6 - scored.length)];
  });

  public modalAvatarPreview = signal<string | null>(null);
  public saveStatus         = signal<boolean | null>(null);
  public saveMessage        = signal('');

  public depositAmount  = signal<number | null>(null);
  public isDepositing   = signal(false);
  public depositStatus  = signal<boolean | null>(null);

  public readonly quickAmounts = [10, 25, 50, 100, 250, 500];

  public editForm = new FormGroup({
    firstName: new FormControl('', Validators.required),
    lastName:  new FormControl('', Validators.required),
    avatarUrl: new FormControl<string | null>(null),
  });

  public ngOnInit(): void {
    this.getUserInfo();
    this.getPendingOrders();
    this.getPaiedOrders();
    this.getShippedOrders();
    this.refreshUserInfo();
  }

  public getUserInfo(): void {
    const resolvedResult = this._activatedR.snapshot.data['userData'];
    if (resolvedResult && resolvedResult.success) {
      this.userProfile.set(resolvedResult.data);
    }
  }

  public refreshUserInfo(): void {
    this._http.getUserInfo(this.userProfile()?.id).subscribe({
      next: (res) => {
        this.userProfile.set(res.data);
      }
    });
  }

  public logOut(): void {
    this._cookieService.delete('token');
    localStorage.removeItem('user');
    this._router.navigate(['/']);
    this._modalService.logout();
  }

  public openEditModal(): void {
    const u = this.userProfile();
    this.editForm.patchValue({
      firstName: u?.firstName ?? u?.name ?? '',
      lastName:  u?.lastName  ?? u?.surname ?? '',
      avatarUrl: u?.avatarUrl ?? '',
    });
    this.modalAvatarPreview.set(u?.avatarUrl ?? null);
    this.saveStatus.set(null);
    this._modalService.openEditUserModal();
  }

  public closeEditModal(): void {
    this._modalService.closeEditUserModal();
    this.editForm.reset();
    this.modalAvatarPreview.set(null);
  }

  public onBackdropClick(event: MouseEvent): void {
    this.closeEditModal();
  }

  public onModalSubmit(): void {
    if (this.editForm.invalid) {
      this.editForm.markAllAsTouched();
      return;
    }

    const userId = this.userProfile()?.id;
    if (!userId) return;

    const { firstName, lastName, avatarUrl } = this.editForm.value;

    const payload: UpdateUserInterface = {
      id:       userId,
      firstName: firstName ?? null,
      lastName:  lastName  ?? null,
      email:     null,
      avatarUrl: avatarUrl ?? null,
      role:      null,
    };

    this._http.updateUser(userId, payload).subscribe({
      next: (res) => {
        this.saveStatus.set(true);
        this.userProfile.update((u: any) => ({ ...u, ...res.data }));
        setTimeout(() => {
          this.closeEditModal();
          this.saveStatus.set(null);
          this.refreshUserInfo();
        }, 1500);
      },
      error: () => {
        this.saveStatus.set(false);
        setTimeout(() => this.saveStatus.set(null), 3000);
      },
    });
  }

  public openDepositModal(): void {
    this.depositAmount.set(null);
    this.depositStatus.set(null);
    this._modalService.openDepositModal();
  }

  public closeDepositModal(): void {
    this._modalService.closeDepositModal();
    this.depositAmount.set(null);
    this.depositStatus.set(null);
  }

  public setDepositAmount(amt: number): void {
    this.depositAmount.set(amt);
  }

  public onDepositInput(event: Event): void {
    const val = parseFloat((event.target as HTMLInputElement).value);
    this.depositAmount.set(isNaN(val) ? null : val);
  }

  public onDepositSubmit(): void {
    const amount = this.depositAmount();
    if (!amount || amount <= 0) return;

    this.isDepositing.set(true);

    this._http.depositFunds(this.userProfile()?.id, amount).subscribe({
      next: () => {
        this.depositStatus.set(true);
        this.isDepositing.set(false);
        this.userProfile.update((u: any) => ({
          ...u,
          balance: (u?.balance ?? 0) + amount,
        }));
        setTimeout(() => {
          this.closeDepositModal();
          this.refreshUserInfo();
        }, 1500);
      },
      error: () => {
        this.depositStatus.set(false);
        this.isDepositing.set(false);
        setTimeout(() => this.depositStatus.set(null), 3000);
      },
    });
  }

  public getPendingOrders(): void {
    this._http.getOrdersByStatus(ORDER_STATUS.PENDING).subscribe({
      next: (res: any) => this.pendingOrders.set(res.data ?? []),
      error: () => this.pendingOrders.set([]),
    });
  }

  public getPaiedOrders(): void {
    this._http.getOrdersByStatus(ORDER_STATUS.PAID).subscribe({
      next: (res: any) => this.paidOrders.set(res.data ?? []),
      error: () => this.paidOrders.set([]),
    });
  }

  public getShippedOrders(): void {
    this._http.getOrdersByStatus(ORDER_STATUS.SHIPPED).subscribe({
      next: (res: any) => this.shippedOrders.set(res.data ?? []),
      error: () => this.shippedOrders.set([]),
    });
  }

  private _mapOrderToNotification(order: any): {
    orderId: any;
    status: number;
    statusLabel: string;
    cssClass: string;
    icon: string;
    updatedAt: any;
    items: any[];
  } {
    const statusMap: Record<number, { label: string; cssClass: string; icon: string }> = {
      [ORDER_STATUS.PENDING]:   {
        label:    'is pending',
        cssClass: 'unread',
        icon:     'fas fa-clock',
      },
      [ORDER_STATUS.PAID]:      {
        label:    'userPage.orderStatus.paid',
        cssClass: 'info',
        icon:     'fas fa-credit-card',
      },
      [ORDER_STATUS.SHIPPED]:   {
        label:    'userPage.orderStatus.shipped',
        cssClass: 'success',
        icon:     'fas fa-truck',
      },
      [ORDER_STATUS.DELIVERED]: {
        label:    'userPage.orderStatus.delivered',
        cssClass: 'delivered',
        icon:     'fas fa-circle-check',
      },
      [ORDER_STATUS.CANCELLED]: {
        label:    'userPage.orderStatus.cancelled',
        cssClass: 'cancelled',
        icon:     'fas fa-circle-xmark',
      },
      [ORDER_STATUS.COMPLETED]: {
        label:    'userPage.orderStatus.completed',
        cssClass: 'success',
        icon:     'fas fa-check-double',
      },
    };

    const meta = statusMap[order.status] ?? {
      label:    'userPage.orderStatus.unknown',
      cssClass: '',
      icon:     'fas fa-question-circle',
    };

    return {
      orderId:    order.id,
      status:      order.status,
      statusLabel: meta.label,
      cssClass:    meta.cssClass,
      icon:        meta.icon,
      updatedAt:   order.updatedAt ?? order.createdAt,
      items:       order.items ?? [],
    };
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