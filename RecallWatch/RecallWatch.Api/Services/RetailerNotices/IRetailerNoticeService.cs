namespace RecallWatch.Api.Services.RetailerNotices
{
    // Defines retailer notice business rules.
    public interface IRetailerNoticeService
    {
        Task<bool> IsValidRecallAsync(int recallId);

        bool IsValidStatus(string status);

        bool CanCreateWithStatus(string status);

        bool CanTransition(
            string currentStatus,
            string newStatus);
    }
}