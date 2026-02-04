using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Helpers
{
    public class QueryObjects
    {
        public string? TenMonAn { get; set; }=string.Empty;
        public decimal GiaTienMA { get; set; }
        public decimal CaloMA { get; set; }
        public string? SortBy{get;set;}=null;
        public bool IsDecsending{get;set;}=false;
        public int PageNumber { get; set; }=1;
        public int PageSize { get; set; }=20;

    }
}