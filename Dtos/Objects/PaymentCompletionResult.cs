namespace OnlineShop.Dtos.Objects;

public enum PaymentCompletionResult
{
    Confirmed = 1, //	پرداخت موفق و سفارش تأیید شد

    PaidAfterExpiration = 2, //	پرداخت موفق و سفارش تأیید شد

    AlreadyProcessed = 3, //این پرداخت قبلاً نهایی شده است

    Rejected = 4 //امکان نهایی‌سازی وجود نداشته است
}