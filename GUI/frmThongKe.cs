using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLKS.BUS;
using QLKS.Common;

namespace QLKS.GUI
{
    public class frmThongKe : Form
    {
        private readonly ThongKeBUS bus = new ThongKeBUS();
        private readonly ComboBox baoCao = new ComboBox();
        private readonly ComboBox doiTuong = new ComboBox();
        private readonly ComboBox phamVi = new ComboBox();
        private readonly ComboBox nhomKetQua = new ComboBox();
        private readonly NumericUpDown nam = new NumericUpDown();
        private readonly NumericUpDown thang = new NumericUpDown();
        private readonly NumericUpDown quy = new NumericUpDown();
        private readonly DateTimePicker tu = new DateTimePicker();
        private readonly DateTimePicker den = new DateTimePicker();
        private readonly DataGridView bang = new DataGridView();
        private readonly Label trangThai = new Label();
        private readonly Label ghiChu = new Label();
        private readonly Button xem = new Button { Text = "Xem thống kê", Width = 145, Height = 36 };
        private readonly Button xuat = new Button { Text = "Xuất Excel", Width = 132, Height = 36 };
        private readonly TableLayoutPanel boLoc = new TableLayoutPanel();
        private readonly FlowLayoutPanel hangChon = new FlowLayoutPanel();
        private readonly FlowLayoutPanel hangThoiGian = new FlowLayoutPanel();
        private DataTable ketQua;
        private bool dangTai;

        public frmThongKe()
        {
            TV4Style.Form(this);
            Text = "THỐNG KÊ KHO VÀ DOANH THU";
            MinimumSize = new Size(780, 540);
            SuspendLayout();

            var header = new Label {
                Text = "THỐNG KÊ KHO VÀ DOANH THU", Dock = DockStyle.Top,
                Height = 52, Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 35, 35), TextAlign = ContentAlignment.MiddleCenter
            };

            var panelLoc = new Panel { Dock = DockStyle.Top, Height = 165, BackColor = Color.White,
                Padding = new Padding(12, 4, 12, 4) };
            boLoc.Dock = DockStyle.Fill;
            boLoc.RowCount = 3;
            boLoc.ColumnCount = 1;
            boLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 59));
            boLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 59));
            boLoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            boLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            hangChon.Dock = DockStyle.Fill;
            hangChon.WrapContents = false;
            hangChon.AutoScroll = false;
            hangThoiGian.Dock = DockStyle.Fill;
            hangThoiGian.WrapContents = false;
            hangThoiGian.AutoScroll = false;

            baoCao.Items.AddRange(new object[] { "Tổng thu - Tổng chi - Lợi nhuận",
                "Bảng chéo doanh thu theo quý", "Thống kê theo đối tượng và thời gian",
                "Thống kê khách hàng và sản phẩm", "Thống kê nhân viên, sản phẩm và năm" });
            doiTuong.Items.AddRange(new object[] { "Nhân viên", "Khách hàng", "Sản phẩm" });
            phamVi.Items.AddRange(new object[] { "Khoảng ngày", "Tháng", "Quý", "Năm" });
            nhomKetQua.Items.AddRange(new object[] { "Ngày", "Tháng", "Quý", "Năm" });
            foreach (var c in new[] { baoCao, doiTuong, phamVi, nhomKetQua })
                c.DropDownStyle = ComboBoxStyle.DropDownList;
            nam.Minimum = 2000; nam.Maximum = 2098; nam.Value = DateTime.Today.Year;
            thang.Minimum = 1; thang.Maximum = 12; thang.Value = DateTime.Today.Month;
            quy.Minimum = 1; quy.Maximum = 4; quy.Value = (DateTime.Today.Month - 1) / 3 + 1;
            tu.Format = den.Format = DateTimePickerFormat.Short;
            tu.Value = new DateTime(DateTime.Today.Year, 1, 1);
            den.Value = DateTime.Today;

            // Mỗi trường nằm trong một khối riêng; thay đổi lựa chọn sẽ ẩn khối không liên quan.
            TaoTruong(hangChon, "Loại báo cáo", baoCao, 275);
            TaoTruong(hangChon, "Đối tượng", doiTuong, 155);
            TaoTruong(hangChon, "Lọc dữ liệu theo", phamVi, 170);
            TaoTruong(hangChon, "Nhóm kết quả theo", nhomKetQua, 170);
            TaoTruong(hangThoiGian, "Từ ngày", tu, 145);
            TaoTruong(hangThoiGian, "Đến ngày", den, 145);
            TaoTruong(hangThoiGian, "Năm", nam, 98);
            TaoTruong(hangThoiGian, "Tháng", thang, 95);
            TaoTruong(hangThoiGian, "Quý", quy, 95);
            ghiChu.Dock = DockStyle.Fill;
            ghiChu.ForeColor = Color.DimGray;
            ghiChu.TextAlign = ContentAlignment.MiddleLeft;
            ghiChu.AutoEllipsis = true;
            boLoc.Controls.Add(hangChon, 0, 0);
            boLoc.Controls.Add(hangThoiGian, 0, 1);
            boLoc.Controls.Add(ghiChu, 0, 2);
            panelLoc.Controls.Add(boLoc);

            var thanhTacVu = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46,
                Padding = new Padding(9, 3, 0, 3), WrapContents = false, BackColor = Color.White };
            TV4Style.Button(xem, true);
            TV4Style.Button(xuat);
            xuat.Enabled = false;
            thanhTacVu.Controls.AddRange(new Control[] { xem, xuat });

            var noiDung = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 4, 12, 9) };
            TV4Style.Grid(bang);
            // Bang trang den gian: khong to xanh dong duoc chon, khong co mau xen ke.
            bang.BorderStyle = BorderStyle.FixedSingle;
            bang.BackgroundColor = Color.White;
            bang.GridColor = Color.FromArgb(224, 224, 224);
            bang.DefaultCellStyle.BackColor = Color.White;
            bang.DefaultCellStyle.ForeColor = Color.Black;
            bang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 238, 238);
            bang.DefaultCellStyle.SelectionForeColor = Color.Black;
            bang.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            bang.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 238, 238);
            bang.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
            bang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            bang.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            bang.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(242, 242, 242);
            bang.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            bang.RowTemplate.Height = 28;
            bang.ColumnHeadersHeight = 32;
            bang.TabStop = false;
            bang.Dock = DockStyle.Fill;
            noiDung.Controls.Add(bang);
            trangThai.Dock = DockStyle.Bottom;
            trangThai.Height = 29;
            trangThai.TextAlign = ContentAlignment.MiddleLeft;
            trangThai.ForeColor = Color.DimGray;
            trangThai.Text = "Chọn báo cáo và nhấn Xem thống kê.";
            noiDung.Controls.Add(trangThai);
            Controls.Add(noiDung);
            Controls.Add(thanhTacVu);
            Controls.Add(panelLoc);
            Controls.Add(header);
            ResumeLayout(false);

            baoCao.SelectedIndexChanged += (s, e) => CapNhatBoLoc();
            phamVi.SelectedIndexChanged += (s, e) => CapNhatBoLoc();
            xem.Click += (s, e) => TaiBaoCao();
            xuat.Click += (s, e) => XuatExcel();
            doiTuong.SelectedIndexChanged += (s, e) => XoaKetQuaCu();
            nhomKetQua.SelectedIndexChanged += (s, e) => XoaKetQuaCu();
            nam.ValueChanged += (s, e) => XoaKetQuaCu();
            thang.ValueChanged += (s, e) => XoaKetQuaCu();
            quy.ValueChanged += (s, e) => XoaKetQuaCu();
            tu.ValueChanged += (s, e) => XoaKetQuaCu();
            den.ValueChanged += (s, e) => XoaKetQuaCu();
            baoCao.SelectedIndex = 0;
            doiTuong.SelectedIndex = 0;
            phamVi.SelectedIndex = 0;
            nhomKetQua.SelectedIndex = 1;
            CapNhatBoLoc();
        }

        private static void TaoTruong(FlowLayoutPanel panel, string ten, Control control, int width)
        {
            var box = new Panel { Name = "khung" + control.GetHashCode(), Width = width, Height = 54, Margin = new Padding(3, 0, 9, 0) };
            var label = new Label { Text = ten, Dock = DockStyle.Top, Height = 21, ForeColor = Color.FromArgb(55, 55, 55) };
            control.Dock = DockStyle.Top;
            control.Height = 27;
            box.Controls.Add(control);
            box.Controls.Add(label);
            panel.Controls.Add(box);
        }

        private static void Hien(Control control, bool hien)
        {
            if (control.Parent != null) control.Parent.Visible = hien;
        }

        private void CapNhatBoLoc()
        {
            bool bangQuy = baoCao.SelectedIndex == 1;
            bool theoDoiTuong = baoCao.SelectedIndex == 2;
            Hien(doiTuong, bangQuy || theoDoiTuong);
            Hien(phamVi, !bangQuy);
            Hien(nhomKetQua, theoDoiTuong);
            string loc = phamVi.Text;
            Hien(tu, !bangQuy && loc == "Khoảng ngày");
            Hien(den, !bangQuy && loc == "Khoảng ngày");
            Hien(nam, bangQuy || loc != "Khoảng ngày");
            Hien(thang, !bangQuy && loc == "Tháng");
            Hien(quy, !bangQuy && loc == "Quý");
            ghiChu.Text = bangQuy
                ? "Bảng chéo Q1–Q4 của năm đã chọn, có tổng cộng từng hàng và cột."
                : theoDoiTuong
                    ? "Lọc dữ liệu để chọn hóa đơn, sau đó nhóm kết quả theo ngày/tháng/quý/năm."
                    : "Tổng thu: hóa đơn; tổng chi: phiếu nhập; doanh thu sản phẩm: chi tiết phụ thu.";
            // Kết quả của lựa chọn trước không còn phù hợp với bộ lọc mới.
            XoaKetQuaCu();
        }

        private void XoaKetQuaCu()
        {
            ketQua = null;
            bang.DataSource = null;
            xuat.Enabled = false;
            trangThai.Text = "Nhấn Xem thống kê để cập nhật kết quả.";
        }

        private void TaiBaoCao()
        {
            if (dangTai) return;
            try
            {
                dangTai = true;
                xem.Enabled = false;
                Cursor = Cursors.WaitCursor;
                string loc = baoCao.SelectedIndex == 1 ? "Năm" : phamVi.Text;
                string nhom = baoCao.SelectedIndex == 2 ? nhomKetQua.Text : "Ngày";
                DataTable duLieu = bus.BaoCao(baoCao.Text, doiTuong.Text, nhom,
                    tu.Value, den.Value, (int)nam.Value, (int)thang.Value, (int)quy.Value, loc);
                ketQua = duLieu;
                bang.DataSource = ketQua;
                foreach (DataGridViewColumn c in bang.Columns)
                {
                    c.HeaderText = c.Name switch {
                        "doi_tuong" => "Đối tượng", "tong_cong" => "Tổng cộng",
                        "chi_tieu" => "Chỉ tiêu", "so_tien" => "Số tiền (đ)",
                        "thoi_gian" => "Thời gian", "tong_tien" => "Tổng tiền (đ)",
                        "khach_hang" => "Khách hàng", "nhan_vien" => "Nhân viên",
                        "san_pham" => "Sản phẩm", "nam" => "Năm", _ => c.Name };
                    if (c.Name == "Q1" || c.Name == "Q2" || c.Name == "Q3" || c.Name == "Q4" ||
                        c.Name == "tong_cong" || c.Name == "tong_tien" || c.Name == "so_tien")
                    {
                        c.DefaultCellStyle.Format = "N0";
                        c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
                if (baoCao.SelectedIndex == 1 && bang.Rows.Count > 0)
                {
                    var dongTong = bang.Rows[bang.Rows.Count - 1];
                    dongTong.DefaultCellStyle.BackColor = Color.FromArgb(239, 239, 239);
                    dongTong.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 239, 239);
                    dongTong.DefaultCellStyle.SelectionForeColor = Color.Black;
                    dongTong.DefaultCellStyle.Font = new Font(bang.Font, FontStyle.Bold);
                }
                // Khong tu dong danh dau dong dau bang mau xanh.
                bang.ClearSelection();
                bang.CurrentCell = null;
                xuat.Enabled = ketQua.Rows.Count > 0;
                trangThai.Text = ketQua.Rows.Count == 0 ? "Không có dữ liệu trong phạm vi này."
                    : "Đã tải " + ketQua.Rows.Count + " dòng. Đơn vị tiền: đồng Việt Nam.";
            }
            catch (Exception ex)
            {
                ketQua = null;
                bang.DataSource = null;
                xuat.Enabled = false;
                trangThai.Text = "Không thể tải báo cáo.";
                MessageBox.Show(ex.Message, "Lỗi thống kê", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { dangTai = false; xem.Enabled = true; Cursor = Cursors.Default; }
        }

        private void XuatExcel()
        {
            if (ketQua == null || ketQua.Rows.Count == 0) return;
            using (var dlg = new SaveFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx", FileName = "ThongKe.xlsx" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    ExcelHelper.Xuat(dlg.FileName, ketQua, "ThongKe");
                    MessageBox.Show("Đã xuất Excel thành công.", "Thống kê", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }
    }
}
