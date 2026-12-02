using OrderTrackingChallengeAPI.Enum;

namespace OrderTrackingChallengeAPI.DTOs
{
    public class CreateOrderRequestDTO
    {
        public string IdempotencyKey { get; set; }
        public FulfillmentType FulfillmentType { get; set; }
        public string? DeliveryAddress { get; set; }
        public int? PickUpBranchId { get; set; }
        public DateTime? PickUpTime { get; set; }
        public List<OrderItemRequestDTO> Items { get; set; }

    }
}
