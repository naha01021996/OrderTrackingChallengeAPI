
using OrderTrackingChallengeAPI.Enum;
using OrderTrackingChallengeAPI.Interfaces.Repositories;
using OrderTrackingChallengeAPI.Interfaces.Services;

namespace OrderTrackingChallengeAPI.BackgroundServices
{
    public class OrderProcessingWorker : BackgroundService
    {
        private readonly IServiceScopeFactory serviceScopeFactory;
        private readonly ILogger<OrderProcessingWorker> _logger;

        public OrderProcessingWorker(IServiceScopeFactory serviceScopeFactory, ILogger<OrderProcessingWorker> logger)
        {
            this.serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while(!stoppingToken.IsCancellationRequested)
            {
                using var scope = this.serviceScopeFactory.CreateScope();
                var paymentRepository = scope.ServiceProvider.GetRequiredService<IPaymentRepository>();
                var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();

                var paymentService = scope.ServiceProvider.GetRequiredService<IPaymentService>();

                var orders = await paymentRepository.GetPendingOrders(stoppingToken);

                foreach (var order in orders)
                {
                    // Payment processing logic
                    var payemntAttempts = await paymentRepository.GetPaymentAttempts(order.OrderId, stoppingToken);
                    var paymentAttempt = payemntAttempts.FirstOrDefault(
                        x => x.PaymentStatus == (int)PaymentStatus.Pending);
                    if (paymentAttempt == null)
                    { 
                        var maxAtt = payemntAttempts.Select(x => x.AttemptNumber).DefaultIfEmpty(0).Max();
                        if (maxAtt >= 4) {
                            //don't create new payment attempt and return failed
                            await orderRepository.UpdateOrderStatus(order.OrderId, OrderStatus.Failed, "All Payment Attempts failed", stoppingToken);
                            continue;
                        }
                        paymentAttempt = await paymentRepository.CreatePaymentAttempt(new Models.PaymentAttempt()
                        {
                            StartedDate = DateTime.Now.ToString("o"),
                            OrderId = order.OrderId,
                            PaymentStatus = (int)PaymentStatus.Pending,
                            AttemptNumber = maxAtt + 1
                        }, stoppingToken);
                    }
                    var isSuccess = await paymentService.ProcessPayment(order.OrderId, order.TotalAmount/100m, stoppingToken);
                    await paymentRepository.CompletePaymentAttempt(order.OrderId, paymentAttempt.PaymentAttemptId, isSuccess, paymentAttempt.AttemptNumber >= 4, stoppingToken);

                }
                await Task.Delay(2000, stoppingToken);
            }
        }
    }
}
