using RecallWatch.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace RecallWatch.Api.Repositories.Recalls
{
    // Defines the database operations required for recall management.
    public interface IRecallRepository
    {
        // Retrieves recalls with pagination.
        Task<IEnumerable<Recall>> GetAllAsync(
            int page, int pageSize);

        // Retrieves a specific recall using its ID.
        Task<Recall?> GetByIdAsync(int id);

        // Adds a new recall to the database context.
        Task AddAsync(Recall recall);

        // Marks an existing recall for updating.
        void Update(Recall recall);

        // Marks an existing recall for deletion.
        void Delete(Recall recall);

        // Checks whether the associated product exists.
        Task<bool> ProductExistsAsync(int productId);

        // Checks whether a recall has associated retailer notices.
        Task<bool> HasRetailerNoticesAsync(int recallId);

        // Saves pending changes to SQL Server.
        Task<bool> SaveChangesAsync();

        Task<int> CountAsync();
    }
}