using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.MonAn;
using api.Dtos.NguyenLieu;
using api.Models;
using Microsoft.AspNetCore.Mvc;
using Helpers;

namespace api.Interfaces
{
    public interface IMonAnRepository
    {
        Task<List<MonAn>> GetAllAsync();
        Task<MonAn?> GetAsync(string TenMonAn);
        Task<MonAn?> GetIdAsync(int IdMonAn);
        Task<MonAn> CreateAsync(MonAn monAn);
        Task<MonAn?> UpdateAsync(string TenMonAn, UpdateMonAnRequestDto updateMonAnRequestDto);
        Task<MonAn?> DeleteAsync(string TenMonAn);
        Task<MonAn?> FindByNameAsync(string name);
        Task<List<MonAn>> GetAllQueryAsync(QueryObjects queryObjects);
    }
}