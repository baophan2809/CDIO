using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.MonAn;
using api.Models;

namespace api.Mappers
{
    public static class MonAnMapper
    {
        public static MonAnDtos ToMonAnDto(this MonAn MonAnModel)
        {
            return new MonAnDtos
            {
                IdMonAn=MonAnModel.IdMonAn,
                TenMonAn=MonAnModel.TenMonAn,
                CaloMA=MonAnModel.CaloMA,
                MoTaMA=MonAnModel.MoTaMA,
                GiaTienMA=MonAnModel.GiaTienMA,
                hinhAnh = MonAnModel.hinhAnh
            };
        }
        public static MonAn ToMonAnCreateDto(this CreateMonAnRequestDto monAnRequestDto )
        {
            return new MonAn
            {
                TenMonAn=monAnRequestDto.TenMonAn,
                CaloMA=monAnRequestDto.CaloMA,
                MoTaMA=monAnRequestDto.MoTaMA,
                GiaTienMA=monAnRequestDto.GiaTienMA,
                hinhAnh = monAnRequestDto.hinhAnh
            };
        }
        public static UpdateMonAnRequestDto monAnUpdateDtos(this MonAn MonAnModel)
        {
            return new UpdateMonAnRequestDto
            {
                IdMonAn=MonAnModel.IdMonAn,
                TenMonAn=MonAnModel.TenMonAn,
                CaloMA=MonAnModel.CaloMA,
                MoTaMA=MonAnModel.MoTaMA,
                GiaTienMA=MonAnModel.GiaTienMA,
                hinhAnh = MonAnModel.hinhAnh
            };
        }
        
    }
}