using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using api.Dtos.DanhGia;
using api.Dtos.ThucDonChiTiet;
using api.Models;

namespace api.Dtos.ThucDon
{
    public class ThucDonDto
    {
        public int IdThucDon { get; set; }
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime Ngay { get; set; } = DateTime.Now;
        [Column(TypeName = "decimal(18,2)")]
        public decimal CaloTD { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaTienTD { get; set; }
        public string UserId { get; set; } = string.Empty;
        public List<BuaAnDto> BuaAn { get; set; } = new List<BuaAnDto>();
        public List<DanhGiaDto> DanhGia { get; set; } = new List<DanhGiaDto>();

    }
}