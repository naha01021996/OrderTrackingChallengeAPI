using OrderTrackingChallengeAPI.DTOs;

namespace OrderTrackingChallengeAPI.Interfaces.Services
{
    public interface IBranchService
    {
        Task<List<BranchDTO>> GetAllActiveBranches(CancellationToken token);
    }
}
