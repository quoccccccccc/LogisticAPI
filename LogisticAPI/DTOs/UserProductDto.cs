namespace LogisticsAPI.DTOs
{
    public class UserProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Weight { get; set; }
        public double Length { get; set; }
        public string? ImageUrl { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public decimal DefaultValue { get; set; }
        public int UserId { get; set; }
    }
}