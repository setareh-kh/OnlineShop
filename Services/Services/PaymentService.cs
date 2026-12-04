using OnlineShop.Dtos.Objects;
using OnlineShop.Models;
using OnlineShop.Models.Enums;
using OnlineShop.Repositories;

namespace OnlineShop.Services.Services;

public class PaymentService(
    IPaymentRepository repository,
    IPaymentGateway gateway)
    : BaseService<Payment>(repository), IPaymentService
{
    
    private const string ExpirationCancellationReason = "مهلت پرداخت سفارش به پایان رسید.";

    public async Task<PaymentGatewayResult> StartPaymentAsync(int orderId, int userId, string callbackUrl)
    {
        var payment = await repository.GetByOrderIdAsync(orderId);

        if (payment == null)
        {
            return PaymentError("پرداخت این سفارش پیدا نشد.");
        }

        var order = payment.Order;

        // بررسی مالکیت سفارش
        if (order.UserId != userId)
        {
            return PaymentError("شما اجازه پرداخت این سفارش را ندارید.");
        }

        // بررسی روش پرداخت
        if (payment.Method != PaymentMethod.Online ||
            order.PaymentMethod != PaymentMethod.Online)
        {
            return PaymentError("روش پرداخت این سفارش آنلاین نیست.");
        }

        // بررسی وضعیت سفارش و پرداخت
        if (order.Status != OrderStatus.PendingPayment ||
            order.PaymentStatus != PaymentStatus.Pending ||
            payment.Status != PaymentStatus.Pending)
        {
            return PaymentError("این سفارش در وضعیت قابل پرداخت نیست.");
        }

        // بررسی مهلت رزرو موجودی
        if (order.InventoryReservedUntil == null ||
            order.InventoryReservedUntil <= DateTime.UtcNow ||
            order.InventoryReleasedAt != null)
        {
            return PaymentError("مهلت پرداخت سفارش به پایان رسیده است.");
        }

        // کنترل مبلغ پرداخت
        if (payment.Amount <= 0 ||
            payment.Amount != order.TotalPrice)
        {
            return PaymentError("مبلغ پرداخت با مبلغ سفارش مطابقت ندارد.");
        }

        // اگر قبلاً درخواست پرداخت ثبت شده باشد،
        // همان Authority و لینک قبلی را برمی‌گردانیم.
        if (!string.IsNullOrWhiteSpace(payment.Authority))
        {
            if (payment.Gateway != gateway.GatewayName)
            {
                return PaymentError("درگاه پرداخت قبلی با درگاه فعلی متفاوت است.");
            }

            return new PaymentGatewayResult
            {
                Success = true,
                Authority = payment.Authority,
                PaymentUrl = gateway.GetPaymentUrl(payment.Authority)
            };
        }

        var gatewayResult = await gateway.CreatePaymentAsync(
            new PaymentGatewayRequest
            {
                AmountToman = payment.Amount,
                Description = $"پرداخت سفارش {order.OrderNumber}",
                CallbackUrl = callbackUrl,
                Mobile = order.RecipientMobile
            });

        if (!gatewayResult.Success ||
            string.IsNullOrWhiteSpace(gatewayResult.Authority))
        {
            return gatewayResult;
        }

        payment.Gateway = gateway.GatewayName;
        payment.Authority = gatewayResult.Authority;
        payment.UpdateDate = DateTime.UtcNow;

        var saved = await repository.SaveChangesAsync();

        if (!saved)
        {
            return PaymentError(
                "درخواست پرداخت ایجاد شد، اما ذخیره اطلاعات آن در فروشگاه ناموفق بود.");
        }

        return gatewayResult;
    }


    public async Task<PaymentGatewayVerifyResult> VerifyPaymentAsync(string authority, string status)
    {
        if (string.IsNullOrWhiteSpace(authority))
        {
            return VerifyError("شناسه پرداخت معتبر نیست.");
        }

        if (!string.Equals(status, "OK", StringComparison.OrdinalIgnoreCase))
        {
            return VerifyError("پرداخت توسط کاربر انجام نشد یا لغو شد.");
        }

        var payment = await repository.GetByAuthorityAsync(authority);

        if (payment == null)
        {
            return VerifyError("پرداخت موردنظر پیدا نشد.");
        }

        var order = payment.Order;

        if (payment.Gateway != gateway.GatewayName)
        {
            return VerifyError("درگاه این پرداخت معتبر نیست.");
        }

        if (payment.Method != PaymentMethod.Online ||
            order.PaymentMethod != PaymentMethod.Online)
        {
            return VerifyError("روش پرداخت این سفارش آنلاین نیست.");
        }

        // Callback تکراری برای پرداختی که قبلاً ثبت شده است.
        if (payment.Status == PaymentStatus.Successful &&
            order.PaymentStatus == PaymentStatus.Successful)
        {
            return new PaymentGatewayVerifyResult
            {
                Success = true,
                AlreadyVerified = true,
                OrderConfirmed = order.Status != OrderStatus.Cancelled,
                TransactionId = payment.TransactionId
            };
        }

        // حالت اول: پرداخت هنوز Pending است و سفارش هنوز لغو نشده.
        // حتی اگر مهلت پرداخت گذشته باشد، اجازه Verify می‌دهیم؛
        // Repository درباره وضعیت نهایی سفارش تصمیم می‌گیرد.
        var pendingPayment =
            payment.Status == PaymentStatus.Pending &&
            order.Status == OrderStatus.PendingPayment &&
            order.PaymentStatus == PaymentStatus.Pending &&
            order.InventoryReleasedAt == null &&
            order.InventoryReservedUntil != null;

        // حالت دوم: Hangfire سفارش را به علت انقضا لغو کرده است.
        var cancelledByExpiration =
            payment.Status == PaymentStatus.Cancelled &&
            order.Status == OrderStatus.Cancelled &&
            order.PaymentStatus == PaymentStatus.Cancelled &&
            order.InventoryReleasedAt != null &&
            order.CancellationReason == ExpirationCancellationReason;
        if (!pendingPayment && !cancelledByExpiration)
        {
            return VerifyError(
                "این پرداخت در وضعیت قابل بررسی نیست.");
        }

        if (payment.Amount <= 0 ||
            payment.Amount != order.TotalPrice)
        {
            return VerifyError("مبلغ پرداخت با مبلغ سفارش مطابقت ندارد.");
        }

        // زمان دریافت Callback را قبل از تماس با درگاه ثبت می‌کنیم.
        var callbackReceivedAt = DateTime.UtcNow;

        var verifyResult = await gateway.VerifyPaymentAsync(
            new PaymentGatewayVerifyRequest
            {
                Authority = authority,
                AmountToman = payment.Amount
            });

        if (!verifyResult.Success)
        {
            return verifyResult;
        }

        if (string.IsNullOrWhiteSpace(verifyResult.TransactionId))
        {
            return new PaymentGatewayVerifyResult
            {
                Success = true,
                OrderConfirmed = false,
                ErrorMessage =
                    "درگاه پرداخت موفقیت را اعلام کرد، اما شناسه تراکنش دریافت نشد. نیاز به بررسی دارد."
            };
        }

        var completionResult = await repository.CompletePaymentAsync(
            payment.Id,
            order.Id,
            authority,
            verifyResult.TransactionId,
            callbackReceivedAt);

        switch (completionResult)
        {
            case PaymentCompletionResult.Confirmed:
                verifyResult.OrderConfirmed = true;
                return verifyResult;

            case PaymentCompletionResult.PaidAfterExpiration:
                return new PaymentGatewayVerifyResult
                {
                    Success = true,
                    AlreadyVerified = false,
                    OrderConfirmed = false,
                    TransactionId = verifyResult.TransactionId,
                    ErrorMessage =
                        "پرداخت دریافت شده، اما سفارش منقضی شده است و نیاز به بررسی و بازپرداخت دارد."
                };

            case PaymentCompletionResult.AlreadyProcessed:
                return new PaymentGatewayVerifyResult
                {
                    Success = true,
                    AlreadyVerified = true,
                    OrderConfirmed = order.Status != OrderStatus.Cancelled,
                    TransactionId = verifyResult.TransactionId
                };

            default:
                return VerifyError(
                    "پرداخت در درگاه موفق بوده، اما ثبت نهایی آن در فروشگاه انجام نشد.");
        }
    }


    private static PaymentGatewayResult PaymentError(string message)
    {
        return new PaymentGatewayResult
        {
            Success = false,
            ErrorMessage = message
        };
    }

    private static PaymentGatewayVerifyResult VerifyError(string message)
    {
        return new PaymentGatewayVerifyResult
        {
            Success = false,
            ErrorMessage = message
        };
    }
}