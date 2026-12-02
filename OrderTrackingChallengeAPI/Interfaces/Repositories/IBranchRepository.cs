using OrderTrackingChallengeAPI.Models;

namespace OrderTrackingChallengeAPI.Interfaces.Repositories
{
    public interface IBranchRepository
    {
        Task<List<Branch>> GetAllActiveBranches(CancellationToken token);
    }
}
