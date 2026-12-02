using OrderTrackingChallengeAPI.Interfaces.Services;

namespace OrderTrackingChallengeAPI.Implementations.Services
{
    public class PaymentService : IPaymentService
    {

        public async Task<bool> ProcessPayment(int orderId, decimal amount, CancellationToken token)
        {
            await Task.Delay(Random.Shared.Next(2000, 5001), token);

            var randonNo = Random.Shared.NextDouble();
            if(randonNo <= 0.2)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
