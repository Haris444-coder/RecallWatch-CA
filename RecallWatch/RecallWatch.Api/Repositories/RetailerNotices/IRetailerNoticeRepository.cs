using RecallWatch.Api.Models;

namespace RecallWatch.Api.Repositories.RetailerNotices
{
    // Defines database operations for retailer notices.
    public interface IRetailerNoticeRepository
    {
        Task<IEnumerable<RetailerNotice>> GetAllAsync(
            int page, int pageSize);

        Task<int> CountAsync();

        Task<RetailerNotice?> GetByIdAsync(int id);

        Task AddAsync(RetailerNotice notice);

        void Update(RetailerNotice notice);

        void Delete(RetailerNotice notice);

        Task<bool> RecallExistsAsync(int recallId);

        Task<bool> SaveChangesAsync();
    }
}