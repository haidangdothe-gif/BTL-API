using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public interface IDonHangRepository
    {
        void DatHang(DatHangRequest request);
        IEnumerable<LichSuDonHangDTO> LayLichSuDonHang(int maNguoiDung);
        IEnumerable<ChiTietDonHangDTO> LayChiTietDonHang(int idDonHang);

        void CapNhatTrangThai(int idDonHang, string trangThaiMoi);
    }

}