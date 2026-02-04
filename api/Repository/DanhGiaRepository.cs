using api.Data;
using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class DanhGiaRepository : IDanhGiaRepository
    {
        private readonly ApplicationDBContext _context;
        public DanhGiaRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<DanhGia> CreateAsync(DanhGia danhGiaModel)
        {
            await _context.DanhGia.AddAsync(danhGiaModel);
            await _context.SaveChangesAsync();
            return danhGiaModel;
        }

        public async Task<DanhGia?> DeleteAsync(int id)
        {
            var danhGia = await _context.DanhGia.FirstOrDefaultAsync(x => x.Id == id);
            if (danhGia == null) return null;
            _context.Remove(danhGia);
            await _context.SaveChangesAsync();
            return danhGia;
        }

        public async Task<List<DanhGia>> GetAllAsync(DanhGiaQueryObjects queryObj)
        {
            var danhGia = _context.DanhGia.AsQueryable();

            if (!string.IsNullOrWhiteSpace(queryObj.UserName))
            {
                danhGia = danhGia.Where(x => x.UserName.Contains(queryObj.UserName));
            }

            danhGia = queryObj.IsDescending
                ? danhGia.OrderByDescending(x => x.ThoiGianTao)
                : danhGia.OrderBy(x => x.ThoiGianTao);

            return await danhGia.ToListAsync();
        }

        public async Task<DanhGia?> GetByIdAsync(int id)
        {
            return await _context.DanhGia.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<DanhGia>> GetDanhGiaByUserNameAsync(string userName)
        {
            return await _context.DanhGia
                .Where(f => f.UserName == userName)
                .ToListAsync();
        }

        public async Task<DanhGia?> UpdateAsync(int id, DanhGia danhGiaModel)
        {
            var danhGia = await _context.DanhGia.FirstOrDefaultAsync(x => x.Id == id);
            if (danhGia == null) return null;
            danhGia.SoSao = danhGiaModel.SoSao;
            danhGia.NoiDung = danhGiaModel.NoiDung;
            await _context.SaveChangesAsync();
            return danhGia;
        }
    }
}