using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.NguyenLieu;
using api.Models;

namespace api.Dtos.MonAn_NguyenLieu
{
    public class NguyenLieuMADto
    {
        public decimal TongTienMonAn { get; set; }
        public List<NguyenLieuDto> MonAnNL { get; set; } = new List<NguyenLieuDto>();
    }
}