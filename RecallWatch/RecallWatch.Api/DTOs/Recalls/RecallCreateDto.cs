using System.ComponentModel.DataAnnotations;

namespace RecallWatch.Api.DTOs.Recalls
{
    // Defines the information required to create a new recall.
    // Used by the HTTP POST operation.
    public class RecallCreateDto
    {
        // Requires a valid positive product identifier.
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        // Requires a recall title with a maximum of 500 characters.
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        // Requires information about the recall hazard.
        [Required]
        [StringLength(2000)]
        public string Hazard { get; set; } = string.Empty;

        // Requires a date to be supplied by the API consumer.
        [Required]
        public DateTime? RecallDate { get; set; }

        // Requires a valid source URL.
        [Required]
        [Url]
        [StringLength(1000)]
        public string SourceUrl { get; set; } = string.Empty;
    }
}