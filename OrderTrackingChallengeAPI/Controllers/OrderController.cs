using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderTrackingChallengeAPI.DTOs;
using OrderTrackingChallengeAPI.Interfaces.Services;
using System.Security.Claims;

namespace OrderTrackingChallengeAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly ILogger<OrderController> _logger;
        private readonly IOrderService _orderService;

        public OrderController(ILogger<OrderController> logger, IOrderService orderService)
        {
            _logger = logger;
            _orderService = orderService;
        }

        [HttpPost("CreateOrder")]
        public async Task<ActionResult<CreateOrderResponseDTO>> CreateOrder([FromBody] CreateOrderRequestDTO orderDto, CancellationToken token)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }   
            // Logic to create an order
            var response = await _orderService.CreateOrder(orderDto, userId, token);
            return StatusCode(StatusCodes.Status201Created, response);
        }

    }
}
