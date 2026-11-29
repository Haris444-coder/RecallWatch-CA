using Microsoft.EntityFrameworkCore;
using RecallWatch.Api.Data;
using RecallWatch.Api.Models;

namespace RecallWatch.Api.Repositories.Recalls
{
    // Implements the database operations defined by IRecallRepository.
    public class RecallRepository : IRecallRepository
    {
        // Stores the Entity Framework database context.
        private readonly RecallWatchDbContext _context;

        // Receives the database context through dependency injection.
        public RecallRepository(RecallWatchDbContext context)
        {
            _context = context;
        }

        // Retrieves recall records with their associated products.
        public async Task<IEnumerable<Recall>> GetAllAsync(
            int page, int pageSize)
        {
            return await _context.Recalls
                .AsNoTracking()
                .Include(r => r.Product)
                .OrderByDescending(r => r.RecallDate)
                .ThenBy(r => r.RecallId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Retrieves a single recall using its primary key.
        public async Task<Recall?> GetByIdAsync(int id)
        {
            return await _context.Recalls
                .Include(r => r.Product)
                .FirstOrDefaultAsync(r => r.RecallId == id);
        }

        // Adds a new recall to the database context.
        public async Task AddAsync(Recall recall)
        {
            await _context.Recalls.AddAsync(recall);
        }

        // Marks an existing recall as modified.
        public void Update(Recall recall)
        {
            _context.Recalls.Update(recall);
        }

        // Marks an existing recall for deletion.
        public void Delete(Recall recall)
        {
            _context.Recalls.Remove(recall);
        }

        // Verifies that the supplied product ID exists.
        public async Task<bool> ProductExistsAsync(int productId)
        {
            return await _context.Products
                .AnyAsync(p => p.ProductId == productId);
        }

        // Checks whether the recall has associated retailer notices.
        public async Task<bool> HasRetailerNoticesAsync(int recallId)
        {
            return await _context.RetailerNotices
                .AnyAsync(n => n.RecallId == recallId);
        }

        // Commits pending database changes.
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<int> CountAsync()
        {
            return await _context.Recalls.CountAsync();
        }
    }
}