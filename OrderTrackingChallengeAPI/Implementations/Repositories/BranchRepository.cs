using Microsoft.EntityFrameworkCore;
using OrderTrackingChallengeAPI.Data;
using OrderTrackingChallengeAPI.Interfaces.Repositories;
using OrderTrackingChallengeAPI.Models;

namespace OrderTrackingChallengeAPI.Implementations.Repositories
{
    public class BranchRepository : IBranchRepository
    {
        private readonly OrderTrackerDbContext _dbContext;

        public BranchRepository(OrderTrackerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Branch>> GetAllActiveBranches(CancellationToken token)
        {
            return await _dbContext.Branches.Where(x=>x.IsActive == 1).OrderBy(x=>x.BranchName)
                .AsNoTracking()
                .ToListAsync(token);    
        }
    }
}
