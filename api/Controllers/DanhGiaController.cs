using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.DanhGia;
using api.Extensions;
using api.Helpers;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controller
{
    [Route("api/danhgia")]
    [ApiController]
    public class DanhGiaController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IDanhGiaRepository _danhGiaRepository;

        public DanhGiaController(ApplicationDBContext context, IDanhGiaRepository danhGiaRepository)
        {
            _context = context;
            _danhGiaRepository = danhGiaRepository;
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll([FromQuery] DanhGiaQueryObjects query)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var danhGia = await _danhGiaRepository.GetAllAsync(query);
            var danhGiaDto = danhGia.Select(x => x.ToDanhGiaDto());
            return Ok(danhGiaDto);
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetDanhGias()
        {
            var userName = User.GetUsername();
            return await GetDanhGiaByUserName(userName);
        }

        [HttpGet("get/{userName}")]
        public async Task<IActionResult> GetDanhGiaByUserName([FromRoute] string userName)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var danhGia = await _danhGiaRepository.GetDanhGiaByUserNameAsync(userName);
            if (!danhGia.Any())
                return NotFound($"Không tìm thấy đánh giá của user: {userName}");
            return Ok(danhGia.Select(x => x.ToDanhGiaDto()));
        }

        [HttpPost("create/{thucDonId:int}")]
        [Authorize]
        public async Task<IActionResult> Create([FromRoute] int thucDonId, [FromBody] CreateDanhGiaDto danhGiaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var thucDon = await _context.ThucDon.AnyAsync(t => t.IdThucDon == thucDonId);
            if (!thucDon) return BadRequest("ThucDonId không hợp lệ hoặc không tồn tại");

            var userName = User.GetUsername();
            var danhGiaModel = danhGiaDto.ToDanhGiaFromCreate(thucDonId, userName);

            await _danhGiaRepository.CreateAsync(danhGiaModel);
            return CreatedAtAction(nameof(GetDanhGiaByUserName), new { userName = userName }, danhGiaModel.ToDanhGiaDto());
        }

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateDanhGiaDto danhGiaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var danhGia = await _danhGiaRepository.UpdateAsync(id, danhGiaDto.ToDanhGiaFromUpdate());
            if (danhGia == null) return NotFound("Không tìm thấy đánh giá có id: " + id);
            return Ok(danhGia.ToDanhGiaDto());
        }

        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var danhGia = await _danhGiaRepository.DeleteAsync(id);
            if (danhGia == null) return NotFound("Không tìm thấy đánh giá có id: " + id);
            return NoContent();
        }
        [HttpPost("them-hinh-anh/{thucDonId:int}")]
        [Authorize]
        public async Task<IActionResult> CreateDanhGiaWithImage([FromRoute] int thucDonId, [FromForm] HinhAnhDanhGia hinhAnhDanhGia)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var thucDon = await _context.ThucDon.AnyAsync(t => t.IdThucDon == thucDonId);
                if (!thucDon) return BadRequest("ThucDonId không hợp lệ hoặc không tồn tại");

                string? imagePath = null;
                if (hinhAnhDanhGia.Image != null)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(hinhAnhDanhGia.Image.FileName);
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "danhgia", fileName);

                    Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "danhgia"));

                    using (var stream = System.IO.File.Create(path))
                    {
                        await hinhAnhDanhGia.Image.CopyToAsync(stream);
                    }
                    imagePath = "/images/danhgia/" + fileName;
                }

                var userName = User.GetUsername();
                var danhGiaModel = hinhAnhDanhGia.ToDanhGiaFromHinhAnh(thucDonId, userName, imagePath);

                var createdDanhGia = await _danhGiaRepository.CreateAsync(danhGiaModel);
                return CreatedAtAction(
                    nameof(GetDanhGiaByUserName),
                    new { userName = userName },
                    createdDanhGia.ToDanhGiaDto()
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi tạo đánh giá", error = ex.Message });
            }
        }

        [HttpPut("cap-nhat-hinh-anh/{id:int}")]
        [Authorize]
        public async Task<IActionResult> UpdateDanhGiaWithImage([FromRoute] int id, [FromForm] HinhAnhDanhGia hinhAnhDanhGia)
        {
            try
            {
                var existingDanhGia = await _context.DanhGia.FindAsync(id);
                if (existingDanhGia == null)
                    return NotFound($"Không tìm thấy đánh giá có id: {id}");

                if (hinhAnhDanhGia.Image != null)
                {
                    if (!string.IsNullOrEmpty(existingDanhGia.HinhAnh))
                    {
                        var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot",
                            existingDanhGia.HinhAnh.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(hinhAnhDanhGia.Image.FileName);
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "danhgia", fileName);
                    using (var stream = System.IO.File.Create(path))
                    {
                        await hinhAnhDanhGia.Image.CopyToAsync(stream);
                    }
                    existingDanhGia.HinhAnh = "/images/danhgia/" + fileName;
                }

                existingDanhGia.SoSao = hinhAnhDanhGia.SoSao;
                existingDanhGia.NoiDung = hinhAnhDanhGia.NoiDung;

                await _context.SaveChangesAsync();
                return Ok(existingDanhGia.ToDanhGiaDto());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi cập nhật đánh giá", error = ex.Message });
            }
        }
    }
}