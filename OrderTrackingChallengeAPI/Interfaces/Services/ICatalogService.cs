using OrderTrackingChallengeAPI.DTOs;

namespace OrderTrackingChallengeAPI.Interfaces.Services
{
    public interface ICatalogService
    {
        Task<List<CategoryDTO>> GetAllCategories(CancellationToken token);
        Task<List<ProductDTO>> GetAllProducts(CancellationToken token);
        Task<ProductDTO?> GetProductById(int productId, CancellationToken token);
    }
}
