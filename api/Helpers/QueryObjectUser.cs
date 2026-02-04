using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Helpers
{
    public class QueryObjectUser
    {
        public string? HoTen { get; set; }
        public string? Email { get; set; }
        public string? SDT { get; set; }
        public bool IsDescending { get; set; } = true;
    }
}