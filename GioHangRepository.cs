using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public class GioHangRepository : IGioHangRepository
    {
        private readonly string _chuoiKetNoi;

        public GioHangRepository(IConfiguration config)
        {
            _chuoiKetNoi = config.GetConnectionString("DefaultConnection");
        }

        public void ThemVaoGio(ThemGioHangRequest request)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@MaNguoiDung", request.MaNguoiDung);
                parameters.Add("@MaSanPham", request.MaSanPham);
                parameters.Add("@SoLuong", request.SoLuong);

                db.Execute("sp_giohang_them", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public IEnumerable<GioHangDTO> LayGioHang(int maNguoiDung)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@MaNguoiDung", maNguoiDung);

                return db.Query<GioHangDTO>("sp_giohang_laytheonguoidung", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public void XoaKhoiGio(int idGioHang)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                db.Execute("DELETE FROM giohang WHERE id = @Id", new { Id = idGioHang });
            }
        }
    }
}