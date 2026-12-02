using OrderTrackingChallengeAPI.DTOs;
using OrderTrackingChallengeAPI.Interfaces.Repositories;
using OrderTrackingChallengeAPI.Interfaces.Services;

namespace OrderTrackingChallengeAPI.Implementations.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        //public async Task CreateOrder(CreateOrderRequestDTO order, CancellationToken token)
        //{
        //    //await _orderRepository.(order, token);
        //}
    }
}
