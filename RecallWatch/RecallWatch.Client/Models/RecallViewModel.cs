using System.ComponentModel.DataAnnotations;

namespace RecallWatch.Client.Models
{
    // Represents recall information displayed and edited
    // through the MVC frontend.
    public class RecallViewModel
    {
        public int RecallId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        [Display(Name = "Product ID")]
        public int ProductId { get; set; }

        [Display(Name = "Product Name")]
        public string? ProductName { get; set; }

        [Required]
        [StringLength(500)]
        [Display(Name = "Recall Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        [Display(Name = "Hazard Description")]
        public string Hazard { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Recall / Last Updated Date")]
        public DateTime? RecallDate { get; set; }

        [Required]
        [Url]
        [StringLength(1000)]
        [Display(Name = "Official Source URL")]
        public string SourceUrl { get; set; } = string.Empty;
    }
}