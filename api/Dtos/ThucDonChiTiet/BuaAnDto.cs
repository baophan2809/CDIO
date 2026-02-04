using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.ThucDonChiTiet
{
    public class BuaAnDto
    {
        public int BuaAnId { get; set; }
        public string LoaiBuaAn { get; set; }
        public List<MonAnChiTietDto> MonAnChiTiet { get; set; }
    }
}