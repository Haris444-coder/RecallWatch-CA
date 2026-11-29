using Microsoft.EntityFrameworkCore;
using RecallWatch.Api.Data;
using RecallWatch.Api.Models;

namespace RecallWatch.Api.Repositories.RetailerNotices
{
    // Handles database access for retailer notices.
    public class RetailerNoticeRepository
        : IRetailerNoticeRepository
    {
        private readonly RecallWatchDbContext _context;

        public RetailerNoticeRepository(
            RecallWatchDbContext context)
        {
            _context = context;
        }

        // Retrieves a paginated list of notices.
        public async Task<IEnumerable<RetailerNotice>> GetAllAsync(
            int page, int pageSize)
        {
            return await _context.RetailerNotices
                .AsNoTracking()
                .OrderByDescending(n => n.UpdatedAt)
                .ThenBy(n => n.NoticeId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Returns the total number of notices.
        public async Task<int> CountAsync()
        {
            return await _context.RetailerNotices.CountAsync();
        }

        // Retrieves an individual notice.
        public async Task<RetailerNotice?> GetByIdAsync(int id)
        {
            return await _context.RetailerNotices
                .FirstOrDefaultAsync(n => n.NoticeId == id);
        }

        // Adds a new notice.
        public async Task AddAsync(RetailerNotice notice)
        {
            await _context.RetailerNotices.AddAsync(notice);
        }

        // Marks an existing notice for updating.
        public void Update(RetailerNotice notice)
        {
            _context.RetailerNotices.Update(notice);
        }

        // Removes a notice.
        public void Delete(RetailerNotice notice)
        {
            _context.RetailerNotices.Remove(notice);
        }

        // Checks whether the associated recall exists.
        public async Task<bool> RecallExistsAsync(int recallId)
        {
            return await _context.Recalls
                .AnyAsync(r => r.RecallId == recallId);
        }

        // Saves database changes.
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}