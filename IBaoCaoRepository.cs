using System;
using System.Collections.Generic;
using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public interface IBaoCaoRepository
    {
        IEnumerable<DoanhThuTheoNgayDTO> ThongKeDoanhThu(DateTime tuNgay, DateTime denNgay);
        IEnumerable<TopSanPhamDTO> LayTopSanPhamBanChay(int top);
    }
}