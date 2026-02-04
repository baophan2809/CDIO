using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.ThucDon;
using api.Models;

namespace api.Mappers
{
    public static class ThucDonMapper
    {
        public static ThucDonDto ToThucDonDto(this ThucDon thucDonModel)
        {
            return new ThucDonDto
            {
                IdThucDon = thucDonModel.IdThucDon,
                CaloTD = thucDonModel.CaloTD,
                UserId = thucDonModel.UserId,
                DanhGia = thucDonModel.DanhGia.Select(x => x.ToDanhGiaDto()).ToList()
            };
        }
        public static ThucDon ToThucDonFromCreate(this CreateThucDonDto thucDonDto, string UserId)
        {
            return new ThucDon
            {
                CaloTD = thucDonDto.Calo,
                UserId = UserId
            };
        }
        public static ThucDon ToThucDonFromUpdate(this UpdateThucDonDto thucDonDto)
        {
            return new ThucDon
            {
                CaloTD = thucDonDto.Calo
            };
        }

    }
}