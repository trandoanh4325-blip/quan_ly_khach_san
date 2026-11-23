using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using ClosedXML.Excel;

namespace QLKS.Common
{
    /// <summary>
    /// Export reports with ClosedXML instead of hand-writing XLSX XML.
    /// Only used by frmThongKe. All other Excel flows remain unchanged.
    /// </summary>
    public static class ThongKeExcelExporter
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        private static string ColumnTitle(string name)
        {
            switch ((name ?? "").ToLowerInvariant())
            {
                case "thoi_gian": return "Thời gian";
                case "doi_tuong": return "Đối tượng";
                case "tong_tien": return "Tổng doanh thu (VNĐ)";
                case "tong_cong": return "Tổng cộng (VNĐ)";
                case "chi_tieu": return "Chỉ tiêu";
                case "so_tien": return "Số tiền (VNĐ)";
                case "khach_hang": return "Khách hàng";
                case "nhan_vien": return "Nhân viên";
                case "san_pham": return "Sản phẩm";
                case "nam": return "Năm";
                case "doanh_thu": return "Doanh thu (VNĐ)";
                case "tong_thu": return "Tổng thu (VNĐ)";
                case "tong_chi": return "Tổng chi (VNĐ)";
                case "loi_nhuan": return "Lợi nhuận (VNĐ)";
                default: return name;
            }
        }

        private static bool Money(DataColumn c)
        {
            var name = c.ColumnName.ToLowerInvariant();
            return name == "q1" || name == "q2" || name == "q3" || name == "q4" ||
                   name == "tong_tien" || name == "tong_cong" || name == "so_tien" ||
                   name == "doanh_thu" || name == "tong_thu" || name == "tong_chi" || name == "loi_nhuan";
        }

        private static bool IsNumeric(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            return type == typeof(byte) || type == typeof(short) || type == typeof(int) ||
                   type == typeof(long) || type == typeof(float) || type == typeof(double) ||
                   type == typeof(decimal) || type == typeof(uint) || type == typeof(ulong);
        }

        private static bool TotalRow(DataRow row)
        {
            foreach (var item in row.ItemArray)
            {
                string text = item == DBNull.Value ? "" : Convert.ToString(item, Vi) ?? "";
                if (text.Trim().Equals("TỔNG CỘNG", StringComparison.OrdinalIgnoreCase) ||
                    text.Trim().Equals("TONG CONG", StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public static void Xuat(string path, DataTable table, string reportName, string filterDescription)
        {
            if (table == null || table.Columns.Count == 0)
                throw new ArgumentException("Chưa có dữ liệu thống kê để xuất.");
            if (table.Columns.Count > 16384 || table.Rows.Count > 1048570)
                throw new ArgumentException("Báo cáo vượt giới hạn hàng hoặc cột Excel.");

            int cols = table.Columns.Count;
            int dataStart = 5;
            int dataEnd = dataStart + table.Rows.Count - 1;
            bool existingTotal = table.Rows.Count > 0 && TotalRow(table.Rows[table.Rows.Count - 1]);
            bool summary = table.Columns.Contains("chi_tieu") && table.Columns.Contains("so_tien");
            bool addTotal = !summary && !existingTotal && table.Rows.Count > 0 && table.Columns.Cast<DataColumn>().Any(Money);
            int bottomRow = dataEnd + (addTotal ? 1 : 0);
            string temp = path + ".partial.xlsx";
            try
            {
                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("ThongKe");
                    ws.Style.Font.FontName = "Calibri";
                    ws.Style.Font.FontSize = 11;
                    ws.ShowGridLines = false;

                    ws.Cell(1, 1).Value = "BÁO CÁO THỐNG KÊ - " + (reportName ?? "THỐNG KÊ").ToUpper(Vi);
                    ws.Cell(2, 1).Value = filterDescription ?? "";
                    ws.Cell(3, 1).Value = "Đơn vị: VNĐ | Số dòng dữ liệu: " + table.Rows.Count.ToString("N0", Vi);
                    if (cols > 1)
                    {
                        ws.Range(1, 1, 1, cols).Merge();
                        ws.Range(2, 1, 2, cols).Merge();
                        ws.Range(3, 1, 3, cols).Merge();
                    }
                    var title = ws.Range(1, 1, 1, cols);
                    title.Style.Font.Bold = true;
                    title.Style.Font.FontSize = 16;
                    title.Style.Font.FontColor = XLColor.FromHtml("#263238");
                    title.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    title.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Row(1).Height = 34;
                    for (int r = 2; r <= 3; r++)
                    {
                        var line = ws.Range(r, 1, r, cols);
                        line.Style.Font.FontSize = 10;
                        line.Style.Font.FontColor = XLColor.FromHtml("#666666");
                        line.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        ws.Row(r).Height = 22;
                    }

                    for (int c = 0; c < cols; c++)
                        ws.Cell(4, c + 1).Value = ColumnTitle(table.Columns[c].ColumnName);
                    var headings = ws.Range(4, 1, 4, cols);
                    headings.Style.Font.Bold = true;
                    headings.Style.Fill.BackgroundColor = XLColor.FromHtml("#E9EDF2");
                    headings.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    headings.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    headings.Style.Alignment.WrapText = true;
                    ws.Row(4).Height = 32;

                    for (int r = 0; r < table.Rows.Count; r++)
                    {
                        int rr = dataStart + r;
                        bool isTotal = existingTotal && r == table.Rows.Count - 1;
                        for (int c = 0; c < cols; c++)
                        {
                            var cell = ws.Cell(rr, c + 1);
                            object value = table.Rows[r][c];
                            if (value == null || value == DBNull.Value) continue;
                            if (IsNumeric(table.Columns[c].DataType))
                            {
                                cell.Value = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                            }
                            else if (value is DateTime date)
                            {
                                cell.Value = date;
                                cell.Style.DateFormat.Format = "dd/MM/yyyy";
                            }
                            else
                            {
                                string raw = Convert.ToString(value, Vi) ?? "";
                                // Some DAOs return numeric values as strings.
                                if (Money(table.Columns[c]) && decimal.TryParse(raw, NumberStyles.Any, Vi, out decimal money))
                                    cell.Value = (double)money;
                                else
                                    cell.Value = raw;
                            }
                            if (Money(table.Columns[c]))
                            {
                                cell.Style.NumberFormat.Format = "#,##0;[Red](#,##0);0";
                                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                            }
                        }
                        if (isTotal)
                        {
                            var totalRange = ws.Range(rr, 1, rr, cols);
                            totalRange.Style.Font.Bold = true;
                            totalRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#F0F0F0");
                        }
                    }
                    if (addTotal)
                    {
                        int r = dataEnd + 1;
                        ws.Cell(r, 1).Value = "TỔNG CỘNG";
                        for (int c = 0; c < cols; c++)
                        {
                            if (!Money(table.Columns[c])) continue;
                            string letter = ws.Cell(1, c + 1).Address.ColumnLetter;
                            var cell = ws.Cell(r, c + 1);
                            cell.FormulaA1 = "SUM(" + letter + dataStart + ":" + letter + dataEnd + ")";
                            cell.Style.NumberFormat.Format = "#,##0;[Red](#,##0);0";
                        }
                        var totalRange = ws.Range(r, 1, r, cols);
                        totalRange.Style.Font.Bold = true;
                        totalRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#F0F0F0");
                        ws.Row(r).Height = 25;
                    }

                    if (bottomRow >= 4)
                    {
                        var grid = ws.Range(4, 1, bottomRow, cols);
                        grid.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        grid.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                        grid.Style.Border.OutsideBorderColor = XLColor.FromHtml("#D7DDE2");
                        grid.Style.Border.InsideBorderColor = XLColor.FromHtml("#D7DDE2");
                    }
                    if (dataEnd >= 5) ws.Range(4, 1, dataEnd, cols).SetAutoFilter();
                    ws.SheetView.FreezeRows(4);

                    // Explicit bounded widths: names visible, financial columns tidy.
                    for (int c = 0; c < cols; c++)
                    {
                        var col = ws.Column(c + 1);
                        if (Money(table.Columns[c])) col.Width = 24;
                        else if (table.Columns[c].ColumnName == "thoi_gian") col.Width = 20;
                        else if (table.Columns[c].ColumnName == "nam") col.Width = 14;
                        else
                        {
                            int longest = ColumnTitle(table.Columns[c].ColumnName).Length;
                            foreach (DataRow row in table.Rows.Cast<DataRow>().Take(300))
                            {
                                if (row[c] == DBNull.Value) continue;
                                longest = Math.Max(longest, (Convert.ToString(row[c], Vi) ?? "").Length);
                            }
                            col.Width = Math.Max(19, Math.Min(52, longest + 4));
                        }
                    }
                    ws.PageSetup.PageOrientation = cols >= 5 ? XLPageOrientation.Landscape : XLPageOrientation.Portrait;
                    ws.PageSetup.PaperSize = XLPaperSize.A4Paper;
                    ws.PageSetup.FitToPages(1, 0);
                    wb.SaveAs(temp);
                }
                File.Copy(temp, path, true);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }
    }
}
