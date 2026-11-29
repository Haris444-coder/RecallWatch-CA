using RecallWatch.Api.Models;

namespace RecallWatch.Api.Repositories.Products
{
    // Defines database operations for products.
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync(
            int page, int pageSize);

        Task<int> CountAsync();

        Task<Product?> GetByIdAsync(int id);

        Task AddAsync(Product product);

        void Update(Product product);

        void Delete(Product product);

        Task<bool> HasRecallsAsync(int productId);

        Task<bool> SaveChangesAsync();
    }
}