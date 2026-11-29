using RecallWatch.Api.Repositories.Products;

namespace RecallWatch.Api.Services.Products
{
    // Handles product business-rule validation.
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        // Prevents deleting products with associated recalls.
        public async Task<bool> CanDeleteProductAsync(
            int productId)
        {
            if (productId <= 0)
                return false;

            bool hasRecalls =
                await _repository.HasRecallsAsync(productId);

            return !hasRecalls;
        }
    }
}