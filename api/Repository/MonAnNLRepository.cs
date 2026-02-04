using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.MonAn;
using api.Dtos.MonAn_NguyenLieu;
using api.Dtos.NguyenLieu;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace api.Repository
{
    public class MonAnNLRepository : IMonAnNLRepository
    {
        private readonly ApplicationDBContext _context;
        public MonAnNLRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<MonAn_NguyenLieu?> CreateAsync(MonAn_NguyenLieu monAn_NguyenLieu)
        {
            var exist=await _context.MonAn_NguyenLieu.FirstOrDefaultAsync(m=>m.IdMonAn==monAn_NguyenLieu.IdMonAn&&m.IdNguyenLieu==monAn_NguyenLieu.IdNguyenLieu);
            if(exist!=null)
            {
                return null;
            }
            await _context.MonAn_NguyenLieu.AddAsync(monAn_NguyenLieu);
            await _context.SaveChangesAsync();
            return monAn_NguyenLieu;
            
        }

        public async Task<MonAn_NguyenLieu> DeleteNLAsync(string TenMonAn, string TenNguyenLieu)
        {
            var monAn_NguyenLieu = await _context.MonAn_NguyenLieu
                .Include(ma => ma.MonAn)
                .Include(nl => nl.NguyenLieu)
                .Where(x => x.MonAn.TenMonAn.ToLower() == TenMonAn.ToLower()
                       && x.NguyenLieu.TenNguyenLieu.ToLower() == TenNguyenLieu.ToLower())
                .FirstOrDefaultAsync();

            if (monAn_NguyenLieu == null)
            {
                return null;
            }

            _context.MonAn_NguyenLieu.Remove(monAn_NguyenLieu);
            await _context.SaveChangesAsync();

            return monAn_NguyenLieu;
        }
        public async Task<List<MonAnDtos>> GetAllAsync()
        {
            var monanNL=await _context.MonAn
            .Include(c=>c.MonAn_NguyenLieu)
            .ThenInclude(d=>d.NguyenLieu)
            .ToListAsync();
            var monAnDtoList= monanNL.Select(ma=>new MonAnDtos
            {
                IdMonAn=ma.IdMonAn,
                TenMonAn=ma.TenMonAn,
                MoTaMA=ma.MoTaMA,
                NguyenLieu=ma.MonAn_NguyenLieu.Select(nlma=>new NguyenLieuDto
                {
                    IdNguyenLieu=nlma.NguyenLieu.IdNguyenLieu,
                    TenNguyenLieu=nlma.NguyenLieu.TenNguyenLieu,
                    DonViTinhNL=nlma.NguyenLieu.DonViTinhNL,
                    GiaTienNL=nlma.NguyenLieu.GiaTienNL,
                    LuongNL=nlma.NguyenLieu.luongNL,
                    CaloNL=nlma.NguyenLieu.CaloNL,
                    MoTaNL=nlma.NguyenLieu.MoTaNL
                }).ToList()
            }).ToList();
            return monAnDtoList;
        }

        

        public async Task<List<NguyenLieu>> GetNLbyIdMonAnAsync(int IdMonAn)
        {
            var monAn = await _context.MonAn
            .Include(c => c.MonAn_NguyenLieu)
            .ThenInclude(d => d.NguyenLieu)
            .FirstOrDefaultAsync(c => c.IdMonAn == IdMonAn);
            if (monAn == null)
            {
                return null;
            }
            return monAn.MonAn_NguyenLieu.Select(nlma => nlma.NguyenLieu).ToList();
        }

        public async Task<NguyenLieuMADto> GetNLByTenMonAnAsync(string TenMonAn)
        {
            var monAn = await _context.MonAn
            .Include(c => c.MonAn_NguyenLieu)
            .ThenInclude(d => d.NguyenLieu)
            .FirstOrDefaultAsync(c => c.TenMonAn.ToLower() == TenMonAn.ToLower());
            if (monAn == null)
            {
                return null;
            }
            return new NguyenLieuMADto
            {
                TongTienMonAn = monAn.GiaTienMA,
                MonAnNL = monAn.MonAn_NguyenLieu
                .Select(nlma => new NguyenLieuDto
                {
                    IdNguyenLieu = nlma.NguyenLieu.IdNguyenLieu,
                    TenNguyenLieu = nlma.NguyenLieu.TenNguyenLieu,
                    DonViTinhNL = nlma.NguyenLieu.DonViTinhNL,
                    GiaTienNL = nlma.NguyenLieu.GiaTienNL,
                    LuongNL = nlma.NguyenLieu.luongNL,
                    CaloNL = nlma.NguyenLieu.CaloNL,
                    MoTaNL = nlma.NguyenLieu.MoTaNL
                })
                .ToList()
            };
        }

        public async Task<decimal> SumPriceAsync(string TenMonAn)
        {

            var danhSachNguyenLieu = await _context.MonAn_NguyenLieu
            .Include(nl => nl.NguyenLieu)
            .Where(ma => ma.MonAn.TenMonAn.ToLower() == TenMonAn.ToLower())
            .ToListAsync();
            decimal tongTien = 0;
            foreach (var nl in danhSachNguyenLieu)
            {
                decimal giaTienNL = nl.NguyenLieu.GiaTienNL;
                string donViTinh = nl.NguyenLieu.DonViTinhNL;
                if (donViTinh == "kg")
                {
                    giaTienNL /= 1000;

                }
                else if (donViTinh == "lit")
                {
                    giaTienNL /= 1000;
                }
                tongTien += giaTienNL * nl.NguyenLieu.luongNL;
            }
            return tongTien;
        }

        public async Task<NguyenLieu> UpdateNlByTenMonAn(string TenMonAn, UpdateNlRequestDto updateNlRequest)
        {
            var nguyenLieu = await _context.NguyenLieu
            .Include(nl => nl.monAn_NguyenLieu)
            .ThenInclude(ma => ma.MonAn)
            .FirstOrDefaultAsync(nl => nl.TenNguyenLieu.ToLower() == updateNlRequest.TenNguyenLieu.ToLower());
            if (nguyenLieu == null)
            {
                return null;
            }
            nguyenLieu.TenNguyenLieu = updateNlRequest.TenNguyenLieu;
            await _context.SaveChangesAsync();
            return nguyenLieu;
        }
        
    }
}