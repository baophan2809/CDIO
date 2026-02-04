using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using api.Dtos.ThucDon;
using api.DTOs;

namespace api.Dtos.User
{
    public class UserDto
    {
        public string? Id { get; set; }
        public string HoTen { get; set; } = string.Empty;
        [JsonConverter(typeof(DateOnlyConverter))]
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = string.Empty;
        public decimal ChieuCao { get; set; }
        public decimal CanNang { get; set; }
        public decimal BMI { get; set; }
        public string SDT { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime? LanDangNhapCuoi { get; set; }
        public string HinhAnh { get; set; } = string.Empty;
        public LoTrinhAnDTO? LoTrinhAn { get; set; }
        public List<ThucDonDto> ThucDonDtos { get; set; } = new List<ThucDonDto>();
    }
}