using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using api.Dtos;
using api.Mappers;
using api.Dtos.MonAn;
using Helpers;
using api.Models;

namespace api.Controllers
{
    [Route("api/MonAn")]
    [ApiController]
    public class MonAnController:ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IMonAnRepository _monanRepo;
        public MonAnController(IMonAnRepository monAnRepo, ApplicationDBContext context)
        {
            _monanRepo=monAnRepo;
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var monAn= await _monanRepo.GetAllAsync();
            var MonAnDto=  monAn.Select(s=>s.ToMonAnDto());
            return Ok(MonAnDto);   
        }
        [HttpGet("{TenMonAn}")]
        public async Task<IActionResult> GetByName([FromRoute] string TenMonAn)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var monAnByName= await _monanRepo.GetAsync(TenMonAn);
            if(monAnByName==null)
            {
                return NotFound("Không tìm thấy món ăn");
            }else
            return Ok(monAnByName.ToMonAnDto());
        }
        [HttpGet("{IdMonAn:int}")]
        public async Task<IActionResult> GetById([FromRoute] int IdMonAn)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var monAnByName= await _monanRepo.GetIdAsync(IdMonAn);
            if(monAnByName==null)
            {
                return NotFound("Không tìm thấy món ăn");
            }else
            return Ok(monAnByName.ToMonAnDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMonAnRequestDto monAnRequestDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingMonAn=await _monanRepo.GetAsync(monAnRequestDto.TenMonAn);
            if(existingMonAn!=null)
            {
                return BadRequest("Món ăn đã tồn tại");
            }
            var MonAnModel=monAnRequestDto.ToMonAnCreateDto();
            await _monanRepo.CreateAsync(MonAnModel);
            return CreatedAtAction(nameof(GetById),new {IdMonAn=MonAnModel.IdMonAn},MonAnModel.ToMonAnDto());
        }
        [HttpPut]
        [Route("{TenMonAn}")]
        public async Task<IActionResult> Update([FromRoute] string TenMonAn,[FromBody] UpdateMonAnRequestDto updateMonAnRequestDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var MonAnModel=await _monanRepo.UpdateAsync(TenMonAn,updateMonAnRequestDto);
            if(MonAnModel==null)
            {
                return NotFound("Không tìm thấy món ăn");
            }
            else{
                return Ok(MonAnModel.ToMonAnDto());
            }
        }
        [HttpDelete]
        [Route("{TenMonAn}")]
        public async Task<IActionResult> Delete([FromRoute]string TenMonAn)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var MonAnModel= await _monanRepo.DeleteAsync(TenMonAn);
            if(MonAnModel==null)
            {
                return NotFound("Không tìm thấy món ăn");
            }
            return Ok("Xóa thành công");
        }

        [HttpGet]
        [Route("Query")]
        public async Task<IActionResult> GetAllQuery([FromQuery] QueryObjects queryObjects)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var MonAnModel= await _monanRepo.GetAllQueryAsync(queryObjects);
            if(MonAnModel==null)
            {
                return NotFound("Không tìm thấy món ăn");
            }
            return Ok(MonAnModel.Select(s=>s.ToMonAnDto()));
        }
        [HttpPost]
        [Route("ThemHinhAnh")]
        public async Task<IActionResult> PostHinhAnhAsync ([FromForm] HinhAnhMonAn ha)
        {
            var monAn = _context.MonAn.Find(ha.IdMonAn);
            if (monAn != null)
            {
                return Ok("Nguyên liệu đã tồn tại");
            } else
            {
                var monAnHA = new MonAn {
                    IdMonAn = ha.IdMonAn,
                    TenMonAn = ha.TenMonAn,
                    CaloMA = ha.CaloMA,
                    GiaTienMA = ha.GiaTienMA,
                    MoTaMA = ha.MoTaMA,
                };
                if (ha.HinhAnh.Length > 0)
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "monan", ha.HinhAnh.FileName);
                    using (var stream = System.IO.File.Create(path))
                    {
                        await ha.HinhAnh.CopyToAsync(stream);
                    }
                    monAnHA.hinhAnh = "/images/monan/" + ha.HinhAnh.FileName;
                }
                else {
                    monAnHA.hinhAnh = "";
                }
                _context.MonAn.Add(monAnHA);
                await _context.SaveChangesAsync();
                return Ok(monAnHA);
            }
        }

    }
}