using OrderTrackingChallengeAPI.DTOs.External;

namespace OrderTrackingChallengeAPI.Interfaces.Clients
{
    public interface IDummyJsonClient
    {
        Task<List<DummyJsonCategoryDTO>> GetCategories(CancellationToken token);
        Task<DummyJsonProductResponseDTO> GetProducts(CancellationToken token);
    }
}
