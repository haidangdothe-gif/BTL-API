namespace Thuongmaidientu.Models
{
    public class DatHangRequest
    {
        public int MaNguoiDung { get; set; }
        public int? MaKhuyenMai { get; set; }
        public string PhuongThucThanhToan { get; set; }
    }

    public class LichSuDonHangDTO
    {
        public int Id { get; set; }
        public int? MaKhuyenMai { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThaiDon { get; set; }
        public string TrangThaiGiao { get; set; }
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