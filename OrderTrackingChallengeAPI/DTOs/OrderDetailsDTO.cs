namespace OrderTrackingChallengeAPI.DTOs
{
    public class OrderDetailsDTO : OrderSummaryDTO
    {
        public decimal DeliveryFee { get; set; }
        public string? DeliveryAddress { get; set; }
        public int? PickUpBranchId { get; set;  }
        public string? PickUpTime { get; set; }
        public string? FailureReason { get; set; }
        public List<OrderItemDTO> Items { get; set; }
        public List<OrderStatusHistoryDTO> StatusHistory { get; set; }
    }
}
