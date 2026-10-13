using Microsoft.AspNetCore.Mvc;
using Thuongmaidientu.Models;
using Thuongmaidientu.Repositories;

namespace Thuongmaidientu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonHangController : ControllerBase
    {
        private readonly IDonHangRepository _repo;

        public DonHangController(IDonHangRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("chot-don")]
        public IActionResult ChotDon([FromBody] DatHangRequest request)
        {
            if (string.IsNullOrEmpty(request.DiaChiGiaoHang) || string.IsNullOrEmpty(request.SoDienThoai))
            {
                return BadRequest(new { thongBao = "Vui lòng nhập đầy đủ địa chỉ và số điện thoại giao hàng!" });
            }

            try
            {
                _repo.DatHang(request);
                return Ok(new { thongBao = "Đặt hàng thành công! Cảm ơn bạn đã mua sắm." });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { thongBao = "Lỗi khi đặt hàng: " + ex.Message });
            }
        }
        [HttpGet("lich-su/{maNguoiDung}")]
        public IActionResult LayLichSu(int maNguoiDung)
        {
            var danhSach = _repo.LayLichSuDonHang(maNguoiDung);
            return Ok(danhSach);
        }

        [HttpGet("chi-tiet/{idDonHang}")]
        public IActionResult LayChiTiet(int idDonHang)
        {
            var chiTiet = _repo.LayChiTietDonHang(idDonHang);
            if (chiTiet == null) return NotFound(new { thongBao = "Không tìm thấy đơn hàng này!" });

            return Ok(chiTiet);
        }
        [HttpPut("cap-nhat-trang-thai")]
        public IActionResult CapNhatTrangThai([FromBody] CapNhatTrangThaiRequest request)
        {Thầ
            if (string.IsNullOrEmpty(request.TrangThaiMoi))
            {
                return BadRequest(new { thongBao = "Vui lòng nhập trạng thái mới!" });
            }

            try
            {
                _repo.CapNhatTrangThai(request.IdDonHang, request.TrangThaiMoi);
                return Ok(new { thongBao = $"Đã cập nhật đơn hàng #{request.IdDonHang} thành: {request.TrangThaiMoi}" });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { thongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}