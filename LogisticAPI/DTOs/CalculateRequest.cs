namespace LogisticsAPI.DTOs
{
    public class CalculateRequest
    {
        public int SenderDistrictId { get; set; }
        public int ReceiverDistrictId { get; set; }
        public int ServiceTypeId { get; set; }
        public double Weight { get; set; } // kg
        public double Length { get; set; } // cm
        public double Width { get; set; }  // cm
        public double Height { get; set; } // cm
    }
}