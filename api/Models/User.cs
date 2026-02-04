using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;

namespace api.Models
{
    public class User : IdentityUser
    {
        public string HoTen { get; set; } = "Người dùng mới";
        [JsonConverter(typeof(DateOnlyConverter))]
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "Nam";

        [Column(TypeName = "decimal(18,2)")]
        public decimal ChieuCao { get; set; } = 170;

        [Column(TypeName = "decimal(18,2)")]
        public decimal CanNang { get; set; } = 60;
        [Column(TypeName = "datetime2")]
        public DateTime? LanDangNhapCuoi { get; set; } = null;

        [Column(TypeName = "decimal(18,2)")]
        public decimal BMI { get; set; }

        public string SDT { get; set; } = string.Empty;
        public string HinhAnh { get; set; } = string.Empty;
        public int? LoTrinhAnId { get; set; }
        public LoTrinhAn? LoTrinhAn { get; set; }
        public List<ThucDon> ThucDons { get; set; } = new List<ThucDon>();
    }
}