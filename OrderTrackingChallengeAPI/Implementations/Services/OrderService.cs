using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OrderTrackingChallengeAPI.DTOs;
using OrderTrackingChallengeAPI.Enum;
using OrderTrackingChallengeAPI.Interfaces.Repositories;
using OrderTrackingChallengeAPI.Interfaces.Services;
namespace OrderTrackingChallengeAPI.Implementations.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICatalogService _catalogService;
        private readonly IConfiguration _configuration;
        private readonly IBranchService _branchService;
        private readonly ILogger<OrderService> _logger;
        public OrderService(IOrderRepository orderRepository
            , ICatalogService catalogService
            , IConfiguration configuration
            , IBranchService branchService
            , ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _catalogService = catalogService;
            _configuration = configuration;
            _branchService = branchService;
            _logger = logger;
        }

        public async Task<CreateOrderResponseDTO> CreateOrder(CreateOrderRequestDTO order, string userId, CancellationToken token)
        {
            var existingOrder = await _orderRepository.GetOrderByIdempotencyKey(order.IdempotencyKey, userId, token);
            if (existingOrder != null)
            {
                _logger.LogWarning($"Order  already exists. Returning existing order. - {existingOrder.OrderId}");
                // Handle the case where the order already exists
                return new CreateOrderResponseDTO
                {
                    OrderId = existingOrder.OrderId,
                    OrderStatus = (OrderStatus)existingOrder.OrderStatus,
                    TotalAmount = existingOrder.TotalAmount / 100m
                };
            }

            var products = (await _catalogService.GetAllProducts(token)).ToDictionary(p => p.Id);
            order.Items.ForEach(item =>
            {
                var product = products.GetValueOrDefault(item.ProductId);
                if (product == null)
                {
                    throw new ArgumentException($"Product with ID {item.ProductId} does not exist.");
                }
                if(product.Stock < item.Quantity)
                {
                    throw new ArgumentException($"Product with ID {item.ProductId} does not have enough stock. Available: {product.Stock}, Requested: {item.Quantity}");
                }
            });

            //validate if duplicate product ids in the order items
            var duplicateProductIds = order.Items.GroupBy(i => i.ProductId)
                                                 .Where(g => g.Count() > 1)
                                                 .Select(g => g.Key)
                                                 .ToList();
            if (duplicateProductIds.Any())
            {
                throw new ArgumentException($"Duplicate product IDs found in the order items: {string.Join(", ", duplicateProductIds)}");
            }

            switch (order.FulfillmentType)
            {
                case FulfillmentType.Delivery:
                    if (string.IsNullOrEmpty(order.DeliveryAddress))
                    {
                        throw new ArgumentException("Delivery address is required for delivery orders.");
                    }
                    order.PickUpBranchId = null;
                    order.PickUpTime = null;
                    break;
                case FulfillmentType.Pickup:
                    if (!order.PickUpBranchId.HasValue || !order.PickUpTime.HasValue)
                    {
                        throw new ArgumentException("Pickup branch ID and pickup time are required for pickup orders.");
                    }
                    var branch = await _branchService.GetAllActiveBranches(token);
                    if (branch == null || !branch.Any(b => b.BranchId == order.PickUpBranchId.Value))
                    {
                        throw new ArgumentException("Selected pickup branch is not available.");
                    }
                    if(order.PickUpTime.Value < DateTime.Now)
                    {
                        throw new ArgumentException("Pickup time cannot be in the past.");
                    }
                    break;
                default:
                    throw new ArgumentException("Invalid fulfillment type.");
            }

            var deliveryFee = order.FulfillmentType == FulfillmentType.Pickup ? 0 : Convert.ToInt32(_configuration.GetValue<decimal>("OrderConfigurations:DeliveryFee") * 100);
            var orderRequest = new Models.Order
            {
                CreatedBy = userId,
                CreatedDate = DateTime.Now.ToString("o"),
                DeliveryAddress = order.DeliveryAddress,
                DeliveryFee = deliveryFee,
                FulfillmentType = (int)order.FulfillmentType,
                IdempotencyKey = order.IdempotencyKey,
                OrderItems = order.Items.Select(item => new Models.OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = products.GetValueOrDefault(item.ProductId).Title,
                    Quantity = item.Quantity,
                    AmountPerItem = Convert.ToInt32(products.GetValueOrDefault(item.ProductId).Price * 100),
                    TotalAmount = Convert.ToInt32(products.GetValueOrDefault(item.ProductId).Price * item.Quantity * 100)
                }).ToList(),
                OrderStatus = (int)OrderStatus.Pending,
                TotalAmount = order.Items.Sum(item => Convert.ToInt32(products.GetValueOrDefault(item.ProductId).Price * item.Quantity * 100)) + deliveryFee,
                PickUpBranchId = order.PickUpBranchId,
                PickUpTime = order.PickUpTime?.ToString("o"),
                UserId = userId,
                OrderStatusHistories = new List<Models.OrderStatusHistory>
                {
                    new Models.OrderStatusHistory
                    {
                        OrderStatus = (int)OrderStatus.Pending,
                        Reason = "Order creation",
                        ChangedDate = DateTime.Now.ToString("o")
                    }
                }
            };
            try
            {
                var response = await _orderRepository.CreateOrder(orderRequest, token);
                _logger.LogInformation($"Order  created successfully with Pending status. - {response.OrderId}");
                return new CreateOrderResponseDTO
                {
                    OrderId = response.OrderId,
                    OrderStatus = (OrderStatus)response.OrderStatus,
                    TotalAmount = response.TotalAmount / 100m
                };
            }
            catch(DbUpdateException ex)
            {
                if(ex.InnerException is SqliteException sqliteEx
      && sqliteEx.SqliteExtendedErrorCode == 2067)
                {
                    var existingOrder1 = await _orderRepository.GetOrderByIdempotencyKey(order.IdempotencyKey, userId, token);
                    if (existingOrder1 != null)
                    {
                        _logger.LogWarning($"Duplicate submission detected. Returning existing order - {existingOrder1.OrderId}.");
                        // Handle the case where the order already exists
                        return new CreateOrderResponseDTO
                        {
                            OrderId = existingOrder1.OrderId,
                            OrderStatus = (OrderStatus)existingOrder1.OrderStatus,
                            TotalAmount = existingOrder1.TotalAmount / 100m
                        };
                    }
                }
                throw;
            }
        }
    }
}
