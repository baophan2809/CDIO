using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    [Table("NguyenLieu")]
    public class NguyenLieu
    {
        [Key]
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
        public string hinhAnh { get; set; } = string.Empty;
        public List<MonAn_NguyenLieu> monAn_NguyenLieu = new List<MonAn_NguyenLieu>();
    }
}