using OrderTrackingChallengeAPI.Models;

namespace OrderTrackingChallengeAPI.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrder(Order order, CancellationToken token);
        Task<Order?> GetOrderByIdempotencyKey(string idempotencyKey, string userId, CancellationToken token);
    }
}
