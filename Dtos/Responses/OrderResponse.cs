namespace OnlineShop.Dtos.Responses;

public class OrderResponse
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public int Status { get; set; }

    public int PaymentStatus { get; set; }

    public int PaymentMethod { get; set; }

    public decimal SubTotal { get; set; }

    public decimal DiscountTotal { get; set; }

    public decimal ShippingCost { get; set; }

    public decimal TotalPrice { get; set; }

    public string RecipientName { get; set; } = null!;

    public string RecipientMobile { get; set; } = null!;

    public string Province { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string? ShippingTrackingCode { get; set; }

    public DateTime CreateAt { get; set; }

    public DateTime? ShippedAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public List<OrderItemResponse> Items { get; set; } = [];
}