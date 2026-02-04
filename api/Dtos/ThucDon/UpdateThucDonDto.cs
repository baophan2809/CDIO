using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.ThucDon
{
    public class UpdateThucDonDto
    {
        [Required(ErrorMessage = "Calories không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Calories không được là số âm")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Calories phải là số và có tối đa 2 chữ số thập phân")]
        public decimal Calo { get; set; }
    }
}