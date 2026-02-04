using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.ThucDonChiTiet
{
    public class ThucDonChiTietDto
    {
        public int ThucDonId { get; set; }
        public List<BuaAnDto> BuaAn { get; set; }
    }
}