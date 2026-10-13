namespace Thuongmaidientu.Models
{
    public class DoanhThuTheoNgayDTO
    {
        public DateTime Ngay { get; set; }
        public decimal TongDoanhThu { get; set; }
        public int SoDonHang { get; set; }
    }

    public class TopSanPhamDTO
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public int TongSoLuongBan { get; set; }
        public decimal TongDoanhThu { get; set; }
    }
}