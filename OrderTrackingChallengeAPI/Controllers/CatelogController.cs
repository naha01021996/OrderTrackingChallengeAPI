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
    public class CatelogController : ControllerBase
    {
        private readonly ICatalogService _catalogService;
        public CatelogController(ICatalogService catalogService)
        {
            _catalogService = catalogService;
        }

        [HttpGet("GetAllProducts")]
        public async Task<ActionResult<List<ProductDTO>>> GetAllProducts(CancellationToken token)
        {
            var products = await _catalogService.GetAllProducts(token);
            return Ok(products);
        }

        [HttpGet("GetAllCategories")]
        public async Task<ActionResult<List<CategoryDTO>>> GetAllCategories(CancellationToken token)
        {
            var categories = await _catalogService.GetAllCategories(token);
            return Ok(categories);
        }

        [HttpGet("GetProductById/{productId}")]
        public async Task<ActionResult<ProductDTO>> GetProductById(int productId, CancellationToken token)
        {
            var product = await _catalogService.GetProductById(productId, token);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
    }
}
