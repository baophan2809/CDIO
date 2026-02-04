using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.User;
using api.Models;

namespace api.Mappers
{
    public static class UserMapper
    {
        public static UserDto ToUserDto(this User userModel)
        {
            return new UserDto
            {
                Id = userModel.Id,
                HoTen = userModel.HoTen,
                NgaySinh = userModel.NgaySinh,
                GioiTinh = userModel.GioiTinh,
                ChieuCao = userModel.ChieuCao,
                CanNang = userModel.CanNang,
                BMI = userModel.BMI,
                SDT = userModel.SDT,
                Email = userModel.Email,
                LanDangNhapCuoi = userModel.LanDangNhapCuoi,
                HinhAnh = userModel.HinhAnh,
                LoTrinhAn = userModel.LoTrinhAn?.ToLoTrinhAnDTO(),
                ThucDonDtos = userModel.ThucDons.Select(x => x.ToThucDonDto()).ToList()
            };
        }
        public static User ToUserFromUpdate(this UpdateUserDto userModel)
        {
            return new User
            {
                HoTen = userModel.HoTen,
                NgaySinh = userModel.NgaySinh,
                GioiTinh = userModel.GioiTinh,
                ChieuCao = userModel.ChieuCao,
                CanNang = userModel.CanNang,
                Email = userModel.Email,
                SDT = userModel.SDT,
            };
        }
    }
}