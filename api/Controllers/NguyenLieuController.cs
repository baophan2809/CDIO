using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.NguyenLieu;
using api.Helpers;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/NguyenLieu")]
    [ApiController]
    public class NguyenLieuController : ControllerBase
    {
        private readonly INguyenLieuRepository _nguyenLieuRepo;
        private readonly ApplicationDBContext _context;
        public NguyenLieuController(ApplicationDBContext context, INguyenLieuRepository nguyenLieuRepo)
        {
            _context = context;
            _nguyenLieuRepo = nguyenLieuRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] NLQueryObjects query)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var nguyenLieu = await _nguyenLieuRepo.GetAllAsync(query);
            var nguyenLieuDto = nguyenLieu.Select(n => n.toNguyenLieuDto());
            return Ok(nguyenLieuDto);
        }

        [HttpGet("{TenNguyenLieu}")]
        public async Task<IActionResult> GetByName([FromRoute] string TenNguyenLieu)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var nguyenLieu = await _nguyenLieuRepo.GetAsync(TenNguyenLieu);
            if (nguyenLieu == null)
                return NotFound();
            else
                return Ok(nguyenLieu.toNguyenLieuDto());
        }
        [HttpGet("{IdNguyenLieu:int}")]
        public async Task<IActionResult> GetById([FromRoute] int IdNguyenLieu)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var nguyenLieu = await _nguyenLieuRepo.GetIdAsync(IdNguyenLieu);
            if (nguyenLieu == null)
                return NotFound();
            else
                return Ok(nguyenLieu.toNguyenLieuDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateNguyenLieuRequestDto nguyenLieuDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var existingNguyenLieu=await _nguyenLieuRepo.GetAsync(nguyenLieuDto.TenNguyenLieu);
            if(existingNguyenLieu!=null)
            {
                return BadRequest("Món ăn đã tồn tại");
            }
            var nguyenLieuModel = nguyenLieuDto.ToNguyenLieuFromCreateDto();

            await _nguyenLieuRepo.CreateAsync(nguyenLieuModel);
            return CreatedAtAction(nameof(GetById), new {IdNguyenLieu = nguyenLieuModel.IdNguyenLieu}, nguyenLieuModel.toNguyenLieuDto());
        }

        
        [HttpPut]
        [Route("{TenNguyenLieu}")]

        public async Task<IActionResult> Update([FromRoute] string TenNguyenLieu, [FromBody] UpdateNguyenLieuRequestDto updateDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            var nguyenLieuModel = await _nguyenLieuRepo.UpdateAsync(TenNguyenLieu, updateDto);
            if (nguyenLieuModel == null)
            {
                return NotFound();
            }
            return Ok(nguyenLieuModel.toNguyenLieuDto());
        }

        [HttpDelete]
        [Route("{TenMonAn}")]
        public async Task<IActionResult> Delete ([FromRoute] string TenMonAn)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var nguyenLieuModel = await _nguyenLieuRepo.DeleteAsync(TenMonAn);
            if (nguyenLieuModel == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost]
        [Route("ThemHinhAnh")]
        public async Task<IActionResult> PostHinhAnhAsync ([FromForm] HinhAnhNguyenLieu ha)
        {
            var nguyenLieu = _context.NguyenLieu.Find(ha.IdNguyenLieu);
            if (nguyenLieu != null)
            {
                return Ok("Nguyên liệu đã tồn tại");
            } else
            {
                var nguyenLieuHA = new NguyenLieu {
                    IdNguyenLieu = ha.IdNguyenLieu,
                    TenNguyenLieu = ha.TenNguyenLieu,
                    CaloNL = ha.CaloNL,
                    DonViTinhNL = ha.DonViTinhNL,
                    GiaTienNL = ha.GiaTienNL,
                    luongNL = ha.luongNL,
                    MoTaNL = ha.MoTaNL,
                };
                if (ha.HinhAnh.Length > 0)
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images","nguyenlieu", ha.HinhAnh.FileName);
                    using (var stream = System.IO.File.Create(path))
                    {
                        await ha.HinhAnh.CopyToAsync(stream);
                    }
                    nguyenLieuHA.hinhAnh = "/images/nguyenlieu/" + ha.HinhAnh.FileName;
                }
                else {
                    nguyenLieuHA.hinhAnh = "";
                }
                _context.NguyenLieu.Add(nguyenLieuHA);
                await _context.SaveChangesAsync();
                return Ok(nguyenLieuHA);
            }
        }
    }
}