using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class HinhAnhNguyenLieu
    {
        public int IdNguyenLieu { get; set; }
        public string TenNguyenLieu { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18, 2)")]
        public decimal luongNL { get; set; }
        public string DonViTinhNL { get; set; } = string.Empty;
        public string MoTaNL { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18, 2)")]
        public decimal GiaTienNL { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal CaloNL { get; set; }

        public IFormFile HinhAnh { get; set; }
    }
}