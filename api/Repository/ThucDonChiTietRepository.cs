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
    public class ThucDonChiTietRepository : IThucDonChiTietRepository
    {
        private readonly ApplicationDBContext _context;
        public ThucDonChiTietRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<MonAnChiTiet> DeleteMonAnChiTietAsync(int buaAnId, int monAnId)
        {
            var monAnChiTiet = await _context.MonAnChiTiet
                .FirstOrDefaultAsync(x => x.BuaAnId == buaAnId && x.MonAnId == monAnId);
            if (monAnChiTiet == null) 
                return null;

            _context.MonAnChiTiet.Remove(monAnChiTiet);
            await _context.SaveChangesAsync();
            return monAnChiTiet;
        }

        public async Task<List<ThucDon>> GetThucDonsAsync()
        {
            return await _context.ThucDon
                .Include(td => td.BuaAn)
                    .ThenInclude(ba => ba.MonAnChiTiet)
                        .ThenInclude(mct => mct.MonAn)
                .ToListAsync();
        }
    }
}