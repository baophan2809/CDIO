using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.User;
using api.Extensions;
using api.Helpers;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controller
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IUserRepository _userRepository;
        private readonly UserManager<User> _userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<User> _signinManager;
        public UserController(ApplicationDBContext context, IUserRepository userRepository, UserManager<User> userManager, ITokenService tokenService, SignInManager<User> signinManager)
        {
            _userRepository = userRepository;
            _context = context;
            _userManager = userManager;
            _tokenService = tokenService;
            _signinManager = signinManager;
        }
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll([FromQuery] QueryObjectUser query)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var users = await _userRepository.GetAllUser(query);
            var userDto = users.Select(x => x.ToUserDto()).ToList();
            return Ok(userDto);
        }
        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetUser()
        {
            var getUsername = User.GetUsername();
            var user = await _userRepository.GetByIdAsync(getUsername);
            return Ok(user.ToUserDto());
        }
        [HttpGet("get-user/{userName}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> getUserById([FromRoute] string userName)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await _userRepository.GetByIdAsync(userName);
            if (user == null) return NotFound("Không tìm thấy user có username: " + userName);
            return Ok(user.ToUserDto());
        }
        [HttpPost("login")]
        public async Task<IActionResult> LoginUser(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.Users
                .FirstOrDefaultAsync(x => x.Email == loginDto.Email.ToLower());

            if (user == null)
                return Unauthorized("Email hoặc mật khẩu không chính xác");

            var result = await _signinManager.CheckPasswordSignInAsync(user, loginDto.PassWord, false);

            if (!result.Succeeded)
                return Unauthorized("Email hoặc mật khẩu không chính xác");

            user.LanDangNhapCuoi = DateTime.Now;
            await _userManager.UpdateAsync(user);

            return Ok(new NewUserDto
            {
                UserName = user.Email,
                Token = await _tokenService.CreateToken(user)
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] CreateUserDto register)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = new User
                {
                    UserName = register.Email.ToLower(),
                    Email = register.Email.ToLower(),
                    LanDangNhapCuoi = DateTime.Now
                };

                var createUser = await _userManager.CreateAsync(user, register.PassWord);

                if (createUser.Succeeded)
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, "User");
                    if (roleResult.Succeeded)
                    {
                        return Ok(new NewUserDto
                        {
                            UserName = user.Email,
                            Token = await _tokenService.CreateToken(user)
                        });
                    }
                    return StatusCode(500, roleResult.Errors);
                }
                return StatusCode(500, createUser.Errors);
            }
            catch (Exception e)
            {
                return StatusCode(500, e);
            }
        }

        [HttpPost("register-admin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] CreateUserDto register)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = new User
                {
                    UserName = register.Email.ToLower(),
                    Email = register.Email.ToLower(),
                    LanDangNhapCuoi = DateTime.Now
                };

                var createUser = await _userManager.CreateAsync(user, register.PassWord);

                if (createUser.Succeeded)
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, "Admin");
                    if (roleResult.Succeeded)
                    {
                        return Ok(new NewUserDto
                        {
                            UserName = user.Email,
                            Token = await _tokenService.CreateToken(user)
                        });
                    }
                    return StatusCode(500, roleResult.Errors);
                }
                return StatusCode(500, createUser.Errors);
            }
            catch (Exception e)
            {
                return StatusCode(500, e);
            }
        }
        [HttpPut("update-profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserDto userDto)
        {
            var currentUserName = User.GetUsername();
            var user = await _userRepository.UpdateAsync(currentUserName, userDto.ToUserFromUpdate());
            if (user == null) return NotFound("Không tìm thấy thông tin người dùng");
            return Ok(user.ToUserDto());
        }

        [HttpPut("admin/update/{userName}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateByAdmin([FromRoute] string userName, [FromBody] UpdateUserDto userDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await _userRepository.UpdateAsync(userName, userDto.ToUserFromUpdate());
            if (user == null) return NotFound("Không tìm thấy user có username: " + userName);
            return Ok(user.ToUserDto());
        }

        [HttpDelete("delete-profile")]
        [Authorize]
        public async Task<IActionResult> DeleteProfile()
        {
            var currentUserName = User.GetUsername();
            var user = await _userRepository.DeleteAsync(currentUserName);
            if (user == null) return NotFound("Không tìm thấy thông tin người dùng");
            return NoContent();
        }

        [HttpDelete("admin/delete/{userName}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteByAdmin([FromRoute] string userName)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await _userRepository.DeleteAsync(userName);
            if (user == null) return NotFound("Không tìm thấy user có username: " + userName);
            return NoContent();
        }


        [HttpPut("ThemHinhAnh")]
        [Authorize]
        public async Task<IActionResult> UpdateProfileWithImage([FromForm] HinhAnhUser hinhAnhUser)
        {
            try
            {
                var userName = User.GetUsername();
                var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName == userName);
                if (user == null) return NotFound("Không tìm thấy thông tin người dùng");

                user.HoTen = hinhAnhUser.HoTen;
                user.NgaySinh = hinhAnhUser.NgaySinh;
                user.GioiTinh = hinhAnhUser.GioiTinh;
                user.ChieuCao = hinhAnhUser.ChieuCao;
                user.CanNang = hinhAnhUser.CanNang;
                user.SDT = hinhAnhUser.SDT;

                decimal heightInMeters = hinhAnhUser.ChieuCao / 100;
                user.BMI = Math.Round(hinhAnhUser.CanNang / (heightInMeters * heightInMeters), 2);

                if (hinhAnhUser.Image != null)
                {
                    if (!string.IsNullOrEmpty(user.HinhAnh))
                    {
                        var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot",
                            user.HinhAnh.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(hinhAnhUser.Image.FileName);
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "user", fileName);
                    using (var stream = System.IO.File.Create(path))
                    {
                        await hinhAnhUser.Image.CopyToAsync(stream);
                    }
                    user.HinhAnh = "/images/user/" + fileName;
                }

                await _context.SaveChangesAsync();

                var newToken = await _tokenService.CreateToken(user);

                return Ok(new
                {
                    User = user.ToUserDto(),
                    Token = newToken
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi cập nhật thông tin", error = ex.Message });
            }
        }
        [HttpPut("lotrinhan/{loTrinhAnId}")]
        [Authorize]
        public async Task<IActionResult> UpdateUserLoTrinhAn(int loTrinhAnId)
        {
            var userName = User.GetUsername();
            var user = await _userRepository.UpdateUserLoTrinhAn(userName, loTrinhAnId);

            if (user == null)
                return NotFound("Không tìm thấy người dùng");

            return Ok(user.ToUserDto());
        }

        [HttpDelete("lotrinhan")]
        [Authorize]
        public async Task<IActionResult> RemoveUserLoTrinhAn()
        {
            var userName = User.GetUsername();
            var user = await _userRepository.RemoveUserLoTrinhAn(userName);

            if (user == null)
                return NotFound("Không tìm thấy người dùng");

            return Ok(user.ToUserDto());
        }
    }
}