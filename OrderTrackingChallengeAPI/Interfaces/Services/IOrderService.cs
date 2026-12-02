using OrderTrackingChallengeAPI.DTOs;
using OrderTrackingChallengeAPI.Enum;

namespace OrderTrackingChallengeAPI.Interfaces.Services
{
    public interface IOrderService
    {
        Task<bool> CancelOrder(int orderId, string userId, CancellationToken token);
        Task<CreateOrderResponseDTO> CreateOrder(CreateOrderRequestDTO order, string userId, CancellationToken token);
        Task<OrderDetailsDTO?> GetOrderDetailsById(int orderId, string userId, CancellationToken token);
        Task<List<OrderSummaryDTO>> GetOrders(string userId, CancellationToken token, int? status = null, FulfillmentType? fulfillment = null, DateTime? fromDate = null, DateTime? toDate = null);
    }
}
