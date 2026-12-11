
using System.ComponentModel.DataAnnotations;
using OnlineShop.Validators;

namespace OnlineShop.Dtos.Requests;

public class UpdateProductRequest
{
    [Required]
    [MaxLength(250)]
    public required string Name { get; set; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999999999999999")]
    public required decimal Price { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public required int Quantity { get; set; }

    [Required]
    [Range(0, 100)]
    public required int Discount { get; set; }

    public required bool Active { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public required int CategoryId { get; set; }

    public bool AddImage { get; set; } = false;

    [AllowedExtnsions([".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tga", ".tiff", ".jfif", ".webp"],true)]
    [IsValidSizeFile(2 * 1024 * 1024, true)]
    public List<IFormFile>? Images { get; set; }
}
