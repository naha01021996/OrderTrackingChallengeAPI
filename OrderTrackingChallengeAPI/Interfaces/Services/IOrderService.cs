using OrderTrackingChallengeAPI.DTOs;

namespace OrderTrackingChallengeAPI.Interfaces.Services
{
    public interface IOrderService
    {
        Task<CreateOrderResponseDTO> CreateOrder(CreateOrderRequestDTO order, string userId, CancellationToken token);
    }
}
