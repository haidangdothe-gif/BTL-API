using Dapper;
using Microsoft.Data.SqlClient;
using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public class SanPhamRepository : ISanPhamRepository
    {
        private readonly string _chuoiKetNoi;

        public SanPhamRepository(IConfiguration config)
        {
            _chuoiKetNoi = config.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<SanPham> GetTatCa()
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                return db.Query<SanPham>("SELECT * FROM sanpham WHERE daxoa = 0");
            }
        }

        public SanPham GetTheoId(int id)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                return db.QueryFirstOrDefault<SanPham>("SELECT * FROM sanpham WHERE id = @Id AND daxoa = 0", new { Id = id });
            }
        }

        public bool Them(SanPham sp)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = "INSERT INTO sanpham (madanhmuc, tensanpham, mota, gia, daxoa) VALUES (@MaDM, @Ten, @MoTa, @Gia, 0)";
                return db.Execute(sql, new { MaDM = sp.madanhmuc, Ten = sp.tensanpham, MoTa = sp.mota, Gia = sp.gia }) > 0;
            }
        }

        public bool Sua(SanPham sp)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = "UPDATE sanpham SET madanhmuc = @MaDM, tensanpham = @Ten, mota = @MoTa, gia = @Gia WHERE id = @Id";
                return db.Execute(sql, new { MaDM = sp.madanhmuc, Ten = sp.tensanpham, MoTa = sp.mota, Gia = sp.gia, Id = sp.id }) > 0;
            }
        }

        public bool Xoa(int id)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = "UPDATE sanpham SET daxoa = 1 WHERE id = @Id";
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }
        public IEnumerable<SanPham> TimKiemVaPhanTrang(string tuKhoa, int trangSo, int soLuongMotTrang)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                int boQua = (trangSo - 1) * soLuongMotTrang;

                string sql = @"
                    SELECT * FROM sanpham 
                    WHERE daxoa = 0 
                    AND (@TuKhoa IS NULL OR tensanpham LIKE '%' + @TuKhoa + '%')
                    ORDER BY id DESC -- Sắp xếp mới nhất lên đầu
                    OFFSET @BoQua ROWS FETCH NEXT @Lay ROWS ONLY";

                return db.Query<SanPham>(sql, new
                {
                    TuKhoa = string.IsNullOrEmpty(tuKhoa) ? null : tuKhoa,
                    BoQua = boQua,
                    Lay = soLuongMotTrang
                });
            }
        }
    }
}