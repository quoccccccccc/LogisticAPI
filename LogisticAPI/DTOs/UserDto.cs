using System.ComponentModel.DataAnnotations;

namespace LogisticsAPI.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? AvatarUrl { get; set; } // THÊM DÒNG NÀY
        public string RoleName { get; set; }
    }

    public class RegisterDto
    {
        [Required(ErrorMessage = "Username không được để trống")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "Username phải từ 5-20 ký tự")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại phải bắt đầu bằng 0")]
        public string Phone { get; set; }

        public string? AvatarUrl { get; set; } // THÊM DÒNG NÀY (Có thể để trống khi đăng ký)

        [Range(1, 10, ErrorMessage = "RoleId không hợp lệ")]
        public int RoleId { get; set; }
    }

    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Username không được để trống")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "Username phải từ 5-20 ký tự")]
        public string Username { get; set; }

        [MinLength(6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại phải bắt đầu bằng 0")]
        public string Phone { get; set; }

        public string? AvatarUrl { get; set; } // THÊM DÒNG NÀY

        [Range(1, 10, ErrorMessage = "RoleId không hợp lệ")]
        public int RoleId { get; set; }
    }
}