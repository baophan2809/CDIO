using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class MonAnChiTiet
    {
        public int MonAnChiTietId { get; set; }
        public int BuaAnId { get; set; }
        public int MonAnId { get; set; }
        public BuaAn BuaAn { get; set; }
        public MonAn MonAn { get; set; }
    }
}