using Microsoft.EntityFrameworkCore;
using RecallWatch.Api.Data;
using RecallWatch.Api.Models;

namespace RecallWatch.Api.Repositories.Products
{
    // Handles Product database operations using Entity Framework.
    public class ProductRepository : IProductRepository
    {
        private readonly RecallWatchDbContext _context;

        public ProductRepository(RecallWatchDbContext context)
        {
            _context = context;
        }

        // Retrieves a paginated list of products.
        public async Task<IEnumerable<Product>> GetAllAsync(
            int page, int pageSize)
        {
            return await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.ProductId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Returns the total number of products.
        public async Task<int> CountAsync()
        {
            return await _context.Products.CountAsync();
        }

        // Retrieves an individual product.
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        // Adds a product to the database context.
        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        // Marks an existing product for updating.
        public void Update(Product product)
        {
            _context.Products.Update(product);
        }

        // Removes a product from the database context.
        public void Delete(Product product)
        {
            _context.Products.Remove(product);
        }

        // Checks whether the product has associated recalls.
        public async Task<bool> HasRecallsAsync(int productId)
        {
            return await _context.Recalls
                .AnyAsync(r => r.ProductId == productId);
        }

        // Saves pending database changes.
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}