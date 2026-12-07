using Microsoft.EntityFrameworkCore;
using OnlineShop.Dtos.Responses;
using OnlineShop.Models;
using OnlineShop.Models.Enums;

namespace OnlineShop.Repositories.Repositories;

public class AdminDashboardRepository(SqlContext sqlContext): IAdminDashboardRepository
{
    public async Task<AdminDashboardResponse> GetDashboardAsync()
    {
        var today = DateTime.UtcNow.Date;
        var startDate = today.AddDays(-6);
        var endDate = today.AddDays(1);

        // مجموع فروش آنلاین موفق سفارش‌های معتبر
        var totalSales = await sqlContext.Payments
            .Where(p =>
                p.Method == PaymentMethod.Online &&
                p.Status == PaymentStatus.Successful &&
                p.PaidAt != null &&
                p.Order.Status != OrderStatus.Cancelled &&
                p.Order.Status != OrderStatus.Refunded)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        // مجموع تمام سفارش‌ها، بدون توجه به روش پرداخت
        var totalOrders = await sqlContext.Orders.CountAsync();

        // مشتریان فعال و تأییدشده
        var activeCustomers = await sqlContext.Users.CountAsync(u =>
            u.Type == UserType.User &&
            u.Active &&
            u.IsVerified);

        // سفارش‌های هفت روز اخیر
        var orders = await sqlContext.Orders
            .AsNoTracking()
            .Where(o =>
                o.CreateAt >= startDate &&
                o.CreateAt < endDate)
            .Select(o => o.CreateAt)
            .ToListAsync();

        var ordersChart = Enumerable.Range(0, 7)
            .Select(i =>
            {
                var date = startDate.AddDays(i);

                return new DashboardChartPointResponse
                {
                    Date = date,
                    Count = orders.Count(x => x.Date == date)
                };
            })
            .ToList();

        // پرداخت‌های موفق آنلاین در هفت روز اخیر
        var payments = await sqlContext.Payments
            .AsNoTracking()
            .Where(p =>
                p.Method == PaymentMethod.Online &&
                p.Status == PaymentStatus.Successful &&
                p.PaidAt != null &&
                p.PaidAt >= startDate &&
                p.PaidAt < endDate &&
                p.Order.Status != OrderStatus.Cancelled &&
                p.Order.Status != OrderStatus.Refunded)
            .Select(p => new
            {
                PaidAt = p.PaidAt!.Value,
                p.Amount
            })
            .ToListAsync();

        var salesChart = Enumerable.Range(0, 7)
            .Select(i =>
            {
                var date = startDate.AddDays(i);

                return new DashboardChartPointResponse
                {
                    Date = date,
                    Amount = payments
                        .Where(x => x.PaidAt.Date == date)
                        .Sum(x => x.Amount)
                };
            })
            .ToList();

        // پنج محصول پرفروش در سفارش‌های آنلاین معتبر و پرداخت‌ شده
        var topSellingProducts = await sqlContext.OrderItems
            .AsNoTracking()
            .Where(item =>
                item.Order.PaymentMethod == PaymentMethod.Online &&
                item.Order.PaymentStatus == PaymentStatus.Successful &&
                item.Order.Status != OrderStatus.Cancelled &&
                item.Order.Status != OrderStatus.Refunded &&
                item.Order.Payments.Any(payment =>
                    payment.Method == PaymentMethod.Online &&
                    payment.Status == PaymentStatus.Successful &&
                    payment.PaidAt != null))
            .GroupBy(item => item.ProductName)
            .Select(group => new TopSellingProductResponse
            {
                ProductName = group.Key,
                TotalQuantity = group.Sum(item => item.Quantity),
                TotalSales = group.Sum(item => item.TotalPrice)
            })
            .OrderByDescending(x => x.TotalQuantity)
            .Take(5)
            .ToListAsync();

        return new AdminDashboardResponse
        {
            TotalSales = totalSales,
            TotalOrders = totalOrders,
            ActiveCustomers = activeCustomers,
            OrdersChart = ordersChart,
            SalesChart = salesChart,
            TopSellingProducts = topSellingProducts
        };
    }
}