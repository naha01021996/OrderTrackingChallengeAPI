using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderTrackingChallengeAPI.DTOs;
using OrderTrackingChallengeAPI.Enum;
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

        [HttpGet("GetOrders")]
        public async Task<ActionResult<List<OrderSummaryDTO>>> GetOrders(CancellationToken token, [FromQuery] int? status = null, [FromQuery] FulfillmentType? fulfillment = null, [FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var response = await _orderService.GetOrders(userId, token, status, fulfillment, fromDate, toDate);
            return Ok(response);
        }

        [HttpGet("GetOrderById")]
        public async Task<ActionResult<OrderDetailsDTO>> GetOrderById([FromQuery]int orderId, CancellationToken token)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var response = await _orderService.GetOrderDetailsById(orderId, userId, token);
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [HttpPost("CancelOrder")]
        public async Task<ActionResult<bool>> CancelOrder([FromBody] int orderId, CancellationToken token)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var getOrderDetails = await _orderService.GetOrderDetailsById(orderId, userId, token);
            if (getOrderDetails == null)
            {
                return NotFound();
            }

            var response = await _orderService.CancelOrder(orderId, userId, token);
            if (!response)
            {
                return Conflict();
            }
            return Ok(response);
        }
    }
}
