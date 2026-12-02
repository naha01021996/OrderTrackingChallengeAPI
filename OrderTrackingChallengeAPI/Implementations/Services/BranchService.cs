using OrderTrackingChallengeAPI.DTOs;
using OrderTrackingChallengeAPI.Interfaces.Repositories;
using OrderTrackingChallengeAPI.Interfaces.Services;

namespace OrderTrackingChallengeAPI.Implementations.Services
{
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _branchRepository;

        public BranchService(IBranchRepository branchRepository)
        {
            _branchRepository = branchRepository;
        }

        public async Task<List<BranchDTO>> GetAllActiveBranches(CancellationToken token)
        {
            var branches = await _branchRepository.GetAllActiveBranches(token);
            return branches.Select(x=> new BranchDTO
            {
                BranchId = x.BranchId,
                Address = x.Address,
                BranchName = x.BranchName
            })?.ToList() ?? new List<BranchDTO>();
        }
    }
}
