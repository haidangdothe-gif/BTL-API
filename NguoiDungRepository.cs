using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public class NguoiDungRepository : INguoiDungRepository
    {
        private readonly string _chuoiKetNoi;

        public NguoiDungRepository(IConfiguration config)
        {
            _chuoiKetNoi = config.GetConnectionString("DefaultConnection");
        }

        public NguoiDung KiemTraDangNhap(string taiKhoan, string matKhau)
        {
            try
            {
                using (var db = new SqlConnection(_chuoiKetNoi))
                {
                    string sql = "SELECT * FROM nguoidung WHERE tendangnhap = @tk AND matkhau = @mk";
                    return db.QueryFirstOrDefault<NguoiDung>(sql, new { tk = taiKhoan, mk = matKhau });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("LỖI RỒI ĐĂNG ƠI: " + ex.Message);
                return null;
            }
        }
        public bool DangKy(NguoiDung nguoiDungMoi)
        {
            try
            {
                using (var db = new SqlConnection(_chuoiKetNoi))
                {
                    string checkSql = "SELECT COUNT(1) FROM nguoidung WHERE tendangnhap = @tk";
                    int count = db.ExecuteScalar<int>(checkSql, new { tk = nguoiDungMoi.tendangnhap });

                    if (count > 0)
                    {
                        return false; 
                    }

                    string sql = "INSERT INTO nguoidung (tendangnhap, matkhau, vaitro) VALUES (@tk, @mk, 'KhachHang')";
                    int soDongThanhCong = db.Execute(sql, new { tk = nguoiDungMoi.tendangnhap, mk = nguoiDungMoi.matkhau });

                    return soDongThanhCong > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("LỖI ĐĂNG KÝ: " + ex.Message);
                return false;
            }
        }
    }
}