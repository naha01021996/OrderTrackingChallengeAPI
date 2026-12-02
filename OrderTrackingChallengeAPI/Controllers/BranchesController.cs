using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderTrackingChallengeAPI.DTOs;
using OrderTrackingChallengeAPI.Interfaces.Services;

namespace OrderTrackingChallengeAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BranchesController : ControllerBase
    {
        private readonly IBranchService _branchService;
        public BranchesController(IBranchService branchService)
        {
            _branchService = branchService;
        }

        [HttpGet("GetAllActiveBranches")]
        public async Task<ActionResult<List<BranchDTO>>> GetAllActiveBranches(CancellationToken token)
        {
            var branches = await _branchService.GetAllActiveBranches(token);
            return Ok(branches);
        }
    }
}
