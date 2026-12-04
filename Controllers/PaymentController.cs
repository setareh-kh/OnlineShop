
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OnlineShop.Dtos.Objects;
using OnlineShop.Models;
using OnlineShop.Services;
using OnlineShop.Setting;
using OnlineShop.Validators;

namespace OnlineShop.Controllers;

[ApiController]
[Route(ApiRoutes.Website.Payment)]
public class PaymentController(
    IPaymentService paymentService,
    IOptions<ZarinpalSettings> options) : ControllerBase
{
    private readonly ZarinpalSettings _settings = options.Value;

    [Authorize(AllowedTypes = [1])]
    [HttpPost("start/{orderId:int}")]
    public async Task<IActionResult> StartPayment(int orderId)
    {
        var user = HttpContext.Items["user"] as User;

        if (user == null)
            return Unauthorized();

        var callbackUrl =
            $"{_settings.CallbackBaseUrl.TrimEnd('/')}/api/v1/payment/callback";

        var result = await paymentService.StartPaymentAsync(
            orderId,
            user.Id,
            callbackUrl);

        if (!result.Success)
        {
            return BadRequest(new
            {
                Success = false,
                Message = result.ErrorMessage
            });
        }

        return Ok(new
        {
            Success = true,
            PaymentUrl = result.PaymentUrl,
            Authority = result.Authority
        });
    }

    [HttpGet("callback")]
    public async Task<IActionResult> Callback(
        [FromQuery] string? Authority,
        [FromQuery] string? Status)
    {
        // اعتبارسنجی اولیه پارامترهای دریافتی
        if (string.IsNullOrWhiteSpace(Authority))
        {
            return RedirectToFrontend(
                false,
                "شناسه پرداخت معتبر نیست.");
        }

        if (string.IsNullOrWhiteSpace(Status))
        {
            return RedirectToFrontend(
                false,
                "وضعیت پرداخت دریافت نشد.");
        }

        // تأیید پرداخت فقط در بک‌اند انجام می‌شود
        var result = await paymentService.VerifyPaymentAsync(
            Authority,
            Status);

        if (!result.Success)
        {
            return RedirectToFrontend(
                false,
                result.ErrorMessage ?? "تأیید پرداخت ناموفق بود.");
        }

        return RedirectToFrontend(
            result.OrderConfirmed,
            result.ErrorMessage ??
                (result.OrderConfirmed
                    ? "پرداخت با موفقیت انجام شد."
                    : "پرداخت انجام شده، اما سفارش تأیید نشده است."),
            result.TransactionId,
            result.AlreadyVerified);
    }

    private IActionResult RedirectToFrontend(
        bool success,
        string message,
        string? transactionId = null,
        bool alreadyVerified = false)
    {
        var frontendUrl = _settings.FrontendBaseUrl.TrimEnd('/');

        if (string.IsNullOrWhiteSpace(frontendUrl))
            return StatusCode(500, "FrontendBaseUrl تنظیم نشده است.");

        var resultUrl = $"{frontendUrl}/payment/result";

        var query = new Dictionary<string, string?>
        {
            ["success"] = success.ToString().ToLowerInvariant(),
            ["message"] = message,
            ["transactionId"] = transactionId?.ToString(),
            ["alreadyVerified"] = alreadyVerified.ToString().ToLowerInvariant()
        };

        var url = Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString(
            resultUrl,
            query);

        return Redirect(url);
    }
}
