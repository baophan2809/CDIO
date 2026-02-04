using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Helpers
{
    public class NLQueryObjects
    {
        public string? TenNguyenLieu { get; set; }=string.Empty;

        public decimal GiaTienNL { get; set; }
        
        public string? SortBy{get;set;}=null;
        public bool IsDecsending{get;set;}=false;
        public int PageNumber { get; set; }=1;
        public int PageSize { get; set; }=20;
    }
}