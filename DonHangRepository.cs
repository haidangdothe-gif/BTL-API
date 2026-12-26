using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public class DonHangRepository : IDonHangRepository
    {
        private readonly string _chuoiKetNoi;

        public DonHangRepository(IConfiguration config)
        {
            _chuoiKetNoi = config.GetConnectionString("DefaultConnection");
        }

        public void DatHang(DatHangRequest request)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@MaNguoiDung", request.MaNguoiDung);
                parameters.Add("@MaKhuyenMai", request.MaKhuyenMai);
                parameters.Add("@PhuongThucThanhToan", request.PhuongThucThanhToan);

                db.Execute("sp_donhang_dathang", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public IEnumerable<LichSuDonHangDTO> LayLichSuDonHang(int maNguoiDung)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = @"
                    SELECT id AS Id, makhuyenmai AS MaKhuyenMai, tongtien AS TongTien, 
                           trangthaidon AS TrangThaiDon, trangthaigiao AS TrangThaiGiao
                    FROM donhang 
                    WHERE manguoidung = @MaNguoiDung AND daxoa = 0
                    ORDER BY id DESC";

                return db.Query<LichSuDonHangDTO>(sql, new { MaNguoiDung = maNguoiDung });
            }
        }

        public IEnumerable<ChiTietDonHangDTO> LayChiTietDonHang(int idDonHang)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = @"
                    SELECT ct.masanpham AS MaSanPham, sp.tensanpham AS TenSanPham, 
                           ct.soluong AS SoLuong, ct.dongia AS DonGia, 
                           (ct.soluong * ct.dongia) AS ThanhTien
                    FROM chitietdonhang ct
                    JOIN sanpham sp ON ct.masanpham = sp.id
                    WHERE ct.madonhang = @IdDonHang";

                return db.Query<ChiTietDonHangDTO>(sql, new { IdDonHang = idDonHang });
            }
        }

        public void CapNhatTrangThai(int idDonHang, string trangThaiMoi)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                string sql = "UPDATE donhang SET trangthaidon = @TrangThai WHERE id = @IdDonHang";
                db.Execute(sql, new { TrangThai = trangThaiMoi, IdDonHang = idDonHang });
            }
        }
    }
}