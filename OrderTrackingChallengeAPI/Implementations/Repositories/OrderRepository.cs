using Microsoft.EntityFrameworkCore;
using OrderTrackingChallengeAPI.Data;
using OrderTrackingChallengeAPI.Interfaces.Repositories;
using OrderTrackingChallengeAPI.Models;

namespace OrderTrackingChallengeAPI.Implementations.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderTrackerDbContext _dbContext;
        public OrderRepository(OrderTrackerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Order> CreateOrder(Order order, CancellationToken token)
        {
            await _dbContext.Orders.AddAsync(order, token);
            await _dbContext.SaveChangesAsync(token);
            return order;
        }

        public async Task<Order?> GetOrderByIdempotencyKey(string idempotencyKey, string userId, CancellationToken token)
        {
            return await _dbContext.Orders.Where(x=>x.IdempotencyKey == idempotencyKey && x.UserId == userId).AsNoTracking().FirstOrDefaultAsync(token);
        }
    }
}
