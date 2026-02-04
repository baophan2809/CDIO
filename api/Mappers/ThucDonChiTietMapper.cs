using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.MonAn;
using api.Dtos.ThucDon;
using api.Dtos.ThucDonChiTiet;
using api.Models;

namespace api.Mappers
{
    public static class ThucDonChiTietMapper
    {
        public static ThucDonDto ToThucDonSDto(this ThucDon ThucDon) {
            return new ThucDonDto
            {
                IdThucDon = ThucDon.IdThucDon,
                BuaAn = ThucDon.BuaAn.Select(BuaAn => new BuaAnDto
                {
                    BuaAnId = BuaAn.BuaAnId,
                    LoaiBuaAn = BuaAn.LoaiBuaAn,
                    MonAnChiTiet = BuaAn.MonAnChiTiet.Select(MonAnChiTiet => new MonAnChiTietDto
                    {
                        MonAnChiTietId = MonAnChiTiet.MonAnChiTietId,
                        MonAnId = MonAnChiTiet.MonAnId,
                        MonAn = new MonAnDtos
                        {
                            IdMonAn = MonAnChiTiet.MonAn.IdMonAn,
                            TenMonAn = MonAnChiTiet.MonAn.TenMonAn,
                            CaloMA = MonAnChiTiet.MonAn.CaloMA,
                            MoTaMA = MonAnChiTiet.MonAn.MoTaMA,
                        }
                    }).ToList()
                }).ToList()
            };
        }
    }
}