using System.ComponentModel.DataAnnotations;

namespace RecallWatch.Api.DTOs.Products
{
    // Contains editable product properties for PUT and PATCH.
    public class ProductUpdateDto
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