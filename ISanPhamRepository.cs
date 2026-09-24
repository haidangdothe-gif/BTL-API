using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public interface ISanPhamRepository
    {
        IEnumerable<SanPham> GetTatCa();
        SanPham GetTheoId(int id);
        bool Them(SanPham sp);
        bool Sua(SanPham sp);
        bool Xoa(int id);

        IEnumerable<SanPham> TimKiemVaPhanTrang(string tuKhoa, int trangSo, int soLuongMotTrang);
    }
}