using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.MonAn_NguyenLieu;
using api.Dtos.NguyenLieu;

namespace api.Dtos.MonAn
{
    public class MonAnDtos
    {
        public int IdMonAn { get; set; }
        public string TenMonAn { get; set; }
        public decimal CaloMA { get; set; }   
        public decimal GiaTienMA { get; set; }
        public string MoTaMA { get; set; }=string.Empty;
        public string hinhAnh { get; set; }
        public List<NguyenLieuDto> NguyenLieu { get; set; } = new List<NguyenLieuDto>();

    }
}