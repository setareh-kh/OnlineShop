
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Dtos.Requests;

public class BaseFilterRequest
{
    public string? Search { get; set; }

    public bool Include { get; set; } = false;

    public bool? Active { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than zero.")]
    public int? Page { get; set; } = 1;

    // Examples: Name:asc, Price:desc, CreateAt:desc
    public string? OrderBy { get; set; }

    [Range(1, 100, ErrorMessage = "Pager must be between 1 and 100.")]
    public int? Pager { get; set; } = 12;

    public bool? Countable { get; set; } = true;
}
