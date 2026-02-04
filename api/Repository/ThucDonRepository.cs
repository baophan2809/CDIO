using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class ThucDonRepository : IThucDonRepository
    {
        private readonly ApplicationDBContext _context;
        public ThucDonRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<ThucDon> AddAsync(ThucDon thucDonModel)
        {
            await _context.ThucDon.AddAsync(thucDonModel);
            await _context.SaveChangesAsync();
            return thucDonModel;
        }

        public async Task<ThucDon?> DeleteAsync(int id)
        {
            var thucDon = await _context.ThucDon.FirstOrDefaultAsync(x => x.IdThucDon == id);
            if(thucDon == null) return null;
            _context.ThucDon.Remove(thucDon);
            await _context.SaveChangesAsync();
            return thucDon;
        }

        public async Task<List<ThucDon>> GetAllAsync()
        {
            return await _context.ThucDon.Include(navigationPropertyPath: x => x.DanhGia).ToListAsync();
        }

        public async Task<ThucDon?> GetByIdAsync(int id)
        {
            return await _context.ThucDon.Include(x => x.DanhGia).FirstOrDefaultAsync(x => x.IdThucDon == id);
        }
        public async Task<ThucDon?> UpdateAsync(int id, ThucDon thucDonModel)
        {
            var thucDonUpdate = await _context.ThucDon.FirstOrDefaultAsync(x => x.IdThucDon == id);
            if(thucDonUpdate == null) return null;
            thucDonUpdate.CaloTD = thucDonModel.CaloTD;
            await _context.SaveChangesAsync();
            return thucDonUpdate;
        }
    }
}