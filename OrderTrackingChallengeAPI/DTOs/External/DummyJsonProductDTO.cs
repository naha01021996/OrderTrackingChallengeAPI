namespace OrderTrackingChallengeAPI.DTOs.External
{
    public class DummyJsonProductDTO
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string Description { get; set; } = string.Empty;
        public string AvailabilityStatus { get; set; } = string.Empty;
        public required string Category { get; set; }
        public decimal Price { get; set; }
        public double Rating { get; set; }
        public int Stock { get; set; }
        public string Thumbnail { get; set; } = string.Empty;
    }
}
