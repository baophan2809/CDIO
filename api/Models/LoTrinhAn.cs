using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models 
{
    [Table("LoTrinhAn")]
    public class LoTrinhAn
    {
        [Key]
        public int IdLoTrinh { get; set; }
        public string TenLoTrinh { get; set; } = string.Empty;
        public List<ThucDon> ThucDon { get; set; } = new List<ThucDon>();
    }
}