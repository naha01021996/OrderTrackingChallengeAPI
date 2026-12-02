using Microsoft.EntityFrameworkCore;
using OrderTrackingChallengeAPI.Data;
using OrderTrackingChallengeAPI.Enum;
using OrderTrackingChallengeAPI.Interfaces.Repositories;
using OrderTrackingChallengeAPI.Models;

namespace OrderTrackingChallengeAPI.Implementations.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly OrderTrackerDbContext _dbContext;
        private readonly IOrderRepository _orderRepository;

        public PaymentRepository(OrderTrackerDbContext dbContext, IOrderRepository orderRepository)
        {
            _dbContext = dbContext;
            _orderRepository = orderRepository;
        }

        public async Task<List<Order>> GetPendingOrders(CancellationToken cancellationToken)
        {
            return await _dbContext.Orders.Where(x => x.OrderStatus == 1)
                .OrderBy(x=>x.CreatedDate).AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<List<PaymentAttempt>> GetPaymentAttempts(int orderId, CancellationToken cancellationToken)
        {
            return await _dbContext.PaymentAttempts.Where(x => x.OrderId == orderId)
                .AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<PaymentAttempt> CreatePaymentAttempt(PaymentAttempt paymentAttempt, CancellationToken token)
        {
            await _dbContext.PaymentAttempts.AddAsync(paymentAttempt, token);
            await _dbContext.SaveChangesAsync(token);
            return paymentAttempt;
        }

        public async Task<bool> CompletePaymentAttempt(int orderId, int paymentAttemptId, bool isSuccess, 
            bool isFinalAttempt, CancellationToken token)
        {
            //begin db transaction
            using var transaction = await _dbContext.Database.BeginTransactionAsync(token);
            var paymentAttempt = await _dbContext.PaymentAttempts.Where(x => x.OrderId == orderId && x.PaymentAttemptId == paymentAttemptId
                && x.PaymentStatus == (int)PaymentStatus.Pending).FirstOrDefaultAsync(token);

            var newStatus = PaymentStatus.Pending;
            var orderStatus = OrderStatus.Pending;
            var reason = "Pending";
            if(paymentAttempt == null)
            {
                return false;
            }
            if (isSuccess)
            {
                newStatus = PaymentStatus.Success;
                orderStatus = OrderStatus.Paid;
                reason = "Payment Completed";
                //send email when payment succeeds
                OrderEmail orderEmail = new OrderEmail()
                {
                    CreatedDate = DateTime.Now.ToString("o"),
                    EmailStatus = (int)EmailStatus.Pending,
                    OrderId = orderId,
                };
                _dbContext.OrderEmails.Add(orderEmail);
            }
            if(!isSuccess && isFinalAttempt)
            {
                newStatus = PaymentStatus.Failed;
                orderStatus = OrderStatus.Failed;
                reason = "Final Payment Attempt also Failed";
                paymentAttempt.FailureReason = "All attempts failed";
            }
            if(!isSuccess && !isFinalAttempt)
            {
                newStatus = PaymentStatus.Failed;
                orderStatus = OrderStatus.Pending;
                reason = "Payment Attempt Failed";
                paymentAttempt.FailureReason = "Payment attempt failed";
            }
            paymentAttempt.CompletedDate = DateTime.Now.ToString("o");
            paymentAttempt.PaymentStatus = (int)newStatus;

            if (orderStatus == OrderStatus.Paid || orderStatus == OrderStatus.Failed)
                if (!await _orderRepository.UpdateOrderStatus(orderId, orderStatus, reason, token))
                    return false;
            await _dbContext.SaveChangesAsync(token);
            await transaction.CommitAsync(token);
            return true;
        }
    }
}
