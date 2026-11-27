using System.ComponentModel.DataAnnotations;

namespace RecallWatch.Api.DTOs.Recalls
{
    // Defines the fields that API consumers are allowed to modify.
    // Used by the HTTP PUT and PATCH operations.
    public class RecallUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Hazard { get; set; } = string.Empty;

        [Required]
        public DateTime? RecallDate { get; set; }

        [Required]
        [Url]
        [StringLength(1000)]
        public string SourceUrl { get; set; } = string.Empty;
    }
}