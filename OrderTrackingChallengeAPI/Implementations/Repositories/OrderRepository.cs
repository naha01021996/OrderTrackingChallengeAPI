using Microsoft.EntityFrameworkCore;
using OrderTrackingChallengeAPI.Data;
using OrderTrackingChallengeAPI.Enum;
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

        public async Task<Order?> GetOrderById(int orderId, string userId, CancellationToken token)
        {
            return await _dbContext.Orders.Where(x=>x.OrderId == orderId && x.UserId == userId)
                .Include(x => x.OrderItems)
                .Include(x => x.OrderStatusHistories).AsNoTracking().FirstOrDefaultAsync(token);
        }

        public async Task<List<Order>> GetOrders(string userId, CancellationToken token, 
            int? status = null, FulfillmentType? fulfillment = null, 
            DateTime? fromDate = null, DateTime? toDate = null)
        {
            IQueryable<Order> query = _dbContext.Orders.Where(x => x.UserId == userId).AsNoTracking();
            if (status.HasValue)
            {
                query = query.Where(x=>x.OrderStatus == status.Value);
            }
            if(fulfillment != null)
            {
                query = query.Where(x=>x.FulfillmentType == (int)fulfillment);
            }
            if (fromDate != null) 
            {
                string fromDateString = fromDate?.ToString("yyyy-MM-dd") ?? "";
                query = query.Where(x => string.Compare(x.CreatedDate, fromDateString) >= 0);
            }
            if (toDate != null)
            {
                string toDateString = toDate?.AddDays(1).ToString("yyyy-MM-dd") ?? "";
                query = query.Where(x => string.Compare(x.CreatedDate, toDateString) < 0);
            }

            return await query.OrderByDescending(x=>x.CreatedDate).ToListAsync(token);
        }

        public async Task<bool> CancelOrder(int orderId, string userId, CancellationToken token)
        {
            var order = await _dbContext.Orders.Where(x => x.UserId == userId && x.OrderId == orderId).FirstOrDefaultAsync(token);
            if(order == null) return false;
            if (order.OrderStatus != (int)OrderStatus.Pending) return false;
            order.OrderStatus = (int)OrderStatus.Cancelled;
            order.OrderStatusHistories.Add(new OrderStatusHistory
            {
                ChangedDate = DateTime.Now.ToString("o"),
                OrderId = orderId,
                OrderStatus = order.OrderStatus,
                Reason = "Cancelled by User"
            });
            await _dbContext.SaveChangesAsync(token); return true;
        }
    }
}
