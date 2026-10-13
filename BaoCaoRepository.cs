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
                string sql = @"
                    SELECT 
                        CAST(ngaydat AS DATE) AS Ngay, 
                        SUM(tongtien) AS TongDoanhThu, 
                        COUNT(id) AS SoDonHang 
                    FROM donhang 
                    WHERE ngaydat >= @TuNgay AND ngaydat <= @DenNgay 
                          AND trangthai != N'Đã hủy'
                    GROUP BY CAST(ngaydat AS DATE)
                    ORDER BY Ngay ASC";

                return db.Query<DoanhThuTheoNgayDTO>(sql, new { TuNgay = tuNgay, DenNgay = denNgay });
            }
        }

        public IEnumerable<TopSanPhamDTO> LayTopSanPhamBanChay(int top)
        {
            using (var db = new SqlConnection(_chuoiKetNoi))
            {
                // Dùng biến @Top tĩnh do Dapper không hỗ trợ biến truyền thẳng vào hàm TOP() của SQL Server theo cách thông thường
                string sql = $@"
                    SELECT TOP ({top}) 
                        ct.masanpham AS MaSanPham, 
                        sp.tensanpham AS TenSanPham, 
                        SUM(ct.soluong) AS TongSoLuongBan, 
                        SUM(ct.soluong * ct.dongia) AS TongDoanhThu
                    FROM chitietdonhang ct
                    JOIN sanpham sp ON ct.masanpham = sp.id
                    JOIN donhang dh ON ct.madonhang = dh.id
                    WHERE dh.trangthai != N'Đã hủy'
                    GROUP BY ct.masanpham, sp.tensanpham
                    ORDER BY TongSoLuongBan DESC";

                return db.Query<TopSanPhamDTO>(sql);
            }
        }
    }
}