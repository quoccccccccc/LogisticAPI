namespace LogisticsAPI.DTOs
{
    public class ProvinceDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class DistrictDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ProvinceId { get; set; }
    }
}