using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.MonAn
{
    public class UpdateMonAnRequestDto
    {
        public int IdMonAn { get; set; }
        public string TenMonAn { get; set; }
        public string MoTaMA { get; set; }=string.Empty;
        public decimal CaloMA { get; set; }    
        public decimal GiaTienMA { get; set; }
        public string hinhAnh { get; set; }
    }
}