
using OrderTrackingChallengeAPI.Models;

namespace OrderTrackingChallengeAPI.Interfaces.Repositories
{
    public interface IPaymentRepository
    {
        Task<bool> CompletePaymentAttempt(int orderId, int paymentAttemptId, bool isSuccess, bool isFinalAttempt, CancellationToken token);
        Task<PaymentAttempt> CreatePaymentAttempt(PaymentAttempt paymentAttempt, CancellationToken token);
        Task<List<PaymentAttempt>> GetPaymentAttempts(int orderId, CancellationToken cancellationToken);
        Task<List<Order>> GetPendingOrders(CancellationToken cancellationToken);
    }
}
