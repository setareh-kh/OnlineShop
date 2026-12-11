using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Dtos.Requests;

public class ProductFilterRequest : BaseFilterRequest
{
    [MaxLength(250)]
    public string? Name { get; set; }

    [Range(typeof(decimal), "0", "999999999999999999")]
    public decimal? MinPrice { get; set; }

    [Range(typeof(decimal), "0", "999999999999999999")]
    public decimal? MaxPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int? MinQuantity { get; set; }

    [Range(0, int.MaxValue)]
    public int? MaxQuantity { get; set; }

    [Range(0, 100)]
    public int? MinDiscount { get; set; }

    [Range(0, 100)]
    public int? MaxDiscount { get; set; }

    [Range(typeof(decimal), "0", "999999999999999999")]
    public decimal? MinFinalPrice { get; set; }

    [Range(typeof(decimal), "0", "999999999999999999")]
    public decimal? MaxFinalPrice { get; set; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }

    public bool? Available { get; set; }
}
