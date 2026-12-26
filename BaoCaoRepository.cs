using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using Thuongmaidientu.Models;

namespace Thuongmaidientu.Repositories
{
    public class BaoCaoRepository : IBaoCaoRepository
    {
        private readonly string _chuoiKetNoi;

        public BaoCaoRepository(IConfiguration config)
        {
            _chuoiKetNoi = config.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<DoanhThuTheoNgayDTO> ThongKeDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                // Vì bảng donhang không tạo cột ngaydat, ta lấy ngày hiện tại (GETDATE) 
                // và lọc theo đúng cột trangthaidon, daxoa của bảng donhang
                string sql = @"
                    SELECT 
                        CAST(GETDATE() AS DATE) AS Ngay, 
                        ISNULL(SUM(tongtien), 0) AS TongDoanhThu, 
                        COUNT(id) AS SoDonHang 
                    FROM donhang 
                    WHERE daxoa = 0 
                      AND ISNULL(trangthaidon, '') != N'Đã hủy'
                      AND ISNULL(trangthaidon, '') != 'DaHuy'";

                return db.Query<DoanhThuTheoNgayDTO>(sql, new { TuNgay = tuNgay, DenNgay = denNgay });
            }
        }

        public IEnumerable<TopSanPhamDTO> LayTopSanPhamBanChay(int top)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                // Đã đổi dh.trangthai thành dh.trangthaidon khớp 100% với bảng donhang
                string sql = $@"
                    SELECT TOP ({top}) 
                        ct.masanpham AS MaSanPham, 
                        sp.tensanpham AS TenSanPham, 
                        SUM(ct.soluong) AS TongSoLuongBan, 
                        SUM(ct.soluong * ct.dongia) AS TongDoanhThu
                    FROM chitietdonhang ct
                    JOIN sanpham sp ON ct.masanpham = sp.id
                    JOIN donhang dh ON ct.madonhang = dh.id
                    WHERE dh.daxoa = 0 
                      AND ISNULL(dh.trangthaidon, '') != N'Đã hủy'
                      AND ISNULL(dh.trangthaidon, '') != 'DaHuy'
                    GROUP BY ct.masanpham, sp.tensanpham
                    ORDER BY TongSoLuongBan DESC";

                return db.Query<TopSanPhamDTO>(sql);
            }
        }
    }
}