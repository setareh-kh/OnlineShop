
namespace OnlineShop.Dtos.Responses;

public class FavoriteResponse
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal Price { get; set; }

    public int Discount { get; set; }

    public decimal FinalPrice { get; set; }

    public int Quantity { get; set; }

    public bool Available { get; set; }

    public int CategoryId { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime AddedAt { get; set; }
}
