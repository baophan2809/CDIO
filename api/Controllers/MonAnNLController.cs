using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Dtos.MonAn_NguyenLieu;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Mvc;


namespace api.Controllers
{
    [Route("api/MonAnNL")]
    [ApiController]
    public class MonAnNLController : ControllerBase
    {
        private readonly IMonAnRepository _monanRepo;
        private readonly INguyenLieuRepository _nguyenlieuRepo;
        private readonly IMonAnNLRepository _monanNlRepo;
        public MonAnNLController(IMonAnRepository monanRepo, INguyenLieuRepository nguyenLieuRepo, IMonAnNLRepository monAnNLRepo)
        {
            _monanNlRepo = monAnNLRepo;
            _monanRepo = monanRepo;
            _nguyenlieuRepo = nguyenLieuRepo;
        }
    
        [HttpGet]
        [Route("{TenMonAn}")]
        public async Task<IActionResult> GetNLByTenMonAn([FromRoute] string TenMonAn)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var DanhSachNguyenLieu = await _monanNlRepo.GetNLByTenMonAnAsync(TenMonAn);
            if (DanhSachNguyenLieu == null)
            {
                return NotFound("Không tìm thấy món ăn");
            }
            return Ok(DanhSachNguyenLieu);
        }
        [HttpPost]
        public async Task<IActionResult> AddNguyenLieuMonAn(string TenMonAn, string TenNguyenLieu)
        {
            var monAn = await _monanRepo.FindByNameAsync(TenMonAn);
            if (monAn == null)
            {
                return NotFound("Mon an khong ton tai");
            }
            var NguyenLieu = await _nguyenlieuRepo.GetAsync(TenNguyenLieu);
            if(NguyenLieu==null)
            {
                return NotFound("Nguyen lieu khong ton tai");
            }
            var danhSachNL = new MonAn_NguyenLieu
            {
                IdMonAn = monAn.IdMonAn,
                IdNguyenLieu = NguyenLieu.IdNguyenLieu,
                TongTien = monAn.GiaTienMA,
            };
            var monAn_NguyenLieu=await _monanNlRepo.CreateAsync(danhSachNL);
            if(monAn_NguyenLieu==null)
            {
                return Conflict("Nguyên liệu đã tồn tại trong món ăn");
            }
            return Ok("Đã thêm nguyên liệu vào món ăn thành công");
        }   
        [HttpDelete]
        [Route("{TenMonAn}/XoaNguyenLieu/{TenNguyenLieu}")]
        public async Task<IActionResult> DeleteNLByMonAn([FromRoute] string TenMonAn, [FromRoute] string TenNguyenLieu)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var nguyenLieuMonAn = await _monanNlRepo.DeleteNLAsync(TenMonAn, TenNguyenLieu);
            if (nguyenLieuMonAn == null)
            {
                return NotFound("Không tìm thấy món ăn hoặc nguyên liệu");
            }
            return Ok("Xóa thành công");
        }

        [HttpGet]
        [Route("{TenMonAn}/TongTien")]
        public async Task<IActionResult> SumPrice([FromRoute] string TenMonAn)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            var monAn = await _monanRepo.GetAsync(TenMonAn);
            if (monAn == null)
            {
                return NotFound();
            }
            decimal TongTien = await _monanNlRepo.SumPriceAsync(TenMonAn);
            return Ok(TongTien);

        }

        [HttpPut]
        [Route("{TenMonAn}/SuaNguyenLieu")]
        public async Task<IActionResult> UpdataNLByTenMonAn([FromRoute] string TenMonAn, [FromBody] UpdateNlRequestDto updateNlRequest)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            var monAn = await _monanRepo.FindByNameAsync(TenMonAn);
            if (monAn == null)
            {
                return NotFound("Không tìm thấy món ăn");
            }
            var nguyenlieuModel = await _monanNlRepo.UpdateNlByTenMonAn(TenMonAn, updateNlRequest);
            if (nguyenlieuModel == null)
            {
                return NotFound("Không tìm thấy nguyên liệu");
            }
            return Ok(nguyenlieuModel.toNguyenLieuDto());
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var monAn_NguyenLieu=await _monanNlRepo.GetAllAsync();
            return Ok(monAn_NguyenLieu);
        }    
    }
}