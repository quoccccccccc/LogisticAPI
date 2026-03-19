using LogisticsAPI.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AddressesController : ControllerBase
{
    private readonly IAddressService _addressService;

    public AddressesController(IAddressService addressService)
    {
        _addressService = addressService;
    }

    [HttpGet("provinces")]
    public async Task<IActionResult> GetProvinces() => Ok(await _addressService.GetProvincesAsync());

    [HttpGet("provinces/{provinceId}/districts")]
    public async Task<IActionResult> GetDistricts(int provinceId) => Ok(await _addressService.GetDistrictsByProvinceAsync(provinceId));
}