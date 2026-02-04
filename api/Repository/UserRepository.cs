using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDBContext _context;
        public UserRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<decimal> CalculateBMI(decimal chieuCao, decimal canNang)
        {
            if (chieuCao <= 0 || canNang <= 0) return await Task.FromResult(0m);
            return await Task.FromResult(canNang / (chieuCao * chieuCao));
        }

        public async Task<User> CreateAsync(User userModel)
        {
            await _context.Users.AddAsync(userModel);
            await _context.SaveChangesAsync();
            return userModel;
        }

        public async Task<User?> DeleteAsync(string userName)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName == userName);
            if (user == null) return null;
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<List<User>> GetAllUser(QueryObjectUser query)
        {
            var user = _context.Users.Include(x => x.ThucDons)
                                    .ThenInclude(fb => fb.DanhGia)
                                    .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.HoTen))
            {
                user = user.Where(x => x.HoTen.Contains(query.HoTen));
            }
            if (!string.IsNullOrWhiteSpace(query.Email))
            {
                user = user.Where(x => x.Email.Contains(query.Email));
            }
            if (!string.IsNullOrWhiteSpace(query.SDT))
            {
                user = user.Where(x => x.SDT.Contains(query.SDT));
            }

            user = query.IsDescending
                ? user.OrderByDescending(x => x.LanDangNhapCuoi)
                : user.OrderBy(x => x.LanDangNhapCuoi);

            return await user.ToListAsync();
        }

        public async Task<User?> GetByIdAsync(string userName)
        {
            return await _context.Users.Include(x => x.ThucDons).ThenInclude(fb => fb.DanhGia).FirstOrDefaultAsync(x => x.UserName == userName);
        }

        public async Task<User?> UpdateAsync(string userName, User userDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName == userName);
            if (user == null) return null;
            user.HoTen = userDto.HoTen;
            user.NgaySinh = userDto.NgaySinh;
            user.GioiTinh = userDto.GioiTinh;
            user.CanNang = userDto.CanNang;
            user.Email = userDto.Email;
            user.SDT = userDto.SDT;
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<User?> UpdateUserLoTrinhAn(string userName, int loTrinhAnId)
        {
            var user = await _context.Users
                .Include(u => u.LoTrinhAn)
                .FirstOrDefaultAsync(x => x.UserName == userName);

            if (user == null) return null;

            user.LoTrinhAnId = loTrinhAnId;
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> RemoveUserLoTrinhAn(string userName)
        {
            var user = await _context.Users
                .Include(u => u.LoTrinhAn)
                .FirstOrDefaultAsync(x => x.UserName == userName);

            if (user == null) return null;

            user.LoTrinhAnId = null;
            user.LoTrinhAn = null;
            await _context.SaveChangesAsync();
            return user;
        }

    }
}