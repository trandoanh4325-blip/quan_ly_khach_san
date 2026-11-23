using System;
using System.Data;

namespace QLKS.DAO
{
    public class ThongKeDAO
    {
        public DataTable ThuChi(DateTime from, DateTime to)
        {
            return MyConnection.ExecuteQuery(@"
SELECT 'Tổng thu (hóa đơn)' AS chi_tieu,
       COALESCE(SUM(tong_tien_hoa_don), 0) AS so_tien
FROM hoa_don WHERE ngay_thanh_toan >= @f AND ngay_thanh_toan < @t
UNION ALL
SELECT 'Tổng chi (phiếu nhập)', COALESCE(SUM(tong_tien_nhap), 0)
FROM phieu_nhap WHERE ngay_nhap >= @f AND ngay_nhap < @t
UNION ALL
SELECT 'Lợi nhuận',
 (SELECT COALESCE(SUM(tong_tien_hoa_don),0) FROM hoa_don
  WHERE ngay_thanh_toan >= @f AND ngay_thanh_toan < @t) -
 (SELECT COALESCE(SUM(tong_tien_nhap),0) FROM phieu_nhap
  WHERE ngay_nhap >= @f AND ngay_nhap < @t)", MyConnection.P("@f", from), MyConnection.P("@t", to));
        }

        // Nhân viên / khách hàng tính toàn bộ hóa đơn; sản phẩm tính chi tiết phụ thu.
        public DataTable TheoQuy(string doiTuong, int nam)
        {
            string source, ten, soTien;
            switch (doiTuong)
            {
                case "Nhân viên":
                    source = "hoa_don h JOIN nhan_vien n ON n.ma_nv = h.ma_nv";
                    ten = "CONCAT(n.ma_nv, ' - ', n.ho_ten)";
                    soTien = "h.tong_tien_hoa_don";
                    break;
                case "Khách hàng":
                    source = "hoa_don h JOIN khach_hang n ON n.ma_kh = h.ma_kh";
                    ten = "CONCAT(n.ma_kh, ' - ', n.ho_ten)";
                    soTien = "h.tong_tien_hoa_don";
                    break;
                case "Sản phẩm":
                    source = @"hoa_don h JOIN chi_tiet_phu_thu c ON c.ma_hoa_don = h.ma_hoa_don
JOIN phu_thu pt ON pt.ma_phu_thu = c.ma_phu_thu
JOIN san_pham n ON n.ma_sp = pt.ma_sp";
                    ten = "CONCAT(n.ma_sp, ' - ', n.ten_sp)";
                    soTien = "c.thanh_tien";
                    break;
                default: throw new ArgumentException("Đối tượng thống kê không hợp lệ.");
            }
            string sql = $@"
SELECT {ten} AS doi_tuong,
 COALESCE(SUM(CASE WHEN QUARTER(h.ngay_thanh_toan)=1 THEN {soTien} ELSE 0 END),0) AS Q1,
 COALESCE(SUM(CASE WHEN QUARTER(h.ngay_thanh_toan)=2 THEN {soTien} ELSE 0 END),0) AS Q2,
 COALESCE(SUM(CASE WHEN QUARTER(h.ngay_thanh_toan)=3 THEN {soTien} ELSE 0 END),0) AS Q3,
 COALESCE(SUM(CASE WHEN QUARTER(h.ngay_thanh_toan)=4 THEN {soTien} ELSE 0 END),0) AS Q4,
 COALESCE(SUM({soTien}),0) AS tong_cong
FROM {source}
WHERE h.ngay_thanh_toan >= @f AND h.ngay_thanh_toan < @t
GROUP BY 1 ORDER BY 1";
            return MyConnection.ExecuteQuery(sql,
                MyConnection.P("@f", new DateTime(nam, 1, 1)),
                MyConnection.P("@t", new DateTime(nam + 1, 1, 1)));
        }

        public DataTable TheoThoiGian(string doiTuong, string kieu,
            DateTime from, DateTime to)
        {
            // Biểu thức cột thời gian có giá trị cố định, không ghép đầu vào vào SQL.
            string nhomThoiGian;
            switch (kieu)
            {
                case "Ngày": nhomThoiGian = "DATE_FORMAT(h.ngay_thanh_toan,'%Y-%m-%d')"; break;
                case "Tháng": nhomThoiGian = "DATE_FORMAT(h.ngay_thanh_toan,'%Y-%m')"; break;
                case "Quý": nhomThoiGian = "CONCAT(YEAR(h.ngay_thanh_toan),'-Q',QUARTER(h.ngay_thanh_toan))"; break;
                case "Năm": nhomThoiGian = "YEAR(h.ngay_thanh_toan)"; break;
                case "Khoảng ngày": nhomThoiGian = "'Khoảng đã chọn'"; break;
                default: throw new ArgumentException("Kiểu thời gian không hợp lệ.");
            }
            string source, ten, soTien;
            switch (doiTuong)
            {
                case "Nhân viên":
                    source = "hoa_don h JOIN nhan_vien n ON n.ma_nv = h.ma_nv";
                    ten = "CONCAT(n.ma_nv, ' - ', n.ho_ten)";
                    soTien = "h.tong_tien_hoa_don";
                    break;
                case "Khách hàng":
                    source = "hoa_don h JOIN khach_hang n ON n.ma_kh = h.ma_kh";
                    ten = "CONCAT(n.ma_kh, ' - ', n.ho_ten)";
                    soTien = "h.tong_tien_hoa_don";
                    break;
                case "Sản phẩm":
                    source = @"hoa_don h JOIN chi_tiet_phu_thu c ON c.ma_hoa_don = h.ma_hoa_don
JOIN phu_thu pt ON pt.ma_phu_thu = c.ma_phu_thu
JOIN san_pham n ON n.ma_sp = pt.ma_sp";
                    ten = "CONCAT(n.ma_sp, ' - ', n.ten_sp)";
                    soTien = "c.thanh_tien";
                    break;
                default: throw new ArgumentException("Đối tượng thống kê không hợp lệ.");
            }
            string sql = $@"SELECT {nhomThoiGian} AS thoi_gian,
{ten} AS doi_tuong, COALESCE(SUM({soTien}),0) AS tong_tien
FROM {source}
WHERE h.ngay_thanh_toan >= @f AND h.ngay_thanh_toan < @t
GROUP BY 1,2 ORDER BY 1,2";
            return MyConnection.ExecuteQuery(sql, MyConnection.P("@f", from), MyConnection.P("@t", to));
        }

        public DataTable HaiKhoa(DateTime from, DateTime to)
        {
            return MyConnection.ExecuteQuery(@"
SELECT CONCAT(h.ma_kh,' - ',k.ho_ten) AS khach_hang,
       CONCAT(s.ma_sp,' - ',s.ten_sp) AS san_pham,
       COALESCE(SUM(c.thanh_tien),0) AS tong_tien
FROM hoa_don h
JOIN khach_hang k ON k.ma_kh = h.ma_kh
JOIN chi_tiet_phu_thu c ON c.ma_hoa_don = h.ma_hoa_don
JOIN phu_thu pt ON pt.ma_phu_thu = c.ma_phu_thu
JOIN san_pham s ON s.ma_sp = pt.ma_sp
WHERE h.ngay_thanh_toan >= @f AND h.ngay_thanh_toan < @t
GROUP BY 1,2 ORDER BY 1,2", MyConnection.P("@f", from), MyConnection.P("@t", to));
        }

        public DataTable BaKhoa(DateTime from, DateTime to)
        {
            return MyConnection.ExecuteQuery(@"
SELECT CONCAT(h.ma_nv,' - ',n.ho_ten) AS nhan_vien,
       CONCAT(s.ma_sp,' - ',s.ten_sp) AS san_pham,
       YEAR(h.ngay_thanh_toan) AS nam,
       COALESCE(SUM(c.thanh_tien),0) AS tong_tien
FROM hoa_don h
JOIN nhan_vien n ON n.ma_nv = h.ma_nv
JOIN chi_tiet_phu_thu c ON c.ma_hoa_don = h.ma_hoa_don
JOIN phu_thu pt ON pt.ma_phu_thu = c.ma_phu_thu
JOIN san_pham s ON s.ma_sp = pt.ma_sp
WHERE h.ngay_thanh_toan >= @f AND h.ngay_thanh_toan < @t
GROUP BY 1,2,3 ORDER BY 3,1,2", MyConnection.P("@f", from), MyConnection.P("@t", to));
        }
    }
}
