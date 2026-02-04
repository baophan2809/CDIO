using api.Data;
using api.Dtos.LoTrinhAn;
using api.Dtos.MonAn;
using api.Dtos.ThucDon;
using api.Dtos.ThucDonChiTiet;
using api.DTOs;
using api.Extensions;
using api.Helpers;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Route("api/LoTrinhAn")]
    [ApiController]
    public class LoTrinhAnController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly ILoTrinhAnRepository _loTrinhAnRepo;
        private readonly IMonAnRepository _MonAnRepo;

        public LoTrinhAnController(ApplicationDBContext context, ILoTrinhAnRepository loTrinhAnRepo, IMonAnRepository monAnRepo)
        {
            _context = context;
            _loTrinhAnRepo = loTrinhAnRepo;
            _MonAnRepo = monAnRepo;
        }

        [HttpGet("MonAnKhac")]
        public async Task<ActionResult> GetMonAnKhac(string tenMonAn, int Calo)
        {
            List<MonAn> monAnThayThe = await _context.MonAn
                .Where(x => x.TenMonAn.ToLower() != tenMonAn.ToLower()
                       && x.CaloMA > Calo - 10
                       && x.CaloMA < Calo + 10)
                .ToListAsync();

            if (monAnThayThe == null)
            {
                return NotFound("Không tìm thấy món ăn thay thế phù hợp");
            }
            return Ok(monAnThayThe);
        }

        [HttpGet]
        public async Task<ActionResult> GetLoTrinhAns([FromQuery] LTAQueryObjects query)
        {
            var loTrinhs = await _loTrinhAnRepo.GetAllAsync(query);
            var loTrinhDTOs = loTrinhs.ToListLoTrinhAnDTO();
            return Ok(loTrinhDTOs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetLoTrinhAn(int id)
        {
            var loTrinh = await _loTrinhAnRepo.GetByIdAsync(id);
            if (loTrinh == null)
            {
                return NotFound();
            }

            var loTrinhDTO = loTrinh.ToLoTrinhAnDTO();

            return Ok(loTrinhDTO);
        }

        [HttpPost]
        public async Task<ActionResult> CreateLoTrinhAn(CreateLoTrinhAnDTO createDTO)
        {
            var loTrinh = new LoTrinhAn
            {
                TenLoTrinh = createDTO.TenLoTrinh
            };

            await _loTrinhAnRepo.CreateAsync(loTrinh);

            return CreatedAtAction(nameof(GetLoTrinhAn), new { id = loTrinh.IdLoTrinh },
                new LoTrinhAnDTO { IdLoTrinh = loTrinh.IdLoTrinh, TenLoTrinh = loTrinh.TenLoTrinh });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLoTrinhAn(int id, CreateLoTrinhAnDTO updateDTO)
        {
            var loTrinh = await _context.LoTrinhAn.FindAsync(id);
            if (loTrinh == null)
            {
                return NotFound();
            }

            loTrinh.TenLoTrinh = updateDTO.TenLoTrinh;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoTrinhAn(int id)
        {
            var loTrinh = await _context.LoTrinhAn.FindAsync(id);
            if (loTrinh == null)
            {
                return NotFound();
            }

            _context.LoTrinhAn.Remove(loTrinh);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpPost("{loTrinhId}/thucdon")]
        public async Task<IActionResult> AddThucDonToLoTrinh(int loTrinhId, int IdThucDon)
        {
            var loTrinh = await _context.LoTrinhAn
                .Include(x => x.ThucDon)
                .FirstOrDefaultAsync(x => x.IdLoTrinh == loTrinhId);

            if (loTrinh == null)
                return NotFound("Không tìm thấy lộ trình");

            var thucDon = await _context.ThucDon.FindAsync(IdThucDon);
            if (thucDon == null)
                return NotFound("Không tìm thấy thực đơn");

            if (loTrinh.ThucDon.Any(x => x.IdThucDon == IdThucDon))
                return BadRequest("Thực đơn đã tồn tại trong lộ trình");

            loTrinh.ThucDon.Add(thucDon);
            await _context.SaveChangesAsync();

            return Ok("Thêm thực đơn vào lộ trình thành công");
        }
        [Authorize]
        [HttpPut("assign/{loTrinhId}")]
        public async Task<IActionResult> AssignLoTrinhToUser(int loTrinhId)
        {
            var userName = User.GetUsername();
            var user = await _context.Users
                .Include(u => u.LoTrinhAn)
                .FirstOrDefaultAsync(u => u.UserName == userName);

            if (user == null)
                return NotFound("Không tìm thấy người dùng");

            var loTrinh = await _context.LoTrinhAn.FindAsync(loTrinhId);
            if (loTrinh == null)
                return NotFound("Không tìm thấy lộ trình ăn");

            user.LoTrinhAnId = loTrinhId;
            user.LoTrinhAn = loTrinh;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã gán lộ trình ăn thành công" });
        }

        [Authorize]
        [HttpDelete("unassign")]
        public async Task<IActionResult> UnassignLoTrinhFromUser()
        {
            var userName = User.GetUsername();
            var user = await _context.Users
                .Include(u => u.LoTrinhAn)
                .FirstOrDefaultAsync(u => u.UserName == userName);

            if (user == null)
                return NotFound("Không tìm thấy người dùng");

            if (user.LoTrinhAnId == null)
                return BadRequest("Người dùng chưa được gán lộ trình ăn");

            user.LoTrinhAnId = null;
            user.LoTrinhAn = null;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã hủy gán lộ trình ăn thành công" });
        }
        [Authorize]
        [HttpGet("current")]
        public async Task<IActionResult> GetCurrentUserLoTrinh()
        {
            var userName = User.GetUsername();
            var user = await _context.Users
                .Include(u => u.LoTrinhAn)
                    .ThenInclude(lt => lt.ThucDon)
                        .ThenInclude(td => td.BuaAn)
                            .ThenInclude(ba => ba.MonAnChiTiet)
                                .ThenInclude(mac => mac.MonAn)
                .FirstOrDefaultAsync(u => u.UserName == userName);

            if (user == null)
                return NotFound("Không tìm thấy người dùng");

            if (user.LoTrinhAn == null)
                return NotFound("Người dùng chưa được gán lộ trình ăn");

            var loTrinhDTO = user.LoTrinhAn.ToLoTrinhAnDTO();
            return Ok(loTrinhDTO);
        }
    }
}