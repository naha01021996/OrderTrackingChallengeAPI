namespace OrderTrackingChallengeAPI.DTOs.External
{
    public class DummyJsonProductResponseDTO
    {
        public List<DummyJsonProductDTO> Products { get; set; } = new List<DummyJsonProductDTO>();
        public int Total { get; set; }
        public int Skip { get; set; }
        public int Limit { get; set; }
    }
}
