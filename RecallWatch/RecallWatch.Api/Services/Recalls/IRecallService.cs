namespace RecallWatch.Api.Services.Recalls
{
    // Defines the business rules for recall operations.
    public interface IRecallService
    {
        Task<bool> IsValidProductAsync(int productId);

        Task<bool> CanDeleteRecallAsync(int recallId);

        Task<int> GetCountAsync();
    }

}