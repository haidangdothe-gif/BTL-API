using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thuongmaidientu.Models;
using Thuongmaidientu.Repositories;

namespace Thuongmaidientu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanhMucController : ControllerBase
    {
        private readonly IDanhMucRepository _repo;

        public DanhMucController(IDanhMucRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetTatCa()
        {
            var ds = _repo.GetTatCa();
            return Ok(ds);
        }

        [HttpGet("{id}")]
        public IActionResult GetTheoId(int id)
        {
            var dm = _repo.GetTheoId(id);
            if (dm == null) return NotFound(new { thongBao = "Không tìm thấy danh mục!" });
            return Ok(dm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, NhanVien")]
        public IActionResult Them([FromBody] DanhMuc dm)
        {
            bool kq = _repo.Them(dm);
            if (kq) return Ok(new { thongBao = "Thêm danh mục thành công!" });
            return BadRequest(new { thongBao = "Lỗi khi thêm danh mục." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, NhanVien")]
        public IActionResult Sua(int id, [FromBody] DanhMuc dm)
        {
            dm.id = id; 
            bool kq = _repo.Sua(dm);
            if (kq) return Ok(new { thongBao = "Cập nhật danh mục thành công!" });
            return BadRequest(new { thongBao = "Lỗi khi cập nhật." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Xoa(int id)
        {
            bool kq = _repo.Xoa(id);
            if (kq) return Ok(new { thongBao = "Xóa danh mục thành công!" });
            return BadRequest(new { thongBao = "Lỗi khi xóa." });
        }
    }
}