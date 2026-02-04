using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.NguyenLieu;
using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class NguyenLieuRepository : INguyenLieuRepository
    {

        private readonly ApplicationDBContext _context;
        public NguyenLieuRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<NguyenLieu> CreateAsync(NguyenLieu nguyenLieuModel)
        {
            await _context.NguyenLieu.AddAsync(nguyenLieuModel);
            await _context.SaveChangesAsync();
            return nguyenLieuModel;
        }

        public async Task<NguyenLieu?> DeleteAsync(string TenNguyenLieu)
        {
            var nguyenLieuModel = await _context.NguyenLieu.FirstOrDefaultAsync(x => x.TenNguyenLieu.ToLower() == TenNguyenLieu.ToLower()); 

            if (nguyenLieuModel == null)
            {
                return null;
            }

            _context.NguyenLieu.Remove(nguyenLieuModel);
            _context.SaveChanges();
            return nguyenLieuModel;
        }

        public async Task<List<NguyenLieu>> GetAllAsync(NLQueryObjects queryObjects)
        {
            var nguyenLieus=_context.NguyenLieu.AsQueryable();
            if(!string.IsNullOrWhiteSpace(queryObjects.TenNguyenLieu)){
                nguyenLieus=nguyenLieus.Where(x=>x.TenNguyenLieu.Contains(queryObjects.TenNguyenLieu));
            }
            if(!string.IsNullOrWhiteSpace(queryObjects.SortBy))
            {
                if(queryObjects.SortBy.Equals("TenNguyeLieu",StringComparison.OrdinalIgnoreCase)){
                    nguyenLieus=queryObjects.IsDecsending?nguyenLieus.OrderByDescending(x=>x.TenNguyenLieu):nguyenLieus.OrderBy(x=>x.TenNguyenLieu);
                }
            }
            if(!string.IsNullOrWhiteSpace(queryObjects.SortBy)){
                if(queryObjects.SortBy.Equals("GiaTienNL",StringComparison.OrdinalIgnoreCase)){
                    nguyenLieus=queryObjects.IsDecsending?nguyenLieus.OrderByDescending(x=>x.GiaTienNL):nguyenLieus.OrderBy(x=>x.GiaTienNL);
                }
            }
            var skipPage=(queryObjects.PageNumber-1)*queryObjects.PageSize;
            return await nguyenLieus.Skip(skipPage).Take(queryObjects.PageSize).ToListAsync();
        }

        public async Task<NguyenLieu?> GetAsync(string TenNguyenLieu)
        {
            var nguyenLieu = await _context.NguyenLieu.FirstOrDefaultAsync(x => x.TenNguyenLieu == TenNguyenLieu);
            if(nguyenLieu == null)
            {
                return null;
            }
            return nguyenLieu;
        }

        public async Task<NguyenLieu> GetIdAsync(int IdNguyenLieu)
        {
            var nguyenLieu = await _context.NguyenLieu.FindAsync(IdNguyenLieu);
            if(nguyenLieu == null)
            {
                return null;
            }
            return nguyenLieu;
        }

        public async Task<NguyenLieu?> UpdateAsync(string TenNguyenLieu, UpdateNguyenLieuRequestDto updateDto)
        {
            var existingNguyenLieu = await _context.NguyenLieu.FirstOrDefaultAsync(x => x.TenNguyenLieu.ToLower() == TenNguyenLieu.ToLower());
            if (existingNguyenLieu == null)
            {
                return null;
            }
            existingNguyenLieu.TenNguyenLieu = updateDto.TenNguyenLieu;
            existingNguyenLieu.MoTaNL = updateDto.MoTaNL;
            existingNguyenLieu.GiaTienNL = updateDto.GiaTienNL;
            existingNguyenLieu.CaloNL = updateDto.CaloNL;
            existingNguyenLieu.luongNL = updateDto.LuongNL;
            existingNguyenLieu.DonViTinhNL = updateDto.DonViTinhNL;
            _context.SaveChanges();
            return existingNguyenLieu;
        }
    }
}