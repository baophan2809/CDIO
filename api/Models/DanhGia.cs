using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace api.Models
{
    public class DanhGia
    {
        [Key]
        public int Id { get; set; }
        [Range(1, 5, ErrorMessage = "Số sao phải từ 1 đến 5")]
        public int SoSao { get; set; }
        public string NoiDung { get; set; } = string.Empty; 
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime ThoiGianTao { get; set; } = DateTime.Now;
        public string HinhAnh { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int? ThucDonId { get; set; }

        [ForeignKey("ThucDonId")]
        public ThucDon? ThucDon { get; set; }
    }
}