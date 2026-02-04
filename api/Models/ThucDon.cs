using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace api.Models
{
    public class ThucDon
    {
        [Key]
        public int IdThucDon { get; set; }
        public string TenThucDon { get; set; } = string.Empty;
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime Ngay { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal CaloTD { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaTienTD { get; set; }

        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public List<DanhGia> DanhGia { get; set; } = new List<DanhGia>();
        public List<BuaAn> BuaAn { get; set; } = new List<BuaAn>();
    }
}