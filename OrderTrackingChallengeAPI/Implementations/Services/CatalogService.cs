using OrderTrackingChallengeAPI.DTOs;
using OrderTrackingChallengeAPI.Interfaces.Clients;
using OrderTrackingChallengeAPI.Interfaces.Repositories;
using OrderTrackingChallengeAPI.Interfaces.Services;

namespace OrderTrackingChallengeAPI.Implementations.Services
{
    public class CatalogService : ICatalogService
    {
        private readonly IDummyJsonClient _dummyJsonClient;
        private readonly ICatalogRepository _catalogRepository;
        private readonly ILogger<CatalogService> _logger;
        private readonly IConfiguration _configuration;

        public CatalogService(IDummyJsonClient dummyJsonClient, ICatalogRepository catalogRepository, ILogger<CatalogService> logger, IConfiguration configuration)
        {
            _dummyJsonClient = dummyJsonClient;
            _catalogRepository = catalogRepository;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<List<ProductDTO>> GetAllProducts(CancellationToken token)
        {
            await EnsureFreshCatalogData(token);
                
            var response = await _catalogRepository.GetAllProducts(token);
            return response.Select(x=> new ProductDTO
            {
                Id = x.ProductId,
                Title = x.ProductName,
                Description = x.Description,
                Category = x.CategoryCode,
                Price = x.Price/100m,
                Rating = x.Rating,
                Stock = x.Stock,
                Thumbnail = x.Thumbnail
            }).ToList();
        }

        public async Task<List<CategoryDTO>> GetAllCategories(CancellationToken token)
        {
            await EnsureFreshCatalogData(token);
            var response = await _catalogRepository.GetAllCategories(token);
            return response.Select(x => new CategoryDTO
            {
                CategoryCode = x.CategoryCode,
                CategoryName = x.CategoryName,
                Url  = x.Url
            }).ToList();
        }

        public async Task<ProductDTO?> GetProductById(int productId, CancellationToken token)
        {
            await EnsureFreshCatalogData(token);
            var response = await _catalogRepository.GetProductById(productId, token);
            return response == null ? null : new ProductDTO
            {
                Id = response.ProductId,
                Title = response.ProductName,
                Description = response.Description,
                Category = response.CategoryCode,
                Price = response.Price/100m,
                Rating = response.Rating,
                Stock = response.Stock,
                Thumbnail = response.Thumbnail
            };
        }

        private async Task EnsureFreshCatalogData(CancellationToken token)
        {
            var lastSyncedDate = await _catalogRepository.GetLastSyncedDate(token);
            var CacheDurationMinutes = _configuration.GetValue<int>("DummyJson:CacheDurationMinutes", 30);
            if (string.IsNullOrEmpty(lastSyncedDate) || (DateTime.Now - Convert.ToDateTime(lastSyncedDate)).TotalMinutes >= CacheDurationMinutes)
            {
                //sync the data
                try
                {
                    var productResponse = await _dummyJsonClient.GetProducts(token);
                    var products = productResponse.Products
                        .Select(x=> new Models.Product
                        {
                            ProductName = x.Title,
                            Description = x.Description,
                            AvailabilityStatus = x.AvailabilityStatus,
                            CategoryCode = x.Category,
                            Price = Convert.ToInt32(Convert.ToDecimal(x.Price) * 100),
                            ProductId = x.Id,
                            Rating = x.Rating,
                            Stock = x.Stock,
                            Thumbnail = x.Thumbnail,
                            IsActive = 1
                        }).ToList();
                    var categories = (await _dummyJsonClient.GetCategories(token))
                        .Select(x=>new Models.Category 
                        { 
                            CategoryCode = x.Slug,
                            CategoryName = x.Name,
                            Url = x.Url,
                            IsActive = 1
                        }).ToList();
                    if(products != null && products.Count > 0 && products.Count == productResponse.Total 
                        && categories != null && categories.Count > 0 && products.All(x=>x.Price>=0 && x.Stock >=0)
                        && categories.All(x=>!string.IsNullOrEmpty(x.CategoryCode)))
                        await _catalogRepository.SyncCatalogData(categories, products, token);
                    else
                    {
                        throw new InvalidDataException();
                    }
                }
                catch (Exception ex)
                {
                    token.ThrowIfCancellationRequested();
                    _logger.LogError(ex, "Error occurred while fetching data from API.");
                    if (string.IsNullOrEmpty(lastSyncedDate))
                    {
                        throw new HttpRequestException("No data available in the database and failed to fetch from API.", null, System.Net.HttpStatusCode.ServiceUnavailable);
                    }
                }
            }
        }
    }
}
