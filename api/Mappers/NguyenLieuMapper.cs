using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.NguyenLieu;
using api.Models;


namespace api.Mappers
{
    public static class NguyenLieuMapper
    {
        public static NguyenLieuDto toNguyenLieuDto(this NguyenLieu nguyenLieuModel)
        {
            return new NguyenLieuDto
            {
                IdNguyenLieu = nguyenLieuModel.IdNguyenLieu,
                TenNguyenLieu = nguyenLieuModel.TenNguyenLieu,
                MoTaNL = nguyenLieuModel.MoTaNL,
                GiaTienNL = nguyenLieuModel.GiaTienNL,
                CaloNL = nguyenLieuModel.CaloNL,
                LuongNL = nguyenLieuModel.luongNL,
                DonViTinhNL = nguyenLieuModel.DonViTinhNL,
                hinhAnh = nguyenLieuModel.hinhAnh
            };
        }

        public static NguyenLieu ToNguyenLieuFromCreateDto (this CreateNguyenLieuRequestDto nguyenLieuDto)
        {
            return new NguyenLieu 
            {
            
                TenNguyenLieu = nguyenLieuDto.TenNguyenLieu,
                MoTaNL = nguyenLieuDto.MoTaNL,
                GiaTienNL = nguyenLieuDto.GiaTienNL,
                CaloNL = nguyenLieuDto.CaloNL,
                luongNL = nguyenLieuDto.LuongNL,
                DonViTinhNL = nguyenLieuDto.DonViTinhNL,
                hinhAnh = nguyenLieuDto.hinhAnh    
            };
        }
    }
}