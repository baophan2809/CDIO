using api.Dtos.DanhGia;
using api.Models;

namespace api.Mappers
{
    public static class DanhGiaMapper
    {
        public static DanhGiaDto ToDanhGiaDto(this DanhGia danhGiaModel)
        {
            return new DanhGiaDto
            {
                Id = danhGiaModel.Id,
                SoSao = danhGiaModel.SoSao,
                NoiDung = danhGiaModel.NoiDung,
                ThoiGianTao = danhGiaModel.ThoiGianTao,
                UserName = danhGiaModel.UserName,
                ThucDonId = danhGiaModel.ThucDonId
            };
        }

        public static DanhGia ToDanhGiaFromCreate(this CreateDanhGiaDto danhGiaDto, int thucDonId, string userName)
        {
            return new DanhGia
            {
                SoSao = danhGiaDto.SoSao,
                NoiDung = danhGiaDto.NoiDung,
                ThucDonId = thucDonId,
                UserName = userName,
                ThoiGianTao = DateTime.Now
            };
        }

        public static DanhGia ToDanhGiaFromUpdate(this UpdateDanhGiaDto danhGiaDto)
        {
            return new DanhGia
            {
                SoSao = danhGiaDto.SoSao,
                NoiDung = danhGiaDto.NoiDung
            };
        }
        public static DanhGia ToDanhGiaFromHinhAnh(this HinhAnhDanhGia hinhAnhDanhGia, int thucDonId, string userName, string? imagePath = null)
        {
            return new DanhGia
            {
                SoSao = hinhAnhDanhGia.SoSao,
                NoiDung = hinhAnhDanhGia.NoiDung,
                ThucDonId = thucDonId,
                UserName = userName,
                ThoiGianTao = DateTime.Now,
                HinhAnh = imagePath ?? string.Empty
            };
        }
    }
}