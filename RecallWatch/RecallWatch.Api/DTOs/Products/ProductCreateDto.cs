using System.ComponentModel.DataAnnotations;

namespace RecallWatch.Api.DTOs.Products
{
    // Contains the information required to create a product.
    public class ProductCreateDto
    {
        [Required]
        [StringLength(300)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;
    }
}