using System.Text.Json.Serialization;
namespace LogisticsAPI.Models
{
    public class Province
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [JsonIgnore]
        public ICollection<District> Districts { get; set; }
    }
} 