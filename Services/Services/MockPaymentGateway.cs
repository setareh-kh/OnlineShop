
using Microsoft.Extensions.Options;
using OnlineShop.Dtos.Objects;

namespace OnlineShop.Services.Services;

public class MockPaymentGateway(
    IOptions<ZarinpalSettings> options) : IPaymentGateway
{
    private readonly ZarinpalSettings settings = options.Value;

    public string GatewayName => "Mock";

    public Task<PaymentGatewayResult> CreatePaymentAsync(
        PaymentGatewayRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (request.AmountToman <= 0)
        {
            return Task.FromResult(new PaymentGatewayResult
            {
                Success = false,
                ErrorMessage = "مبلغ پرداخت معتبر نیست."
            });
        }

        if (string.IsNullOrWhiteSpace(request.CallbackUrl))
        {
            return Task.FromResult(new PaymentGatewayResult
            {
                Success = false,
                ErrorMessage = "آدرس بازگشت پرداخت معتبر نیست."
            });
        }

        // شناسه آزمایشی به همراه Callback در آن ذخیره می‌شود
        var callbackEncoded = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(request.CallbackUrl));

        var authority = $"mock_{Guid.NewGuid():N}_{callbackEncoded}";

        return Task.FromResult(new PaymentGatewayResult
        {
            Success = true,
            Authority = authority,
            PaymentUrl = GetPaymentUrl(authority)
        });
    }

    public Task<PaymentGatewayVerifyResult> VerifyPaymentAsync(
        PaymentGatewayVerifyRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(request.Authority) ||
            !request.Authority.StartsWith("mock_", StringComparison.Ordinal) ||
            request.AmountToman <= 0)
        {
            return Task.FromResult(new PaymentGatewayVerifyResult
            {
                Success = false,
                ErrorMessage = "اطلاعات پرداخت آزمایشی معتبر نیست."
            });
        }

        return Task.FromResult(new PaymentGatewayVerifyResult
        {
            Success = true,
            TransactionId = $"MOCK-{Guid.NewGuid():N}"
        });
    }

    public string GetPaymentUrl(string authority)
    {
        if (string.IsNullOrWhiteSpace(settings.FrontendBaseUrl))
            throw new InvalidOperationException(
                "FrontendBaseUrl در تنظیمات پرداخت مشخص نشده است.");

        var parts = authority.Split('_', 3);

        if (parts.Length != 3 || parts[0] != "mock")
            throw new ArgumentException(
                "شناسه پرداخت آزمایشی معتبر نیست.",
                nameof(authority));

        var callbackUrl =
            $"{settings.CallbackBaseUrl.TrimEnd('/')}/api/v1/payment/callback";

        var frontendUrl = settings.FrontendBaseUrl.TrimEnd('/');

        return $"{frontendUrl}/mock-payment" +
               $"?authority={Uri.EscapeDataString(authority)}" +
               $"&callbackUrl={Uri.EscapeDataString(callbackUrl)}";
    }
}
