using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Helpers
{
    public class LTAQueryObjects
    {
        public int IdLoTrinh { get; set; } 
        public string TenLoTrinh { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1;
    }
}