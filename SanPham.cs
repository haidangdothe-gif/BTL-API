namespace Thuongmaidientu.Models
{
    public class SanPham
    {
        public int id { get; set; }
        public int madanhmuc { get; set; }
        public string tensanpham { get; set; }
        public string mota { get; set; }
        public decimal gia { get; set; }
        public bool daxoa { get; set; }
    }
}