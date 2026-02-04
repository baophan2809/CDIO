using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.NguyenLieu
{
    public class UpdateNguyenLieuRequestDto
    {
        public int IdNguyenLieu { get; set; }
        public string TenNguyenLieu { get; set; } = string.Empty;
        public string MoTaNL { get; set; } = string.Empty;
        public decimal GiaTienNL { get; set; }
        public decimal LuongNL { get; set; }
        public string DonViTinhNL { get; set; } = string.Empty;
        public decimal CaloNL { get; set; }
        public string hinhAnh { get; set; }
    }
}