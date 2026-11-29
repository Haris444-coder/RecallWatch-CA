namespace RecallWatch.Api.DTOs.RetailerNotices
{
    // Represents retailer notice information returned by the API.
    public class RetailerNoticeReadDto
    {
        public int NoticeId { get; set; }

        public int RecallId { get; set; }

        public string RetailerName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; }
    }
}