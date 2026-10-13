namespace Thuongmaidientu.Models
{
    public class DatHangRequest
    {
        public int MaNguoiDung { get; set; }
        public string DiaChiGiaoHang { get; set; }
        public string SoDienThoai { get; set; }
        public string GhiChu { get; set; }
    }
    public class LichSuDonHangDTO
    {
        public int Id { get; set; } 
        public DateTime NgayDat { get; set; }
        public string TrangThai { get; set; }
        public string DiaChiGiaoHang { get; set; }
        public decimal TongTien { get; set; }
    }

    public class ChiTietDonHangDTO
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }
    public class CapNhatTrangThaiRequest
    {
        public int IdDonHang { get; set; }
        public string TrangThaiMoi { get; set; }
    }
}