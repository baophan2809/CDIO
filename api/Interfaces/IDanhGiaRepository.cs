using api.Helpers;
using api.Models;

namespace api.Interfaces
{
    public interface IDanhGiaRepository
    {
        Task<List<DanhGia>> GetAllAsync(DanhGiaQueryObjects queryObj);
        Task<DanhGia?> GetByIdAsync(int id);
        Task<List<DanhGia>> GetDanhGiaByUserNameAsync(string userName);
        Task<DanhGia> CreateAsync(DanhGia danhGiaModel);
        Task<DanhGia?> UpdateAsync(int id, DanhGia danhGiaModel);
        Task<DanhGia?> DeleteAsync(int id);
    }
}