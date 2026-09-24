using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Thuongmaidientu.Repositories;

namespace Thuongmaidientu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NguoiDungController : ControllerBase
    {
        private readonly INguoiDungRepository _repo;
        private readonly IConfiguration _config; 

        public NguoiDungController(INguoiDungRepository repo, IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        [HttpPost("dang-nhap")]
        public IActionResult DangNhap([FromBody] ThongTinDangNhap request)
        {
            var user = _repo.KiemTraDangNhap(request.TaiKhoan, request.MatKhau);

            if (user == null)
            {
                return Unauthorized(new { thongBao = "Sai tài khoản hoặc mật khẩu!" });
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.tendangnhap),
                new Claim(ClaimTypes.Role, user.vaitro) 
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            var jwtString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new
            {
                thongBao = "Đăng nhập thành công!",
                vaiTro = user.vaitro,
                token = jwtString
            });
        }
        [HttpPost("dang-ky")]
        public IActionResult DangKy([FromBody] ThongTinDangKy request)
        {
            var newUser = new Models.NguoiDung
            {
                tendangnhap = request.TaiKhoan,
                matkhau = request.MatKhau
            };

            bool ketQua = _repo.DangKy(newUser);

            if (ketQua)
            {
                return Ok(new { thongBao = "Đăng ký tài khoản thành công!" });
            }
            else
            {
                return BadRequest(new { thongBao = "Tên tài khoản đã tồn tại hoặc có lỗi xảy ra!" });
            }
        }
        [HttpGet("thong-tin-chung")]
        [Authorize]
        public IActionResult ThongTinChung()
        {
            return Ok(new { thongBao = "Bạn đã đưa thẻ VIP hợp lệ. Chào mừng!" });
        }

        [HttpGet("khu-vuc-quan-ly")]
        [Authorize(Roles = "Admin, NguoiBan")]
        public IActionResult KhuVucQuanLy()
        {
            return Ok(new { thongBao = "Xin chào Quản lý/Admin! Bạn được phép xem doanh thu." });
        }
    }
    public class ThongTinDangNhap
    {
        public string TaiKhoan { get; set; }
        public string MatKhau { get; set; }
    }
    public class ThongTinDangKy
    {
        public string TaiKhoan { get; set; }
        public string MatKhau { get; set; }
    }
}