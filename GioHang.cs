namespace Thuongmaidientu.Models
{
    public class GioHangDTO
    {
        public int Id { get; set; }
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public class ThemGioHangRequest
    {
        public int MaNguoiDung { get; set; }
        public int MaSanPham { get; set; }
        public int SoLuong { get; set; }
    }
}