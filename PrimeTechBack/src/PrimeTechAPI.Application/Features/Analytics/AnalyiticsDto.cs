using System;
using System.Collections.Generic;

namespace PrimeTechAPI.Application.Features.Analytics;

public class AnalyticsDto
{
    // ── Overview KPIs ─────────────────────────────────────
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TotalUsers { get; set; }
    public int TotalProductsSold { get; set; }
    public decimal AverageOrderValue { get; set; }

    // ── Order status breakdown ────────────────────────────
    public int PendingOrders { get; set; }
    public int PaidOrders { get; set; }
    public int ShippedOrders { get; set; }
    public int DeliveredOrders { get; set; }
    public int FinishedOrders { get; set; } 
    public int CanceledOrders { get; set; }

    // ── Top products by sales ─────────────────────────────
    public List<TopProductDto> TopProductsBySales { get; set; } = new();
    public List<TopProductDto> TopProductsByRevenue { get; set; } = new();

    // ── Top customers ─────────────────────────────────────
    public List<TopCustomerDto> TopCustomersBySpend { get; set; } = new();
    public List<TopCustomerDto> TopCustomersByPurchases { get; set; } = new();

    // ── Revenue by day (last 30 days) ─────────────────────
    public List<DailyRevenueDto> DailyRevenue { get; set; } = new();

    // ── Payment method breakdown ──────────────────────────
    public int CardOrders { get; set; }
    public int CashOrders { get; set; }
    public int PaypalOrders { get; set; }

    // ── Low stock alerts ──────────────────────────────────
    public List<LowStockDto> LowStockProducts { get; set; } = new();
}