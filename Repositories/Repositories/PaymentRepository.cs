
using Microsoft.EntityFrameworkCore;
using OnlineShop.Dtos.Objects;
using OnlineShop.Models;
using OnlineShop.Models.Enums;

namespace OnlineShop.Repositories.Repositories;

public class PaymentRepository(SqlContext sqlContext)
    : BaseRepository<Payment>(sqlContext), IPaymentRepository
{
    private const string ExpirationCancellationReason ="مهلت پرداخت سفارش به پایان رسید.";
    public async Task<Payment?> GetByOrderIdAsync(int orderId)
    {
        return await SqlContext.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.OrderId == orderId);
    }

    public async Task<Payment?> GetByAuthorityAsync(string authority)
    {
        return await SqlContext.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Authority == authority);
    }

    public async Task<PaymentCompletionResult> CompletePaymentAsync(int paymentId, int orderId, string authority, string transactionId, DateTime paidAt)
    {

        await using var transaction = await SqlContext.Database.BeginTransactionAsync();

        try
        {
            // حالت اول: سفارش هنوز مهلت پرداخت دارد.
            var orderAffected = await SqlContext.Orders
                .Where(o =>
                    o.Id == orderId &&
                    o.PaymentMethod == PaymentMethod.Online &&
                    o.Status == OrderStatus.PendingPayment &&
                    o.PaymentStatus == PaymentStatus.Pending &&
                    o.InventoryReleasedAt == null &&
                    o.InventoryReservedUntil != null &&
                    o.InventoryReservedUntil > paidAt)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(o => o.Status, OrderStatus.Confirmed)
                    .SetProperty(o => o.PaymentStatus, PaymentStatus.Successful)
                    .SetProperty(o => o.UpdateDate, paidAt));

            var completionResult = PaymentCompletionResult.Confirmed;

            if (orderAffected == 0)
            {
                // حالت دوم: مهلت تمام شده اما Hangfire هنوز موجودی را آزاد نکرده.
                var expiredOrderAffected = await SqlContext.Orders
                    .Where(o =>
                        o.Id == orderId &&
                        o.PaymentMethod == PaymentMethod.Online &&
                        o.Status == OrderStatus.PendingPayment &&
                        o.PaymentStatus == PaymentStatus.Pending &&
                        o.InventoryReservedUntil != null &&
                        o.InventoryReservedUntil <= paidAt &&
                        o.InventoryReleasedAt == null)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(o => o.Status, OrderStatus.Cancelled)
                        .SetProperty(o => o.PaymentStatus, PaymentStatus.Successful)
                        .SetProperty(o => o.InventoryReleasedAt, paidAt)
                        .SetProperty(o => o.CancelledAt, paidAt)
                        .SetProperty(
                            o => o.CancellationReason,
                            "پرداخت پس از پایان مهلت سفارش انجام شده است.")
                        .SetProperty(o => o.UpdateDate, paidAt));

                if (expiredOrderAffected == 1)
                {
                    // آزادسازی موجودی فقط یک بار و داخل همین تراکنش.
                    var items = await SqlContext.OrderItems
                        .AsNoTracking()
                        .Where(x => x.OrderId == orderId)
                        .ToListAsync();

                    foreach (var item in items)
                    {
                        if (item.ProductId is not int productId)
                            continue;

                        var updated = await SqlContext.Products
                            .Where(p => p.Id == productId)
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(
                                    p => p.Quantity,
                                    p => p.Quantity + item.Quantity));

                        if (updated != 1)
                        {
                            throw new InvalidOperationException(
                                $"بازگرداندن موجودی محصول {productId} ناموفق بود.");
                        }
                    }

                    completionResult =
                        PaymentCompletionResult.PaidAfterExpiration;
                }

                else
                {
                    // حالت سوم: Hangfire قبلاً سفارش را لغو کرده
                    // و موجودی را آزاد کرده است.
                    var cancelledOrderAffected = await SqlContext.Orders
                        .Where(o =>
                            o.Id == orderId &&
                            o.PaymentMethod == PaymentMethod.Online &&
                            o.Status == OrderStatus.Cancelled &&
                            o.PaymentStatus == PaymentStatus.Cancelled &&
                            o.InventoryReleasedAt != null &&
                            o.CancellationReason == ExpirationCancellationReason)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(
                                o => o.PaymentStatus,
                                PaymentStatus.Successful)
                            .SetProperty(o => o.UpdateDate, paidAt));

                    if (cancelledOrderAffected == 1)
                    {
                        completionResult =
                            PaymentCompletionResult.PaidAfterExpiration;
                    }
                    else
                    {
                        // احتمال Callback تکراری.
                        var alreadyProcessed = await SqlContext.Payments
                            .AnyAsync(p =>
                                p.Id == paymentId &&
                                p.OrderId == orderId &&
                                p.Authority == authority &&
                                p.Status == PaymentStatus.Successful);

                        await transaction.RollbackAsync();

                        return alreadyProcessed
                            ? PaymentCompletionResult.AlreadyProcessed
                            : PaymentCompletionResult.Rejected;
                    }
                }
            }

            // ثبت موفقیت پرداخت.
            // در حالت PaidAfterExpiration، Payment ممکن است
            // قبلاً توسط Hangfire به Cancelled تغییر کرده باشد.
            var paymentAffected = await SqlContext.Payments
                .Where(p =>
                    p.Id == paymentId &&
                    p.OrderId == orderId &&
                    p.Method == PaymentMethod.Online &&
                    p.Authority == authority &&
                    (p.Status == PaymentStatus.Pending ||
                     (completionResult == PaymentCompletionResult.PaidAfterExpiration &&
                      p.Status == PaymentStatus.Cancelled)))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.Status, PaymentStatus.Successful)
                    .SetProperty(p => p.TransactionId, transactionId)
                    .SetProperty(p => p.PaidAt, paidAt)
                    .SetProperty(p => p.UpdateDate, paidAt));

            if (paymentAffected != 1)
            {
                await transaction.RollbackAsync();
                return PaymentCompletionResult.Rejected;
            }

            await transaction.CommitAsync();

            return completionResult;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

}