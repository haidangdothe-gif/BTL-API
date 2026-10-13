using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thuongmaidientu.Models;
using Thuongmaidientu.Repositories;

namespace Thuongmaidientu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin, NhanVien")] 
    public class TonKhoController : ControllerBase
    {
        private readonly ITonKhoRepository _repo;

        public TonKhoController(ITonKhoRepository repo)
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
            var tk = _repo.GetTheoId(id);
            if (tk == null) return NotFound(new { thongBao = "Không tìm thấy thông tin tồn kho!" });
            return Ok(tk);
        }

        [HttpGet("san-pham/{masanpham}")]
        public IActionResult GetTheoMaSanPham(int masanpham)
        {
            var tk = _repo.GetTheoMaSanPham(masanpham);
            if (tk == null) return NotFound(new { thongBao = "Sản phẩm này chưa có thông tin tồn kho!" });
            return Ok(tk);
        }

        [HttpPost]
        public IActionResult Them([FromBody] TonKho tk)
        {
            bool kq = _repo.Them(tk);
            if (kq) return Ok(new { thongBao = "Thêm tồn kho thành công!" });
            return BadRequest(new { thongBao = "Lỗi khi thêm." });
        }

        [HttpPut("{id}")]
        public IActionResult Sua(int id, [FromBody] TonKho tk)
        {
            tk.id = id;
            bool kq = _repo.Sua(tk);
            if (kq) return Ok(new { thongBao = "Cập nhật tồn kho thành công!" });
            return BadRequest(new { thongBao = "Lỗi khi cập nhật." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] 
        public IActionResult Xoa(int id)
        {
            bool kq = _repo.Xoa(id);
            if (kq) return Ok(new { thongBao = "Xóa thông tin tồn kho thành công!" });
            return BadRequest(new { thongBao = "Lỗi khi xóa." });
        }
    }
}