namespace OrderTrackingChallengeAPI.DTOs
{
    public class OrderItemDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal AmountPerItem { get; set; }
        public decimal TotalAmount { get; set; }
    }
}