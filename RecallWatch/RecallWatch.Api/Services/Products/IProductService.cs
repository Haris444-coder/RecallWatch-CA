namespace RecallWatch.Api.Services.Products
{
    // Defines product business rules.
    public interface IProductService
    {
        Task<bool> CanDeleteProductAsync(int productId);
    }
}