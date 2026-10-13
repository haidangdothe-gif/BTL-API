using Dapper;
using Microsoft.Data.SqlClient;
using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public class TonKhoRepository : ITonKhoRepository
    {
        private readonly string _chuoiKetNoi;

        public TonKhoRepository(IConfiguration config)
        {
            _chuoiKetNoi = config.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<TonKho> GetTatCa()
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                return db.Query<TonKho>("SELECT * FROM tonkho WHERE daxoa = 0");
            }
        }

        public TonKho GetTheoId(int id)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                return db.QueryFirstOrDefault<TonKho>("SELECT * FROM tonkho WHERE id = @Id AND daxoa = 0", new { Id = id });
            }
        }

        public TonKho GetTheoMaSanPham(int masanpham)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                return db.QueryFirstOrDefault<TonKho>("SELECT * FROM tonkho WHERE masanpham = @MaSP AND daxoa = 0", new { MaSP = masanpham });
            }
        }

        public bool Them(TonKho tk)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = "INSERT INTO tonkho (masanpham, soluong, daxoa) VALUES (@MaSP, @SL, 0)";
                return db.Execute(sql, new { MaSP = tk.masanpham, SL = tk.soluong }) > 0;
            }
        }

        public bool Sua(TonKho tk)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = "UPDATE tonkho SET masanpham = @MaSP, soluong = @SL WHERE id = @Id";
                return db.Execute(sql, new { MaSP = tk.masanpham, SL = tk.soluong, Id = tk.id }) > 0;
            }
        }

        public bool Xoa(int id)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = "UPDATE tonkho SET daxoa = 1 WHERE id = @Id";
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }
    }
}