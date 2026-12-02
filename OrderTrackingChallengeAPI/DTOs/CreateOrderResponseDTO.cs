using OrderTrackingChallengeAPI.Enum;

namespace OrderTrackingChallengeAPI.DTOs
{
    public class CreateOrderResponseDTO
    {
        public int OrderId { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
