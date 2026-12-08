import { Component, computed, inject, signal, OnInit, ViewChild, ElementRef } from '@angular/core';
import { ApiConnectionService } from '../../Services/api-connection-service';
import { DecimalPipe } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { AnalyticsInterface } from '../../Interfaces/analytics-interface';
import jsPDF from 'jspdf';
import html2canvas from 'html2canvas';

@Component({
  selector: 'app-analytics-page',
  imports: [DecimalPipe, TranslateModule],
  templateUrl: './analytics-page.html',
  styleUrl: './analytics-page.scss',
})
export class AnalyticsPage implements OnInit {
  private _http = inject(ApiConnectionService);

  @ViewChild('analyticsContent') analyticsContent!: ElementRef;

  data = signal<AnalyticsInterface | null>(null);
  isLoading = signal(true);
  isExporting = signal(false);

  maxDailyRevenue = computed(() => {
    const d = this.data();
    if (!d) return 1;
    return Math.max(...d.dailyRevenue.map(r => r.revenue), 1);
  });

  orderStatusSegments = computed(() => {
    const d = this.data();
    if (!d) return [];

    const segments = [
      { label: 'Pending',   count: d.pendingOrders,   color: '#f9a825' },
      { label: 'Paid',      count: d.paidOrders,      color: '#2e7d32' },
      { label: 'Shipped',   count: d.shippedOrders,   color: '#1565c0' },
      { label: 'Delivered', count: d.deliveredOrders, color: '#ec5e2a' },
      { label: 'Finished',  count: d.finishedOrders,  color: '#4caf50' },
      { label: 'Canceled',  count: d.canceledOrders,  color: '#c62828' },
    ];

    const total = segments.reduce((sum, s) => sum + s.count, 0) || 1;
    const circumference = 2 * Math.PI * 45;
    let cumulativePct = 0;

    return segments.map(seg => {
      const pct = seg.count / total;
      const dash = `${pct * circumference} ${circumference}`;
      const offset = circumference * (0.25 - cumulativePct);
      cumulativePct += pct;
      return { ...seg, dash, offset };
    });
  });

  totalSegmentOrders = computed(() => {
    return this.orderStatusSegments().reduce((sum, s) => sum + s.count, 0);
  });

  ngOnInit(): void {
    this._http.getAnalytics().subscribe({
      next: (res: any) => {
        this.data.set(res.data);
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Analytics error:', err);
        this.isLoading.set(false);
      },
    });
  }

  getBarHeight(revenue: number): number {
    const max = this.maxDailyRevenue();
    return max === 0 ? 0 : (revenue / max) * 100;
  }

  isWeekMark(index: number): boolean {
    return index % 7 === 0;
  }

  isLabelVisible(index: number, totalItems: number): boolean {
    return index % 7 === 0 || index === totalItems - 1;
  }

  getHBarWidth(value: number, list: any[], key: string): number {
    const max = Math.max(...list.map(i => i[key]), 1);
    return (value / max) * 100;
  }

  getPaymentPct(type: 'card' | 'cash' | 'paypal'): number {
    const d = this.data();
    if (!d) return 0;
    const total = d.cardOrders + d.cashOrders + d.paypalOrders || 1;
    const val = type === 'card' ? d.cardOrders
              : type === 'cash' ? d.cashOrders
              : d.paypalOrders;
    return (val / total) * 100;
  }

  async exportToPdf(): Promise<void> {
    if (this.isExporting()) return;
    this.isExporting.set(true);

    try {
      const element = this.analyticsContent.nativeElement as HTMLElement;

      const exportBar = element.querySelector('.pdf-export-bar') as HTMLElement;
      if (exportBar) exportBar.style.display = 'none';

      const canvas = await html2canvas(element, {
        scale: 2,
        useCORS: true,
        backgroundColor: '#f2f2f2',
        scrollY: -window.scrollY,
        windowWidth: element.scrollWidth,
      });

      if (exportBar) exportBar.style.display = '';

      const imgData = canvas.toDataURL('image/png');
      const pdf = new jsPDF({
        orientation: 'landscape',
        unit: 'px',
        format: [canvas.width / 2, canvas.height / 2],
      });

      pdf.addImage(imgData, 'PNG', 0, 0, canvas.width / 2, canvas.height / 2);

      const date = new Date().toISOString().split('T')[0];
      pdf.save(`analytics-report-${date}.pdf`);
    } catch (err) {
      console.error('PDF export failed:', err);
      const exportBar = (this.analyticsContent.nativeElement as HTMLElement)
        .querySelector('.pdf-export-bar') as HTMLElement;
      if (exportBar) exportBar.style.display = '';
    } finally {
      this.isExporting.set(false);
    }
  }
}