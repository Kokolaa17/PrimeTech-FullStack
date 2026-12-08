using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Analytics;

public class GetAnalyticsHandler : IRequestHandler<GetAnalyticsQuery, ApiResponse<AnalyticsDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAnalyticsHandler(IApplicationDbContext context) => _context = context;

    public async Task<ApiResponse<AnalyticsDto>> Handle(
        GetAnalyticsQuery request,
        CancellationToken cancellationToken)
    {
        // ── თარიღების განსაზღვრა (30 დღიანი პერიოდი) ─────────────────
        var today = DateTime.Today;
        var sinceToday = today.AddDays(-29);

        // ── მონაცემების წამოღება ბაზიდან ───────────────────────────────────
        var products = await _context.Products.ToListAsync(cancellationToken);
        var orders = await _context.Orders.Include(o => o.OrderItems).ToListAsync(cancellationToken);
        var users = await _context.Users.ToListAsync(cancellationToken);

        // 🎯 KPIs: შემოსავალი და რეალური გაყიდვები ითვლება მხოლოდ FINISHED შეკვეთებიდან!
        var finishedOrders = orders.Where(o => o.Status == OrderStatus.FINISHED).ToList();

        var totalRevenue = finishedOrders.Sum(o => o.TotalAmount);
        var totalProductsSold = products.Sum(p => p.SalesCount);

        var avgOrderValue = finishedOrders.Any()
            ? finishedOrders.Average(o => o.TotalAmount)
            : 0;

        // ── სტატუსების დათვლა დონატისთვის (Dict-ში) ───────────────────────────────
        var statusCounts = orders
            .GroupBy(o => o.Status)
            .ToDictionary(g => g.Key, g => g.Count());

        // ── Top Products & Customers (შენსავით 10-10 ცალი) ─────────────────────
        var topBySales = products
            .OrderByDescending(p => p.SalesCount).Take(10)
            .Select(p => new TopProductDto { Id = p.Id, Name = p.Name, SalesCount = p.SalesCount, TotalRevenue = p.TotalRevenue, Price = p.Price }).ToList();

        var topByRevenue = products
            .OrderByDescending(p => p.TotalRevenue).Take(10)
            .Select(p => new TopProductDto { Id = p.Id, Name = p.Name, SalesCount = p.SalesCount, TotalRevenue = p.TotalRevenue, Price = p.Price }).ToList();

        var topBySpend = users
            .OrderByDescending(u => u.TotalSpent).Take(10)
            .Select(u => new TopCustomerDto { Id = u.Id, FullName = $"{u.Name} {u.LastName}", Email = u.Email, TotalSpent = u.TotalSpent, PurchaseCount = u.PurchaseCount }).ToList();

        var topByPurchases = users
            .OrderByDescending(u => u.PurchaseCount).Take(10)
            .Select(u => new TopCustomerDto { Id = u.Id, FullName = $"{u.Name} {u.LastName}", Email = u.Email, TotalSpent = u.TotalSpent, PurchaseCount = u.PurchaseCount }).ToList();

        // ── Daily Revenue (კალენდარში ვსვამთ მხოლოდ რეალურად დასრულებულ ფულს) ──
        var finishedOrdersGrouped = finishedOrders
            .Where(o => o.CreatedAt.ToLocalTime().Date >= sinceToday && o.CreatedAt.ToLocalTime().Date <= today)
            .GroupBy(o => o.CreatedAt.ToLocalTime().Date)
            .ToDictionary(
                g => g.Key,
                g => new { Revenue = g.Sum(o => o.TotalAmount), Count = g.Count() }
            );

        var dailyRevenue = Enumerable.Range(0, 30)
            .Select(i => sinceToday.AddDays(i).Date)
            .Select(date => {
                var hasData = finishedOrdersGrouped.TryGetValue(date, out var grouped);
                return new DailyRevenueDto
                {
                    Date = date.ToString("MMM d", CultureInfo.InvariantCulture),
                    Revenue = hasData ? grouped!.Revenue : 0,
                    Orders = hasData ? grouped!.Count : 0
                };
            }).ToList();

        // ── Payment method breakdown ──────────────────────────
        var paymentCounts = orders
            .GroupBy(o => o.PaymentMethod)
            .ToDictionary(g => g.Key, g => g.Count());

        // ── Low stock (≤ 5) ───────────────────────────────────
        var lowStock = products
            .Where(p => p.Stock <= 5)
            .OrderBy(p => p.Stock)
            .Select(p => new LowStockDto { Id = p.Id, Name = p.Name, Stock = p.Stock }).ToList();

        // ── Assemble DTO ──────────────────────────────────────────
        var dto = new AnalyticsDto
        {
            TotalRevenue = totalRevenue,
            // ჯამურ ორდერებში გაუქმებულებს არ ვითვლით, რომ სტატისტიკა არ გაიბეროს
            TotalOrders = orders.Count(o => o.Status != OrderStatus.CANCELED),
            TotalUsers = users.Count,
            TotalProductsSold = totalProductsSold,
            AverageOrderValue = avgOrderValue,

            // სტატუსები დონატ ჩარტისთვის
            PendingOrders = statusCounts.GetValueOrDefault(OrderStatus.PENDING, 0),
            PaidOrders = statusCounts.GetValueOrDefault(OrderStatus.PAID, 0),
            ShippedOrders = statusCounts.GetValueOrDefault(OrderStatus.SHIPPED, 0),
            DeliveredOrders = statusCounts.GetValueOrDefault(OrderStatus.DELIVERED, 0),
            CanceledOrders = statusCounts.GetValueOrDefault(OrderStatus.CANCELED, 0),
            FinishedOrders = statusCounts.GetValueOrDefault(OrderStatus.FINISHED, 0), // 👈 სასიცოცხლოდ მნიშვნელოვანი ახალი ფლოუსთვის

            TopProductsBySales = topBySales,
            TopProductsByRevenue = topByRevenue,
            TopCustomersBySpend = topBySpend,
            TopCustomersByPurchases = topByPurchases,
            DailyRevenue = dailyRevenue,

            CardOrders = paymentCounts.GetValueOrDefault(PaymentMethod.CARD, 0),
            CashOrders = paymentCounts.GetValueOrDefault(PaymentMethod.CASH, 0),
            PaypalOrders = paymentCounts.GetValueOrDefault(PaymentMethod.PAYPAL, 0),

            LowStockProducts = lowStock,
        };

        return ApiResponse<AnalyticsDto>.Ok(dto, "Analytics retrieved successfully.");
    }
}