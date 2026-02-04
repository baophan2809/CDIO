using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace api.Models
{
    public class HinhAnhDanhGia
    {
        [Required(ErrorMessage = "Số sao không được để trống")]
        [Range(1, 5, ErrorMessage = "Số sao phải từ 1 đến 5")]
        public int SoSao { get; set; }
        
        [Required(ErrorMessage = "Nội dung không được để trống")]
        [MinLength(5, ErrorMessage = "Nội dung phải có ít nhất 5 ký tự")]
        [MaxLength(280, ErrorMessage = "Nội dung không được quá 280 ký tự")]
        public string NoiDung { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }
    }
}