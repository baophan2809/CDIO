using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.ThucDon;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controller
{
    [Route("api/thucdon")]
    [ApiController]
    [Authorize]
    public class ThucDonController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IThucDonRepository _thucDonRepository;
        private readonly UserManager<User> _userManager;

        public ThucDonController(ApplicationDBContext context, IThucDonRepository thucDonRepository, UserManager<User> userManager)
        {
            _thucDonRepository = thucDonRepository;
            _context = context;
            _userManager = userManager;
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var thucDon = await _thucDonRepository.GetAllAsync();
            var thucDonDto = thucDon.Select(t => t.ToThucDonDto()).ToList();
            return Ok(thucDonDto);
        }
        [HttpGet("get/{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var thucDon = await _thucDonRepository.GetByIdAsync(id);
            if (thucDon == null) return NotFound("Không tìm thấy thực đơn có id: " + id);
            return Ok(thucDon.ToThucDonDto());
        }
        [HttpPost("create/{userName}")]
        public async Task<IActionResult> Create([FromRoute] string userName, [FromBody] CreateThucDonDto thucDonDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userExists = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);

            // Kiểm tra userExists trước
            if (userExists == null)
            {
                return BadRequest("Username [" + userName + "] không tồn tại");
            }

            var userId = userExists.Id;
            var thucDonModel = thucDonDto.ToThucDonFromCreate(userId);
            await _thucDonRepository.AddAsync(thucDonModel);
            BuaAn buaAnSang = new BuaAn { ThucDonId = thucDonModel.IdThucDon, LoaiBuaAn = "Sang" };
            BuaAn buaAnTrua = new BuaAn { ThucDonId = thucDonModel.IdThucDon, LoaiBuaAn = "Trua" };
            BuaAn buaAnToi = new BuaAn { ThucDonId = thucDonModel.IdThucDon, LoaiBuaAn = "Toi" };
            await _context.BuaAn.AddAsync(buaAnSang);
            await _context.BuaAn.AddAsync(buaAnTrua);
            await _context.BuaAn.AddAsync(buaAnToi);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = thucDonModel.IdThucDon }, thucDonModel.ToThucDonDto());
        }
        [HttpGet("calo/{id:int}")]
        public async Task<IActionResult> GetTotalCalo([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var thucDon = await _context.ThucDon
                .Include(td => td.BuaAn)
                    .ThenInclude(ba => ba.MonAnChiTiet)
                        .ThenInclude(mact => mact.MonAn)
                .FirstOrDefaultAsync(td => td.IdThucDon == id);

            if (thucDon == null)
                return NotFound($"Không tìm thấy thực đơn có id: {id}");

            decimal totalCalo = 0;
            foreach (var buaAn in thucDon.BuaAn)
            {
                foreach (var monAnChiTiet in buaAn.MonAnChiTiet)
                {
                    totalCalo += monAnChiTiet.MonAn.CaloMA;
                }
            }

            thucDon.CaloTD = totalCalo;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                IdThucDon = thucDon.IdThucDon,
                TongCalo = totalCalo
            });
        }
        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateThucDonDto thucDonDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var thucDon = await _thucDonRepository.UpdateAsync(id, thucDonDto.ToThucDonFromUpdate());
            if (thucDon == null) return NotFound("Không tìm thấy thực đơn có id: " + id);
            return Ok(thucDon.ToThucDonDto());
        }
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var thucDon = await _thucDonRepository.DeleteAsync(id);
            if (thucDon == null) return NotFound("Không tìm thấy thực đơn có id: " + id);
            return NoContent();
        }
    }
}