using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    [Table("MonAn")]
    public class MonAn
    {
        [Key]
        public int IdMonAn { get; set; }
        public string TenMonAn { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal CaloMA { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaTienMA { get; set; }
        public string MoTaMA { get; set; } = string.Empty;
        public string hinhAnh { get; set; } = string.Empty;
        public List<MonAn_NguyenLieu> MonAn_NguyenLieu = new List<MonAn_NguyenLieu>();
        public List<MonAnChiTiet> MonAnChiTiet { get; set; } = new List<MonAnChiTiet>();

    }
}