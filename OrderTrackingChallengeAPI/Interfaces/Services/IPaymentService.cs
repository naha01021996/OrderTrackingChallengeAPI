
namespace OrderTrackingChallengeAPI.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<bool> ProcessPayment(int orderId, decimal amount, CancellationToken token);
    }
}
