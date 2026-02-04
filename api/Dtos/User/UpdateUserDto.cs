using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace api.Dtos.User
{
    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ngày sinh không được để trống")]
        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }

        [Required(ErrorMessage = "Giới tính không được để trống")]
        [RegularExpression("^(Nam|Nữ)$", ErrorMessage = "Giới tính phải là Nam hoặc Nữ")]
        public string GioiTinh { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chiều cao không được để trống")]
        [Range(50, 250, ErrorMessage = "Chiều cao phải từ 50cm đến 250cm")]
        public decimal ChieuCao { get; set; }

        [Required(ErrorMessage = "Cân nặng không được để trống")]
        [Range(20, 200, ErrorMessage = "Cân nặng phải từ 20kg đến 200kg")]
        public decimal CanNang { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Số điện thoại phải đúng 10 số")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Số điện thoại phải chứa đúng 10 chữ số")]
        public string SDT { get; set; } = string.Empty;
    }
}