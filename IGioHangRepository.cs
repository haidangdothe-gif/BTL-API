using System.Collections.Generic;
using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public interface IGioHangRepository
    {
        void ThemVaoGio(ThemGioHangRequest request);
        IEnumerable<GioHangDTO> LayGioHang(int maNguoiDung);
        void XoaKhoiGio(int idGioHang);
    }
}