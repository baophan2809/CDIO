using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.MonAn;
using api.Interfaces;
using api.Models;
using Helpers;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class MonAnRepository : IMonAnRepository
    {
        private readonly ApplicationDBContext _context;
        public MonAnRepository(ApplicationDBContext context)
        {
            _context=context;
        }

        public async Task<MonAn> CreateAsync(MonAn MonAnModel)
        {
            await _context.MonAn.AddAsync(MonAnModel);
            await _context.SaveChangesAsync();
            return MonAnModel;
        }

        public async Task<MonAn?> DeleteAsync(string TenMonAn)
        {
            var MonAnModel=await _context.MonAn.FirstOrDefaultAsync(x=>x.TenMonAn.ToLower()==TenMonAn.ToLower());
            if(MonAnModel==null)
            {
                return null;
            }
            _context.Remove(MonAnModel);
            await _context.SaveChangesAsync();
            return MonAnModel;
        }

        public async Task<MonAn?> FindByNameAsync(string name)
        {
            var monAn = await _context.MonAn.FirstOrDefaultAsync(x=>x.TenMonAn == name);
            if(monAn==null)
            {
                return null;
            }
            return monAn;
        }

        public async Task<List<MonAn>> GetAllAsync()
        {
            return await _context.MonAn.ToListAsync();
        }

        public async Task<List<MonAn>?> GetAllQueryAsync(QueryObjects queryObjects)
        {
            var monAns=_context.MonAn.AsQueryable();
            if(!string.IsNullOrWhiteSpace(queryObjects.TenMonAn))
            {
                monAns=monAns.Where(x=>x.TenMonAn.Contains(queryObjects.TenMonAn));
            }
            if(!string.IsNullOrWhiteSpace(queryObjects.SortBy))
            {
                if(queryObjects.SortBy.Equals("TenMonAn",StringComparison.OrdinalIgnoreCase)){
                    monAns=queryObjects.IsDecsending ? monAns.OrderByDescending(s=>s.TenMonAn):monAns.OrderBy(s=>s.TenMonAn);
                }
            }
            if(!string.IsNullOrWhiteSpace(queryObjects.GiaTienMA.ToString()))
            {
                if(queryObjects.SortBy.Equals("GiaTienMA",StringComparison.OrdinalIgnoreCase)){
                    monAns=queryObjects.IsDecsending ? monAns.OrderByDescending(s=>s.GiaTienMA):monAns.OrderBy(s=>s.GiaTienMA);
                }
            }
            if(!string.IsNullOrWhiteSpace(queryObjects.CaloMA.ToString()))
            {
                if(queryObjects.SortBy.Equals("CaloMA",StringComparison.OrdinalIgnoreCase)){
                    monAns=queryObjects.IsDecsending ? monAns.OrderByDescending(s=>s.CaloMA):monAns.OrderBy(s=>s.CaloMA);
                }
            }
            var skipPage=(queryObjects.PageNumber-1)*queryObjects.PageSize;

            return await monAns.Skip(skipPage).Take(queryObjects.PageSize).ToListAsync();
        }
            

        public async Task<MonAn?> GetAsync(string TenMonAn)
        {
            var monAn= await _context.MonAn.FirstOrDefaultAsync(x=>x.TenMonAn==TenMonAn);
            if(monAn==null)
            {
                return null;
            }
            return monAn;
        }

        public async Task<MonAn?> GetIdAsync(int IdMonAn)
        {
            var monAn= await _context.MonAn.FindAsync(IdMonAn);
            if(monAn==null)
            {
                return null;
            }
            return monAn;
        }

        public async Task<MonAn?> UpdateAsync(string TenMonAn, UpdateMonAnRequestDto updateMonAnRequestDto)
        {
            var existingMonAn=await _context.MonAn.FirstOrDefaultAsync(c=>c.TenMonAn.ToLower()==TenMonAn.ToLower());
            if(existingMonAn==null)
            {
                return null;
            }
            existingMonAn.TenMonAn=updateMonAnRequestDto.TenMonAn;
            existingMonAn.CaloMA=updateMonAnRequestDto.CaloMA;
            existingMonAn.MoTaMA=updateMonAnRequestDto.MoTaMA;
            existingMonAn.GiaTienMA=updateMonAnRequestDto.GiaTienMA;
            
            await _context.SaveChangesAsync();
            return existingMonAn;

            
        }
    }
}