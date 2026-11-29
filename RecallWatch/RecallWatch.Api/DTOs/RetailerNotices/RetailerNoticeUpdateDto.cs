using System.ComponentModel.DataAnnotations;

namespace RecallWatch.Api.DTOs.RetailerNotices
{
    // Contains editable properties for PUT and PATCH.
    public class RetailerNoticeUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int RecallId { get; set; }

        [Required]
        [StringLength(200)]
        public string RetailerName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = string.Empty;
    }
}