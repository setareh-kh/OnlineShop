namespace OnlineShop.Dtos.Responses;

public class OrderItemResponse
{
    public int Id { get; set; }

    public int? ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public decimal UnitPrice { get; set; }

    public int DiscountPercent { get; set; }

    public decimal FinalUnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TotalPrice { get; set; }
}