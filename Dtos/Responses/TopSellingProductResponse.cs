namespace OnlineShop.Dtos.Responses;

public class TopSellingProductResponse
{
    public string ProductName { get; set; } = null!;
    public int TotalQuantity { get; set; }
    public decimal TotalSales { get; set; }
}