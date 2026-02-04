using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.MonAn;
using api.Dtos.ThucDonChiTiet;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [ApiController]
    [Route("ThucDonChiTiet")]
    [Authorize]
    public class ThucDonChiTietController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IThucDonChiTietRepository _thucDonChiTietRepo;
        private readonly IThucDonRepository _thucDonRepo;
        public ThucDonChiTietController (ApplicationDBContext context, IThucDonChiTietRepository thucDonChiTietRepo
        , IThucDonRepository thucDonRepo)
        {
            _context = context;
            _thucDonChiTietRepo = thucDonChiTietRepo;
            _thucDonRepo = thucDonRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetThucDons()
        {
            var thucDons = await _thucDonChiTietRepo.GetThucDonsAsync();
            var thucDonsDto =  thucDons.Select(td => td.ToThucDonSDto()).ToList();
            return Ok(thucDonsDto);
        }

        [HttpPost]
        public async Task<IActionResult> AddThucDonChiTiet(int BuaAnId, int MonAnId)
        {
            var buaAn = await _context.BuaAn.FindAsync(BuaAnId);
            if (buaAn == null) return NotFound("Không tìm thấy bữa ăn");

            var monAn = await _context.MonAn.FindAsync(MonAnId);
            if (monAn == null) return NotFound("Không tìm thấy món ăn");

            var exists = await _context.MonAnChiTiet
                .AnyAsync(x => x.BuaAnId == BuaAnId && x.MonAnId == MonAnId);
            if (exists) return BadRequest("Món ăn này đã tồn tại trong bữa ăn.");

            var monAnChiTiet = new MonAnChiTietDtoAdd
            {
                BuaAnId = BuaAnId,
                MonAnId = MonAnId
            };

            await _context.MonAnChiTiet.AddAsync(monAnChiTiet.toMonAnChiTietFromDto());
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(AddThucDonChiTiet), new { BuaAnId, MonAnId }, monAnChiTiet);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteMonAnChiTiet(int BuaAnId, int MonAnId)
        {
            var monAnChiTiet = await _thucDonChiTietRepo.DeleteMonAnChiTietAsync(BuaAnId, MonAnId);
            if (monAnChiTiet == null) return NotFound("Không tìm thấy món ăn chi tiết");
            return Ok(monAnChiTiet);
        }
    }
}