using System.ComponentModel.DataAnnotations;

namespace RecallWatch.Api.DTOs.RetailerNotices
{
    // Contains the information required to create a notice.
    public class RetailerNoticeCreateDto
    {
        [Range(1, int.MaxValue)]
        public int RecallId { get; set; }

        [Required]
        [StringLength(200)]
        public string RetailerName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Received";
    }
}