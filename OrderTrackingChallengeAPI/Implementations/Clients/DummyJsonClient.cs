using OrderTrackingChallengeAPI.DTOs.External;
using OrderTrackingChallengeAPI.Interfaces.Clients;

namespace OrderTrackingChallengeAPI.Implementations.Clients
{
    public class DummyJsonClient : IDummyJsonClient
    {
        private readonly HttpClient _httpClient;
        public DummyJsonClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<DummyJsonProductResponseDTO> GetProducts(CancellationToken token)
        {
            var response = await _httpClient.GetFromJsonAsync<DummyJsonProductResponseDTO>("/products?limit=0", token);
            if(response == null)
            {
                throw new InvalidDataException("Failed to retrieve products from DummyJson API.");
            }
            return response;
        }

        public async Task<List<DummyJsonCategoryDTO>> GetCategories(CancellationToken token)
        {
            var response = await _httpClient.GetFromJsonAsync<List<DummyJsonCategoryDTO>>("/products/categories", token);
            if(response == null)
            {
                throw new InvalidDataException("Failed to retrieve categories from DummyJson API.");
            }
            return response;
        }
    }
}
