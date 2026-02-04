using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.MonAn;

namespace api.Dtos.ThucDonChiTiet
{
    public class MonAnChiTietDto
    {
        public int MonAnId { get; set; }
        public int MonAnChiTietId { get; set;}
        public MonAnDtos MonAn { get; set; }
    }
}