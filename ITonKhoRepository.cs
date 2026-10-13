using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public interface ITonKhoRepository
    {
        IEnumerable<TonKho> GetTatCa();
        TonKho GetTheoId(int id);
        TonKho GetTheoMaSanPham(int masanpham); 
        bool Them(TonKho tk);
        bool Sua(TonKho tk);
        bool Xoa(int id);
    }
}