using OrderTrackingChallengeAPI.Models;

namespace OrderTrackingChallengeAPI.Interfaces.Repositories
{
    public interface ICatalogRepository
    {
        Task<List<Category>> GetAllCategories(CancellationToken token);
        Task<List<Product>> GetAllProducts(CancellationToken token);
        Task<string?> GetLastSyncedDate(CancellationToken token);
        Task<Product?> GetProductById(int productId, CancellationToken token);
        Task SyncCatalogData(List<Category> categories, List<Product> products, CancellationToken token);
    }
}
