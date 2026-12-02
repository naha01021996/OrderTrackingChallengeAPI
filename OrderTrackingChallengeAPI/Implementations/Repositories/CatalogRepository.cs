using Microsoft.EntityFrameworkCore;
using OrderTrackingChallengeAPI.Data;
using OrderTrackingChallengeAPI.Interfaces.Repositories;
using OrderTrackingChallengeAPI.Models;

namespace OrderTrackingChallengeAPI.Implementations.Repositories
{
    public class CatalogRepository : ICatalogRepository
    {
        private readonly OrderTrackerDbContext _dbContext;
        public CatalogRepository(OrderTrackerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Product>> GetAllProducts(CancellationToken token)
        {
            return await _dbContext.Products.Where(x => x.IsActive == 1).AsNoTracking().ToListAsync(token);
        }

        public async Task<List<Category>> GetAllCategories(CancellationToken token)
        {
            return await _dbContext.Categories.Where(x => x.IsActive == 1).AsNoTracking().ToListAsync(token);
        }

        public async Task<Product?> GetProductById(int productId, CancellationToken token)
        {
            return await _dbContext.Products.AsNoTracking().FirstOrDefaultAsync(x => x.ProductId == productId && x.IsActive == 1, token);
        }

        public async Task<string?> GetLastSyncedDate(CancellationToken token)
        {
            return await _dbContext.CatalogSyncStates.Select(x => x.LastSuccessfulSyncDate).AsNoTracking().FirstOrDefaultAsync(token);
        }

        public async Task SyncCatalogData(List<Category> categories, List<Product> products, CancellationToken token)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(token);
            await _dbContext.Products.ExecuteDeleteAsync(token);
            await _dbContext.Categories.ExecuteDeleteAsync(token);

            await _dbContext.Categories.AddRangeAsync(categories, token);
            await _dbContext.Products.AddRangeAsync(products, token);

            var lastSyncState = await _dbContext.CatalogSyncStates.FirstOrDefaultAsync(token);
            if (lastSyncState != null)
            {
                lastSyncState.LastSuccessfulSyncDate = DateTime.UtcNow.ToString("o");
            }
            else
            {
                await _dbContext.CatalogSyncStates.AddAsync(new CatalogSyncState { LastSuccessfulSyncDate = DateTime.UtcNow.ToString("o") }, token);
            }
            await _dbContext.SaveChangesAsync(token);
            await transaction.CommitAsync(token);
        }
    }
}
