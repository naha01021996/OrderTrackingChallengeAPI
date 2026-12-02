using OrderTrackingChallengeAPI.Enum;

namespace OrderTrackingChallengeAPI.DTOs
{
    public class OrderSummaryDTO
    {
        public int OrderId { get; set; }
        public OrderStatus OrderStatus{ get; set; }
        public FulfillmentType FulfillmentType { get; set; }
        public decimal TotalAmount { get; set; }
        public string CreatedDate { get; set; }
    }
}
