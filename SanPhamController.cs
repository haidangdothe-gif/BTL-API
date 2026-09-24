using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thuongmaidientu.Models;
using Thuongmaidientu.Repositories;

namespace Thuongmaidientu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SanPhamController : ControllerBase
    {
        private readonly ISanPhamRepository _repo;

        public SanPhamController(ISanPhamRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetTatCa()
        {
            return Ok(_repo.GetTatCa());
        }

        [HttpGet("{id}")]
        public IActionResult GetTheoId(int id)
        {
            var sp = _repo.GetTheoId(id);
            if (sp == null) return NotFound(new { thongBao = "Không tìm thấy sản phẩm!" });
            return Ok(sp);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, NhanVien")]
        public IActionResult Them([FromBody] SanPham sp)
        {
            bool kq = _repo.Them(sp);
            if (kq) return Ok(new { thongBao = "Thêm sản phẩm thành công!" });
            return BadRequest(new { thongBao = "Lỗi khi thêm." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, NhanVien")]
        public IActionResult Sua(int id, [FromBody] SanPham sp)
        {
            sp.id = id;
            bool kq = _repo.Sua(sp);
            if (kq) return Ok(new { thongBao = "Cập nhật sản phẩm thành công!" });
            return BadRequest(new { thongBao = "Lỗi khi cập nhật." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Xoa(int id)
        {
            bool kq = _repo.Xoa(id);
            if (kq) return Ok(new { thongBao = "Xóa sản phẩm thành công!" });
            return BadRequest(new { thongBao = "Lỗi khi xóa." });
        }
        [HttpGet("tim-kiem")]
        public IActionResult TimKiem([FromQuery] string? tuKhoa, [FromQuery] int trangSo = 1, [FromQuery] int soLuong = 10)
        {
            var ds = _repo.TimKiemVaPhanTrang(tuKhoa, trangSo, soLuong);
            return Ok(ds);
        }
    }
}