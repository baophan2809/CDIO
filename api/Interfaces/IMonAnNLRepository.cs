using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.MonAn_NguyenLieu;
using api.Models;
using api.Dtos.MonAn;

namespace api.Interfaces
{
    public interface IMonAnNLRepository
    {
        Task<List<NguyenLieu>> GetNLbyIdMonAnAsync(int IdMonAn);
        Task<NguyenLieuMADto> GetNLByTenMonAnAsync(string TenMonAn);
        Task<MonAn_NguyenLieu?> CreateAsync(MonAn_NguyenLieu monAn_NguyenLieu);
        Task<MonAn_NguyenLieu>? DeleteNLAsync(string TenMonAn, string TenNguyenLieu);
        Task<decimal> SumPriceAsync(string TenMonAn);
        Task<NguyenLieu> UpdateNlByTenMonAn(string TenMonAn,UpdateNlRequestDto updateNlRequest);
        Task<List<MonAnDtos>> GetAllAsync();
    }
}