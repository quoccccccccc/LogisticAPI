using LogisticsAPI.DTOs;

namespace LogisticsAPI.Services
{
    public interface IAddressService
    {
        Task<IEnumerable<ProvinceDto>> GetProvincesAsync();
        Task<IEnumerable<DistrictDto>> GetDistrictsByProvinceAsync(int provinceId);
    }
}