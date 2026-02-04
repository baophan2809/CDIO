using System.Text.Json.Serialization;

namespace api.Dtos.DanhGia
{
    public class DanhGiaDto
    {
        public int Id { get; set; }
        public int SoSao { get; set; }
        public string NoiDung { get; set; } = string.Empty;
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime ThoiGianTao { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int? ThucDonId { get; set; }
    }
}