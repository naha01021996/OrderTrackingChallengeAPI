using OrderTrackingChallengeAPI.Enum;

namespace OrderTrackingChallengeAPI.DTOs
{
    public class OrderStatusHistoryDTO
    {
        public OrderStatus OrderStatus { get; set; }
        public string ChangedDate { get; set; }
        public string Reason { get; set; }
    }
}