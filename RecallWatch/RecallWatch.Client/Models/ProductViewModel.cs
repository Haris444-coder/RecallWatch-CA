using System.ComponentModel.DataAnnotations;

namespace RecallWatch.Client.Models;

public class ProductViewModel
{
    public int ProductId { get; set; }
    [Required, StringLength(300)]
    public string Name { get; set; } = string.Empty;
    [Required, StringLength(200)]
    public string Brand { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string Category { get; set; } = string.Empty;
}
