using LogisticsAPI.Data;
using LogisticsAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LogisticsAPI.Services
{
    public class AddressService : IAddressService
    {
        private readonly AppDbContext _context;

        public AddressService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProvinceDto>> GetProvincesAsync()
        {
            return await _context.Provinces
                .Select(p => new ProvinceDto { Id = p.Id, Name = p.Name })
                .ToListAsync();
        }

        public async Task<IEnumerable<DistrictDto>> GetDistrictsByProvinceAsync(int provinceId)
        {
            return await _context.Districts
                .Where(d => d.ProvinceId == provinceId)
                .Select(d => new DistrictDto { Id = d.Id, Name = d.Name, ProvinceId = d.ProvinceId })
                .ToListAsync();
        }
    }
}