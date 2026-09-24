using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public interface INguoiDungRepository
    {
        NguoiDung KiemTraDangNhap(string taiKhoan, string matKhau);

        bool DangKy(NguoiDung nguoiDungMoi);
    }
}
