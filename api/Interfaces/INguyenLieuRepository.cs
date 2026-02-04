using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.NguyenLieu;
using api.Helpers;
using api.Models;
using Microsoft.AspNetCore.Mvc;

namespace api.Interfaces
{
    public interface INguyenLieuRepository
    {
        Task<List<NguyenLieu>> GetAllAsync(NLQueryObjects query);
        Task<NguyenLieu?> GetAsync(string TenNguyenLieu);
        Task<NguyenLieu> GetIdAsync(int IdNguyenLieu);
        Task<NguyenLieu> CreateAsync(NguyenLieu nguyenLieuModel);
        Task<NguyenLieu?> UpdateAsync(string TenNguyenLieu, UpdateNguyenLieuRequestDto updataDto);
        Task<NguyenLieu?> DeleteAsync(string TenNguyenLieu);
    }
}