using RecallWatch.Api.Repositories.RetailerNotices;

namespace RecallWatch.Api.Services.RetailerNotices
{
    // Enforces the retailer compliance workflow.
    public class RetailerNoticeService
        : IRetailerNoticeService
    {
        private readonly IRetailerNoticeRepository _repository;

        // Defines the required order of compliance stages.
        private static readonly string[] Statuses =
        {
            "Received",
            "Acknowledged",
            "Removed from Shelves",
            "Closed"
        };

        public RetailerNoticeService(
            IRetailerNoticeRepository repository)
        {
            _repository = repository;
        }

        // A notice must reference an existing recall.
        public async Task<bool> IsValidRecallAsync(int recallId)
        {
            if (recallId <= 0)
                return false;

            return await _repository.RecallExistsAsync(recallId);
        }

        // Checks whether a status belongs to the workflow.
        public bool IsValidStatus(string status)
        {
            return Array.IndexOf(Statuses, status) >= 0;
        }

        // New notices must begin at Received.
        public bool CanCreateWithStatus(string status)
        {
            return status == "Received";
        }

        // Allows the same status or the next stage only.
        public bool CanTransition(
            string currentStatus,
            string newStatus)
        {
            int currentIndex =
                Array.IndexOf(Statuses, currentStatus);

            int newIndex =
                Array.IndexOf(Statuses, newStatus);

            if (currentIndex < 0 || newIndex < 0)
                return false;

            return newIndex == currentIndex ||
                   newIndex == currentIndex + 1;
        }
    }
}