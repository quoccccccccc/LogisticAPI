using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogisticsAPI.Data;
using LogisticsAPI.Models;
using LogisticsAPI.DTOs; // Đảm bảo đã thêm namespace này

namespace LogisticAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AddressBooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AddressBooksController(AppDbContext context)
        {
            _context = context;
        }

        // Helper lấy UserId từ Token
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return string.IsNullOrEmpty(userIdClaim) ? 0 : int.Parse(userIdClaim);
        }

        // 1. GET: api/AddressBooks
        // Trả về danh sách rút gọn qua AddressBookDto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AddressBookDto>>> GetAddressBooks()
        {
            int userId = GetCurrentUserId();

            var addresses = await _context.AddressBooks
                .Where(a => a.UserId == userId)
                .Include(a => a.District)
                    .ThenInclude(d => d.Province)
                .Select(a => new AddressBookDto
                {
                    Id = a.Id,
                    ContactName = a.ContactName,
                    PhoneNumber = a.PhoneNumber,
                    AddressDetail = a.AddressDetail,
                    DistrictId = a.DistrictId,
                    DistrictName = a.District.Name,
                    ProvinceName = a.District.Province.Name,
                    IsDefault = a.IsDefault,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return Ok(addresses);
        }

        // 2. GET: api/AddressBooks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AddressBookDto>> GetAddressBook(int id)
        {
            int userId = GetCurrentUserId();

            var address = await _context.AddressBooks
                .Include(a => a.District)
                    .ThenInclude(d => d.Province)
                .Where(a => a.Id == id && a.UserId == userId)
                .Select(a => new AddressBookDto
                {
                    Id = a.Id,
                    ContactName = a.ContactName,
                    PhoneNumber = a.PhoneNumber,
                    AddressDetail = a.AddressDetail,
                    DistrictId = a.DistrictId,
                    DistrictName = a.District.Name,
                    ProvinceName = a.District.Province.Name,
                    IsDefault = a.IsDefault,
                    CreatedAt = a.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (address == null) return NotFound(new { message = "Địa chỉ không tồn tại hoặc không thuộc quyền sở hữu của bạn." });

            return Ok(address);
        }

        // 3. POST: api/AddressBooks
        // Sử dụng CreateAddressBookDto để nhận dữ liệu đầu vào sạch
        [HttpPost]
        public async Task<IActionResult> PostAddressBook(CreateAddressBookDto dto)
        {
            int userId = GetCurrentUserId();

            // Ánh xạ từ DTO sang Model
            var addressBook = new AddressBook
            {
                UserId = userId,
                ContactName = dto.ContactName,
                PhoneNumber = dto.PhoneNumber,
                AddressDetail = dto.AddressDetail,
                DistrictId = dto.DistrictId,
                IsDefault = dto.IsDefault,
                CreatedAt = DateTime.UtcNow
            };

            // Nếu người dùng đặt làm mặc định, bỏ mặc định các địa chỉ cũ
            if (addressBook.IsDefault)
            {
                var currentDefaults = await _context.AddressBooks
                    .Where(a => a.UserId == userId && a.IsDefault)
                    .ToListAsync();
                foreach (var item in currentDefaults) item.IsDefault = false;
            }

            _context.AddressBooks.Add(addressBook);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Thêm địa chỉ thành công", id = addressBook.Id });
        }

        // 4. PUT: api/AddressBooks/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAddressBook(int id, CreateAddressBookDto dto)
        {
            int userId = GetCurrentUserId();
            var addressBook = await _context.AddressBooks.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (addressBook == null) return NotFound();

            // Cập nhật thông tin từ DTO
            addressBook.ContactName = dto.ContactName;
            addressBook.PhoneNumber = dto.PhoneNumber;
            addressBook.AddressDetail = dto.AddressDetail;
            addressBook.DistrictId = dto.DistrictId;

            // Xử lý logic IsDefault nếu có thay đổi
            if (dto.IsDefault && !addressBook.IsDefault)
            {
                var currentDefaults = await _context.AddressBooks
                    .Where(a => a.UserId == userId && a.Id != id && a.IsDefault)
                    .ToListAsync();
                foreach (var item in currentDefaults) item.IsDefault = false;
            }
            addressBook.IsDefault = dto.IsDefault;

            _context.Entry(addressBook).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật thành công!" });
        }

        // 5. DELETE: api/AddressBooks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddressBook(int id)
        {
            int userId = GetCurrentUserId();
            var addressBook = await _context.AddressBooks.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (addressBook == null) return NotFound();

            _context.AddressBooks.Remove(addressBook);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}