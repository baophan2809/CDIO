using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    [Table("MonAn_NguyenLieu")]
    public class MonAn_NguyenLieu
    {
          [Key]
          public int IdMonAn { get; set; }
          [Key]
          public int IdNguyenLieu { get; set; }
          public MonAn MonAn{get;set;}
          public NguyenLieu NguyenLieu { get; set; }
          [Column(TypeName = "decimal(18, 2)")]
          public decimal TongTien { get; set; }
    }
}