using System.ComponentModel.DataAnnotations;

namespace OrderTrackingChallengeAPI.DTOs
{
    public class OrderItemRequestDTO
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
