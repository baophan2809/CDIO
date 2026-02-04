using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class BuaAn
    {
        public int BuaAnId { get; set; }
        public int ThucDonId { get; set; }
        public string LoaiBuaAn { get; set; }
        public ThucDon ThucDon { get; set; }
        public List<MonAnChiTiet> MonAnChiTiet { get; set; } = new List<MonAnChiTiet>();
    }
}