using RecallWatch.Api.Repositories.Recalls;

namespace RecallWatch.Api.Services.Recalls
{
    // Handles business-rule validation for recalls.
    public class RecallService : IRecallService
    {
        private readonly IRecallRepository _repository;

        public RecallService(IRecallRepository repository)
        {
            _repository = repository;
        }

        // Business Rule 1:
        // Every recall must reference an existing product.
        public async Task<bool> IsValidProductAsync(int productId)
        {
            if (productId <= 0)
                return false;

            return await _repository.ProductExistsAsync(productId);
        }

        // Business Rule 2:
        // Recalls with associated retailer notices
        // cannot be deleted.
        public async Task<bool> CanDeleteRecallAsync(int recallId)
        {
            if (recallId <= 0)
                return false;

            bool hasNotices =
                await _repository.HasRetailerNoticesAsync(recallId);

            return !hasNotices;
        }

        public Task<int> GetCountAsync()
        {
            return _repository.CountAsync();
        }
    }
}