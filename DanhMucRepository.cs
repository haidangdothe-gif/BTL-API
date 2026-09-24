using Dapper;
using Microsoft.Data.SqlClient;
using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public class DanhMucRepository : IDanhMucRepository
    {
        private readonly string _chuoiKetNoi;

        public DanhMucRepository(IConfiguration config)
        {
            _chuoiKetNoi = config.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<DanhMuc> GetTatCa()
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                return db.Query<DanhMuc>("SELECT * FROM danhmuc WHERE daxoa = 0");
            }
        }

        public DanhMuc GetTheoId(int id)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                return db.QueryFirstOrDefault<DanhMuc>("SELECT * FROM danhmuc WHERE id = @Id AND daxoa = 0", new { Id = id });
            }
        }

        public bool Them(DanhMuc dm)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = "INSERT INTO danhmuc (tendanhmuc, madanhmuccha, daxoa) VALUES (@Ten, @Cha, 0)";
                return db.Execute(sql, new { Ten = dm.tendanhmuc, Cha = dm.madanhmuccha }) > 0;
            }
        }

        public bool Sua(DanhMuc dm)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = "UPDATE danhmuc SET tendanhmuc = @Ten, madanhmuccha = @Cha WHERE id = @Id";
                return db.Execute(sql, new { Ten = dm.tendanhmuc, Cha = dm.madanhmuccha, Id = dm.id }) > 0;
            }
        }

        public bool Xoa(int id)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = "UPDATE danhmuc SET daxoa = 1 WHERE id = @Id";
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }
    }
}