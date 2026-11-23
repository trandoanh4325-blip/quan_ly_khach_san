using System;
using System.Data;
using QLKS.DAO;

namespace QLKS.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAO dao = new ThongKeDAO();

        // Lọc theo khoảng ngày hoặc theo một tháng/quý/năm cụ thể.
        // Mốc kết thúc truyền xuống DAO luôn là đầu ngày tiếp theo (exclusive).
        public DataTable BaoCao(string loai, string doiTuong, string kieuThoiGian,
            DateTime tu, DateTime den, int nam, int thang = 1, int quy = 1, string phamVi = null)
        {
            if (nam < 2000 || nam > 2100) throw new ArgumentException("Năm không hợp lệ.");
            if (thang < 1 || thang > 12) throw new ArgumentException("Tháng phải từ 1 đến 12.");
            if (quy < 1 || quy > 4) throw new ArgumentException("Quý phải từ 1 đến 4.");
            DateTime from;
            DateTime to;
            string kieuLoc = phamVi ?? kieuThoiGian;
            switch (kieuLoc)
            {
                case "Ngày":
                case "Khoảng ngày":
                    if (tu.Date > den.Date) throw new ArgumentException("Từ ngày phải trước hoặc bằng đến ngày.");
                    from = tu.Date;
                    to = den.Date.AddDays(1);
                    break;
                case "Tháng":
                    from = new DateTime(nam, thang, 1);
                    to = from.AddMonths(1);
                    break;
                case "Quý":
                    from = new DateTime(nam, (quy - 1) * 3 + 1, 1);
                    to = from.AddMonths(3);
                    break;
                case "Năm":
                    from = new DateTime(nam, 1, 1);
                    to = from.AddYears(1);
                    break;
                default: throw new ArgumentException("Kiểu thời gian không hợp lệ.");
            }

            switch (loai)
            {
                case "Tổng thu - Tổng chi - Lợi nhuận": return dao.ThuChi(from, to);
                case "Bảng chéo doanh thu theo quý":
                    if (doiTuong != "Nhân viên" && doiTuong != "Khách hàng" && doiTuong != "Sản phẩm")
                        throw new ArgumentException("Chọn đối tượng bảng chéo.");
                    return ThemDongTong(dao.TheoQuy(doiTuong, nam));
                case "Thống kê theo đối tượng và thời gian": return dao.TheoThoiGian(doiTuong, kieuThoiGian, from, to);
                case "Thống kê khách hàng và sản phẩm": return dao.HaiKhoa(from, to);
                case "Thống kê nhân viên, sản phẩm và năm": return dao.BaKhoa(from, to);
                default: throw new ArgumentException("Chọn báo cáo thống kê hợp lệ.");
            }
        }

        // Tổng theo từng cột Q1-Q4 và cột tổng cộng giống mẫu trong đề của cô.
        private static DataTable ThemDongTong(DataTable bang)
        {
            DataRow tong = bang.NewRow();
            tong["doi_tuong"] = "TỔNG CỘNG";
            foreach (string cot in new[] { "Q1", "Q2", "Q3", "Q4", "tong_cong" })
            {
                decimal so = 0;
                foreach (DataRow row in bang.Rows)
                    if (row[cot] != DBNull.Value) so += Convert.ToDecimal(row[cot]);
                tong[cot] = so;
            }
            bang.Rows.Add(tong);
            return bang;
        }
    }
}
