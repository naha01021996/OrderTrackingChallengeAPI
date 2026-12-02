using OrderTrackingChallengeAPI.Enum;
using OrderTrackingChallengeAPI.Models;

namespace OrderTrackingChallengeAPI.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<bool> CancelOrder(int orderId, string userId, CancellationToken token);
        Task<Order> CreateOrder(Order order, CancellationToken token);
        Task<Order?> GetOrderById(int orderId, string userId, CancellationToken token);
        Task<Order?> GetOrderByIdempotencyKey(string idempotencyKey, string userId, CancellationToken token);
        Task<List<Order>> GetOrders(string userId, CancellationToken token, int? status = null, FulfillmentType? fulfillment = null, DateTime? fromDate = null, DateTime? toDate = null);
        Task<bool> UpdateOrderStatus(int orderId, OrderStatus status, string reason, CancellationToken token, string userId = null);
    }
}
