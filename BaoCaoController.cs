using System;
using Microsoft.AspNetCore.Mvc;
using Thuongmaidientu.Repositories;

namespace Thuongmaidientu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaoCaoController : ControllerBase
    {
        private readonly IBaoCaoRepository _repo;

        public BaoCaoController(IBaoCaoRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("doanh-thu")]
        public IActionResult LayDoanhThu([FromQuery] DateTime tuNgay, [FromQuery] DateTime denNgay)
        {
            if (tuNgay > denNgay)
            {
                return BadRequest(new { thongBao = "Ngày bắt đầu không được lớn hơn ngày kết thúc!" });
            }

            var thongKe = _repo.ThongKeDoanhThu(tuNgay, denNgay);
            return Ok(thongKe);
        }

        [HttpGet("top-san-pham")]
        public IActionResult LayTopSanPham([FromQuery] int soLuong = 10) // Mặc định lấy top 10
        {
            if (soLuong <= 0 || soLuong > 100)
            {
                return BadRequest(new { thongBao = "Số lượng sản phẩm cần lấy phải từ 1 đến 100!" });
            }

            var danhSach = _repo.LayTopSanPhamBanChay(soLuong);
            return Ok(danhSach);
        }
    }
}