using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class LoTrinhAnRepository : ILoTrinhAnRepository
    {
        private readonly ApplicationDBContext _context;
        public LoTrinhAnRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<LoTrinhAn> CreateAsync(LoTrinhAn loTrinhAn)
        {
            await _context.LoTrinhAn.AddAsync(loTrinhAn);
            await _context.SaveChangesAsync();
            return loTrinhAn;
        }

        public async Task<List<LoTrinhAn>> GetAllAsync(LTAQueryObjects query)
        {
            var ListLTA = _context.LoTrinhAn
                .Include(x => x.ThucDon)
                    .ThenInclude(td => td.BuaAn)
                        .ThenInclude(ba => ba.MonAnChiTiet)
                            .ThenInclude(mact => mact.MonAn);
                
            
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            return await ListLTA.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        public Task<LoTrinhAn?> GetByIdAsync(int id)
        {
            return _context.LoTrinhAn
                .Include(x => x.ThucDon)
                    .ThenInclude(td => td.BuaAn)
                        .ThenInclude(ba => ba.MonAnChiTiet)
                            .ThenInclude(mact => mact.MonAn)
                                .FirstOrDefaultAsync(x => x.IdLoTrinh == id);
        }
    }
}