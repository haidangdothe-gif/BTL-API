using Microsoft.AspNetCore.Mvc;
using Thuongmaidientu.Models;
using Thuongmaidientu.Repositories;

namespace Thuongmaidientu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GioHangController : ControllerBase
    {
        private readonly IGioHangRepository _repo;

        public GioHangController(IGioHangRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("them")]
        public IActionResult ThemVaoGio([FromBody] ThemGioHangRequest request)
        {
            if (request.SoLuong <= 0)
                return BadRequest(new { thongBao = "Số lượng phải lớn hơn 0" });

            _repo.ThemVaoGio(request);
            return Ok(new { thongBao = "Đã thêm vào giỏ hàng thành công!" });
        }

        [HttpGet("xem/{maNguoiDung}")]
        public IActionResult XemGioHang(int maNguoiDung)
        {
            var gioHang = _repo.LayGioHang(maNguoiDung);
            return Ok(gioHang);
        }

        [HttpDelete("xoa/{idGioHang}")]
        public IActionResult XoaKhoiGio(int idGioHang)
        {
            _repo.XoaKhoiGio(idGioHang);
            return Ok(new { thongBao = "Đã xóa sản phẩm khỏi giỏ hàng!" });
        }
    }
}