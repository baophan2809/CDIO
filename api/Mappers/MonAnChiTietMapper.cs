using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.ThucDonChiTiet;
using api.Models;

namespace api.Mappers
{
    public static class MonAnChiTietMapper
    {
        public static MonAnChiTiet toMonAnChiTietFromDto(this MonAnChiTietDtoAdd monAnChiTietDtoAdd)
        {
            return new MonAnChiTiet
            {
                MonAnId = monAnChiTietDtoAdd.MonAnId,
                BuaAnId = monAnChiTietDtoAdd.BuaAnId
            };
        }
    }
}