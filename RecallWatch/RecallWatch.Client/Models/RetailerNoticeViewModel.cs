using System.ComponentModel.DataAnnotations;

namespace RecallWatch.Client.Models
{
    // Represents a retailer notice displayed and edited
    // through the MVC frontend. Provisional until the API's DTOs are confirmed.
    public class RetailerNoticeViewModel
    {
        public int NoticeId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        [Display(Name = "Recall ID")]
        public int RecallId { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Retailer Name")]
        public string RetailerName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Status")]
        public string Status { get; set; } = string.Empty;

        // Set by the API, so the form doesn't need to validate it.
        public DateTime UpdatedAt { get; set; }
    }
}