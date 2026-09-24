using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public interface IDanhMucRepository
    {
        IEnumerable<DanhMuc> GetTatCa(); 
        DanhMuc GetTheoId(int id);       
        bool Them(DanhMuc danhMuc);      
        bool Sua(DanhMuc danhMuc);       
        bool Xoa(int id);               
    }
}