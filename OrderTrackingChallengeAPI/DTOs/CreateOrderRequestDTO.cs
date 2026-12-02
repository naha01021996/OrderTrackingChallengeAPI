using OrderTrackingChallengeAPI.Enum;
using System.ComponentModel.DataAnnotations;

namespace OrderTrackingChallengeAPI.DTOs
{
    public class CreateOrderRequestDTO
    {
        [Required]
        public string IdempotencyKey { get; set; }
        [EnumDataType(typeof(FulfillmentType))]
        public FulfillmentType FulfillmentType { get; set; }
        public string? DeliveryAddress { get; set; }
        public int? PickUpBranchId { get; set; }
        public DateTime? PickUpTime { get; set; }
        [Required]
        [MinLength(1)]
        public List<OrderItemRequestDTO> Items { get; set; }

    }
}
