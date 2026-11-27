namespace RecallWatch.Api.DTOs.Recalls
{
    // Represents the recall information returned to API consumers.
    // Used by GET requests and successful POST responses.
    public class RecallReadDto
    {
        public int RecallId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Hazard { get; set; } = string.Empty;

        // For imported government records, this represents
        // the last-updated date supplied by the source dataset.
        public DateTime RecallDate { get; set; }

        public string SourceUrl { get; set; } = string.Empty;
    }
}