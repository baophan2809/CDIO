using System;
using System.Collections.Generic;
using System.Linq;
using api.Dtos.MonAn;
using api.Dtos.ThucDon;
using api.Dtos.ThucDonChiTiet;
using api.DTOs;
using api.Models;

namespace api.Mappers
{
    public static class LoTrinhAnMapper
    {
        public static List<LoTrinhAnDTO> ToListLoTrinhAnDTO(this List<LoTrinhAn> LoTrinhAnModel)
        {
            return LoTrinhAnModel
                .Select(x => new LoTrinhAnDTO
                {
                    IdLoTrinh = x.IdLoTrinh,
                    TenLoTrinh = x.TenLoTrinh,
                    ThucDons = x.ThucDon.Select(td => new ThucDonDto
                    {
                        IdThucDon = td.IdThucDon,
                        Ngay = td.Ngay,
                        BuaAn = td.BuaAn.Select(BuaAn => new BuaAnDto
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
                    }).ToList()
                }).ToList();
        }
        public static LoTrinhAnDTO ToLoTrinhAnDTO(this LoTrinhAn loTrinh)
        {
            return new LoTrinhAnDTO
            {
                IdLoTrinh = loTrinh.IdLoTrinh,
                TenLoTrinh = loTrinh.TenLoTrinh,
                ThucDons = loTrinh.ThucDon.Select(td => new ThucDonDto
                {
                    IdThucDon = td.IdThucDon,
                    Ngay = td.Ngay,
                    BuaAn = td.BuaAn.Select(BuaAn => new BuaAnDto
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
                }).ToList()
            };
        }
    }
}