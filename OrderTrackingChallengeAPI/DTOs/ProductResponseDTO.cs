namespace OrderTrackingChallengeAPI.DTOs
{
    public class ProductResponseDTO
    {
        public List<ProductDTO> Products { get; set; } = new List<ProductDTO>();
        public int Total { get; set; }
        public int Skip { get; set; }
        public int Limit { get; set; }
    }
}
