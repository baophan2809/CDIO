using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class HinhAnhMonAn
    {
        public int IdMonAn { get; set; }
        public string TenMonAn { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal CaloMA { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaTienMA { get; set; }
        public string MoTaMA { get; set; } = string.Empty;
        public IFormFile HinhAnh { get; set; }
    }
}