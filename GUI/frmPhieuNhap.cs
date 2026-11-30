using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using QLKS.BUS;
using QLKS.DTO;
using QLKS.Common;

namespace QLKS.GUI
{
    public class frmPhieuNhap : Form
    {
        private readonly PhieuNhapBUS bus = new PhieuNhapBUS();
        private readonly ListView danhSach = new ListView();
        private readonly ListView daLuu = new ListView();
        private readonly ListView dangLap = new ListView();
        private readonly ComboBox cboNCC = new ComboBox();
        private readonly ComboBox cboNV = new ComboBox();
        private readonly ComboBox cboSP = new ComboBox();
        private readonly NumericUpDown soLuong = new NumericUpDown();
        private readonly NumericUpDown donGia = new NumericUpDown();
        private readonly TextBox maPhieu = new TextBox();
        private readonly Label tongTien = new Label();
        private readonly Label trangThai = new Label();
        private readonly DateTimePicker ngayNhap = new DateTimePicker();
        private readonly List<ChiTietPhieuNhap> chiTiet = new List<ChiTietPhieuNhap>();
        private readonly Button luuPhieu = new Button { Text = "Lưu phiếu", Width = 122, Height = 35 };
        private bool dangLuu;
        private TableLayoutPanel khungChinh;
        private Panel vungCuon;
        // Chi mot thanh cuon DOC cua toan Form. ListView va nhom nut KHONG tu cuon.
        private readonly int[] chieuCaoHang = { 51, 245, 158, 165, 150, 175, 35 };
        private const int SoPhieuMotTrang = 6;
        private DataTable nguonDanhSach;
        private int trangDanhSach = 0;
        private Button nutTruoc, nutSau, nutDiDenTrang;
        private NumericUpDown soTrangCanDen;
        private Label thongTinTrang;
        private FlowLayoutPanel thanhPhanTrang;

        // Giao diện theo luồng Phiếu đặt phòng: danh sách phiếu -> thông tin phiếu
        // -> chi tiết phiếu đã lưu -> lập chi tiết mới. Không dùng SplitContainer,
        // nên không có lỗi SplitterDistance khi mở Form hoặc thay đổi DPI.
        public frmPhieuNhap()
        {
            TV4Style.Form(this);
            Text = "QUẢN LÝ PHIẾU NHẬP HÀNG";
            MinimumSize = new Size(760, 570);
            Padding = new Padding(0);

            maPhieu.ReadOnly = true;
            maPhieu.BackColor = Color.FromArgb(248, 249, 251);
            cboNCC.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNV.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSP.DropDownStyle = ComboBoxStyle.DropDownList;
            ngayNhap.Format = DateTimePickerFormat.Custom;
            ngayNhap.CustomFormat = "dd/MM/yyyy";
            soLuong.Minimum = 1;
            soLuong.Maximum = 1000000;
            soLuong.Value = 1;
            donGia.Minimum = 0;
            donGia.Maximum = 999999999999m;
            donGia.DecimalPlaces = 0;
            donGia.ThousandsSeparator = true;

            // Panel cuộn chỉ dùng khi màn hình thấp; nội dung vẫn co giãn theo chiều ngang.
            vungCuon = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };
            khungChinh = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = chieuCaoHang.Length,
                BackColor = Color.White,
                Padding = new Padding(14, 0, 14, 8),
                Margin = Padding.Empty
            };
            khungChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (int h in chieuCaoHang)
                khungChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
            khungChinh.Height = chieuCaoHang.Sum() + khungChinh.Padding.Vertical;
            var khung = khungChinh;

            var tieuDe = new Label
            {
                Text = "QUẢN LÝ PHIẾU NHẬP HÀNG", Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TV4Style.Navy, TextAlign = ContentAlignment.MiddleLeft
            };
            khung.Controls.Add(tieuDe, 0, 0);

            // 1. Bảng chính ở trên giống luồng Phiếu đặt phòng của nhóm.
            var ds = TaoDanhSachCoThuGon();
            khung.Controls.Add(ds, 0, 1);

            // 2. Thông tin 1 phiếu và nút thao tác.
            var thongTin = TaoKhung("THÔNG TIN PHIẾU NHẬP");
            var bangThongTin = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Padding = new Padding(8, 4, 8, 4)
            };
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var hangThongTin = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
            hangThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            foreach (float w in new float[] { 14, 34, 30, 22 })
                hangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, w));
            hangThongTin.Controls.Add(TaoO("Mã phiếu", maPhieu), 0, 0);
            hangThongTin.Controls.Add(TaoO("Nhà cung cấp", cboNCC), 1, 0);
            hangThongTin.Controls.Add(TaoO("Nhân viên", cboNV), 2, 0);
            hangThongTin.Controls.Add(TaoO("Ngày nhập", ngayNhap), 3, 0);
            bangThongTin.Controls.Add(hangThongTin, 0, 0);
            var tacVu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, WrapContents = false, AutoScroll = false,
                FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 3, 0, 0)
            };
            var moi = TaoNut("Phiếu mới", 111);
            luuPhieu.Width = 128;
            luuPhieu.Height = 34;
            TV4Style.Button(luuPhieu, true); // Chỉ nút Lưu phiếu giữ màu xanh.
            tongTien.AutoSize = true;
            tongTien.Margin = new Padding(28, 10, 0, 0);
            tongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            tongTien.ForeColor = TV4Style.Navy;
            tacVu.Controls.AddRange(new Control[] { moi, luuPhieu, tongTien });
            bangThongTin.Controls.Add(tacVu, 0, 1);
            thongTin.Controls.Add(bangThongTin);
            bangThongTin.BringToFront();
            khung.Controls.Add(thongTin, 0, 2);

            // 3. Bảng phụ: chọn 1 dòng phiếu ở trên -> hiện n dòng chi tiết.
            khung.Controls.Add(TaoNhom("CHI TIẾT PHIẾU ĐÃ CHỌN (CHỈ XEM)", daLuu,
                "Mã SP", "Tên sản phẩm", "Số lượng", "Đơn giá nhập", "Thành tiền"), 0, 3);

            // 4. Nhập chi tiết phiếu mới, chia thành hai hàng tránh nút tràn ngang.
            var khuNhap = TaoKhung("THÊM SẢN PHẨM VÀO PHIẾU ĐANG LẬP");
            var bangNhap = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Padding = new Padding(8, 0, 8, 2)
            };
            bangNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bangNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            bangNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var hangNhap = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            hangNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            hangNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53));
            hangNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19));
            hangNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
            hangNhap.Controls.Add(TaoO("Sản phẩm", cboSP), 0, 0);
            hangNhap.Controls.Add(TaoO("Số lượng nhập", soLuong), 1, 0);
            hangNhap.Controls.Add(TaoO("Đơn giá nhập (đ)", donGia), 2, 0);
            bangNhap.Controls.Add(hangNhap, 0, 0);
            var hangNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, WrapContents = false, AutoScroll = false,
                FlowDirection = FlowDirection.LeftToRight, Padding = Padding.Empty
            };
            var chonSP = TaoNut("Chọn sản phẩm ...", 143);
            var them = TaoNut("Thêm chi tiết", 120);
            var sua = TaoNut("Cập nhật dòng", 123);
            var xoa = TaoNut("Xóa dòng", 96);
            hangNut.Controls.AddRange(new Control[] { chonSP, them, sua, xoa });
            bangNhap.Controls.Add(hangNut, 0, 1);
            khuNhap.Controls.Add(bangNhap);
            bangNhap.BringToFront();
            khung.Controls.Add(khuNhap, 0, 4);

            // 5. Chi tiết chưa lưu, tách biệt hẳn dữ liệu đã lưu.
            khung.Controls.Add(TaoNhom("CHI TIẾT PHIẾU ĐANG LẬP (CHƯA LƯU)", dangLap,
                "Mã SP", "Tên sản phẩm", "Số lượng", "Đơn giá nhập", "Thành tiền"), 0, 5);

            trangThai.Text = "Chọn phiếu để xem chi tiết. Chỉ lưu phiếu mới mới tăng số lượng tồn.";
            trangThai.Dock = DockStyle.Fill;
            trangThai.ForeColor = Color.DimGray;
            trangThai.TextAlign = ContentAlignment.MiddleLeft;
            trangThai.AutoEllipsis = true;
            khung.Controls.Add(trangThai, 0, 6);
            vungCuon.Controls.Add(khung);
            Controls.Add(vungCuon);
            // Cuon toan man hinh. Khung rong theo vung nhin, khong sinh cuon ngang.
            vungCuon.ClientSizeChanged += (s, e) => CanChieuRong();
            Shown += (s, e) =>
            {
                CanChieuRong();
                CapNhatChieuCaoBang();
                vungCuon.AutoScrollPosition = Point.Empty;
            };

            // Cột số tiền căn phải, và tự co theo chiều rộng của bảng.
            foreach (var lv in new[] { danhSach, daLuu, dangLap })
            {
                lv.Resize += (s, e) => CanCot(lv);
                lv.HandleCreated += (s, e) => CanCot(lv);
            }
            moi.Click += (s, e) => TaoMoi();
            luuPhieu.Click += (s, e) => Luu();
            chonSP.Click += (s, e) => ChonSanPham();
            them.Click += (s, e) => ThemChiTiet();
            sua.Click += (s, e) => SuaChiTiet();
            xoa.Click += (s, e) => XoaChiTiet();
            danhSach.SelectedIndexChanged += (s, e) => XemChiTietDaLuu();
            daLuu.SelectedIndexChanged += (s, e) => ChonChiTietDaLuu();
            dangLap.SelectedIndexChanged += (s, e) => ChonChiTietDangLap();
            Load += (s, e) => Tai();
        }

        private void CanChieuRong()
        {
            if (khungChinh == null || vungCuon == null || khungChinh.IsDisposed) return;
            // Tru chieu rong thanh cuon DOC ngoai cung de khong phat sinh thanh ngang.
            int rong = Math.Max(600, vungCuon.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2);
            if (khungChinh.Width != rong) khungChinh.Width = rong;
        }

        private void CapNhatChieuCaoBang()
        {
            if (khungChinh == null || khungChinh.IsDisposed) return;
            // Hien het cac dong, ke ca khi co nhieu phieu. Cuon CHI o Panel ngoai.
            // 28px tieu de nhom + 26px tieu de cot + ~22px / dong + khoang dem.
            // Danh sách phiếu phân trang cố định, không tăng theo 1.320 phiếu.
            // Danh sách luôn hiển thị 6 dòng/trang, không cần thu gọn.
            int caoDanhSach = 245;
            if (chieuCaoHang[1] != caoDanhSach)
            {
                chieuCaoHang[1] = caoDanhSach;
                khungChinh.RowStyles[1].Height = caoDanhSach;
            }
            CapNhatHang(3, daLuu.Items.Count, 165);
            CapNhatHang(5, dangLap.Items.Count, 175);
            khungChinh.Height = chieuCaoHang.Sum() + khungChinh.Padding.Vertical;
            CanChieuRong();
        }

        private void CapNhatHang(int hang, int soDong, int minHeight)
        {
            int cao = Math.Max(minHeight, 65 + soDong * 25);
            if (chieuCaoHang[hang] == cao) return;
            chieuCaoHang[hang] = cao;
            khungChinh.RowStyles[hang].Height = cao;
        }

        private static Button TaoNut(string text, int width)
        {
            var b = new Button { Text = text, Width = width, Height = 34, Margin = new Padding(3, 0, 7, 0) };
            TV4Style.Button(b);
            return b;
        }

        private static Panel TaoO(string nhan, Control control)
        {
            var p = new Panel { Dock = DockStyle.Fill, Margin = new Padding(3, 0, 8, 0) };
            var l = new Label
            {
                Text = nhan, Dock = DockStyle.Top, Height = 22,
                Font = new Font("Segoe UI", 9F), ForeColor = TV4Style.Navy
            };
            // Top label 22px, input 28px; khong phu len nhau do thu tu Dock.
            control.Dock = DockStyle.None;
            control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            p.Controls.Add(l);
            p.Controls.Add(control);
            p.Resize += (s, e) =>
            {
                control.SetBounds(0, 24, Math.Max(30, p.ClientSize.Width), 28);
            };
            return p;
        }

        private static Panel TaoKhung(string title)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 2, 0, 6) };
            p.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 25,
                Padding = new Padding(8, 3, 0, 0), BackColor = TV4Style.Pale,
                ForeColor = TV4Style.Navy, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });
            return p;
        }

        private static Panel TaoNhom(string title, ListView lv, params string[] cols)
        {
            var p = TaoKhung(title);
            TV4Style.List(lv);
            lv.Scrollable = false; // chi cuon ben ngoai Form
            Cot(lv, cols);
            lv.Dock = DockStyle.Fill;
            p.Controls.Add(lv);
            p.Controls[1].BringToFront();
            return p;
        }

        private static void CanCot(ListView lv)
        {
            if (lv.IsDisposed || lv.Columns.Count == 0 || lv.ClientSize.Width < 200) return;
            int usable = Math.Max(220, lv.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 5);
            int[] weights = lv.Columns.Count == 4 ? new[] { 14, 40, 19, 27 } :
                new[] { 14, 34, 17, 17, 18 };
            int filled = 0;
            for (int i = 0; i < lv.Columns.Count - 1; i++)
            {
                int w = Math.Max(50, (usable * weights[i]) / 100);
                if (lv.Columns[i].Width != w) lv.Columns[i].Width = w;
                filled += w;
            }
            lv.Columns[lv.Columns.Count - 1].Width = Math.Max(70, usable - filled);
        }

        private static void Cot(ListView lv, params string[] cot)
        {
            foreach (string c in cot)
            {
                var column = lv.Columns.Add(c, 120);
                if (c.Contains("tiền", StringComparison.OrdinalIgnoreCase) ||
                    c.Contains("giá", StringComparison.OrdinalIgnoreCase) ||
                    c.Contains("lượng", StringComparison.OrdinalIgnoreCase))
                    column.TextAlign = HorizontalAlignment.Right;
            }
        }

        private static void Bind(ComboBox c, DataTable dt, string display, string value)
        {
            c.DisplayMember = display; c.ValueMember = value; c.DataSource = dt;
        }

        private void Tai()
        {
            try
            {
                Bind(cboNCC, bus.NCC(), "ten_ncc", "ma_ncc");
                Bind(cboNV, bus.NhanVien(), "ho_ten", "ma_nv");
                Bind(cboSP, bus.SanPham(), "ten_sp", "ma_sp");
                TaoMoi(false);
                TaiDanhSach();
            }
            catch (Exception ex) { Bao(ex.Message); }
        }

        // Giữ danh sách ngắn (6 phiếu/trang) để không chiếm hết màn hình.
        // Không phát sinh thanh cuộn bên trong; vẫn xem được mọi phiếu bằng Trước/Sau.
        private Panel TaoDanhSachCoThuGon()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 2, 0, 6) };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1,
                RowCount = 3, Margin = Padding.Empty, Padding = Padding.Empty };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 31));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            var title = new Panel { Dock = DockStyle.Fill, BackColor = TV4Style.Pale };
            var nhan = new Label { Text = "DANH SÁCH PHIẾU NHẬP", Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(9, 0, 0, 0),
                ForeColor = TV4Style.Navy, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            // Chuyển trực tiếp đến trang bất kỳ mà không phải nhấn Sau nhiều lần.
            var khungChuyenTrang = new FlowLayoutPanel
            {
                Dock = DockStyle.Right, Width = 228, Height = 30,
                WrapContents = false, AutoScroll = false,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 2, 2, 0)
            };
            var nhanTrang = new Label
            {
                Text = "Trang", AutoSize = true, Height = 26,
                TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(1, 5, 5, 0)
            };
            soTrangCanDen = new NumericUpDown
            {
                Minimum = 1, Maximum = 1, Value = 1,
                Width = 65, Height = 26,
                TextAlign = HorizontalAlignment.Center,
                Margin = new Padding(0, 1, 5, 0)
            };
            nutDiDenTrang = TaoNut("Đi đến", 78);
            nutDiDenTrang.Height = 26;
            nutDiDenTrang.Margin = new Padding(0);
            khungChuyenTrang.Controls.AddRange(new Control[] { nhanTrang, soTrangCanDen, nutDiDenTrang });
            title.Controls.Add(nhan);
            title.Controls.Add(khungChuyenTrang);
            layout.Controls.Add(title, 0, 0);

            TV4Style.List(danhSach);
            danhSach.Scrollable = false;
            Cot(danhSach, "Mã phiếu", "Nhà cung cấp", "Nhân viên", "Ngày nhập", "Tổng tiền");
            danhSach.Dock = DockStyle.Fill;
            danhSach.Margin = Padding.Empty;
            layout.Controls.Add(danhSach, 0, 1);

            thanhPhanTrang = new FlowLayoutPanel { Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight, WrapContents = false,
                AutoScroll = false, Padding = new Padding(5, 3, 0, 0) };
            nutTruoc = TaoNut("◀ Trước", 91);
            nutSau = TaoNut("Sau ▶", 91);
            thongTinTrang = new Label { AutoSize = true, Margin = new Padding(12, 8, 0, 0),
                ForeColor = Color.DimGray };
            thanhPhanTrang.Controls.AddRange(new Control[] { nutTruoc, nutSau, thongTinTrang });
            layout.Controls.Add(thanhPhanTrang, 0, 2);
            panel.Controls.Add(layout);

            nutDiDenTrang.Click += (s, e) => ChuyenDenTrang();
            soTrangCanDen.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    ChuyenDenTrang();
                }
            };
            nutTruoc.Click += (s, e) => { if (trangDanhSach > 0) { trangDanhSach--; HienThiTrangDanhSach(); } };
            nutSau.Click += (s, e) =>
            {
                if (nguonDanhSach == null) return;
                if ((trangDanhSach + 1) * SoPhieuMotTrang < nguonDanhSach.Rows.Count)
                { trangDanhSach++; HienThiTrangDanhSach(); }
            };
            return panel;
        }

        private void ChuyenDenTrang()
        {
            // NumericUpDown đã tự chặn trang < 1 và > số trang hiện có.
            trangDanhSach = Decimal.ToInt32(soTrangCanDen.Value) - 1;
            HienThiTrangDanhSach();
        }

        private void TaiDanhSach()
        {
            nguonDanhSach = bus.LayDanhSach();
            trangDanhSach = 0;
            HienThiTrangDanhSach();
            CapNhatChieuCaoBang();
        }

        private void HienThiTrangDanhSach()
        {
            danhSach.BeginUpdate();
            try
            {
                danhSach.Items.Clear();
                int tong = nguonDanhSach == null ? 0 : nguonDanhSach.Rows.Count;
                int soTrang = Math.Max(1, (tong + SoPhieuMotTrang - 1) / SoPhieuMotTrang);
                trangDanhSach = Math.Max(0, Math.Min(trangDanhSach, soTrang - 1));
                soTrangCanDen.Maximum = soTrang;
                soTrangCanDen.Value = trangDanhSach + 1;
                int batDau = trangDanhSach * SoPhieuMotTrang;
                for (int i = batDau; i < Math.Min(tong, batDau + SoPhieuMotTrang); i++)
                {
                    DataRow row = nguonDanhSach.Rows[i];
                    var item = new ListViewItem(new[] {
                        Convert.ToString(row["ma_phieu_nhap"]), Convert.ToString(row["ten_ncc"]),
                        Convert.ToString(row["ho_ten"]), Convert.ToDateTime(row["ngay_nhap"]).ToString("dd/MM/yyyy"),
                        Convert.ToDecimal(row["tong_tien_nhap"]).ToString("N0") });
                    item.Tag = Convert.ToString(row["ma_phieu_nhap"]);
                    danhSach.Items.Add(item);
                }
                thongTinTrang.Text = "Trang " + (trangDanhSach + 1) + "/" + soTrang +
                    "  •  " + tong.ToString("N0") + " phiếu";
                nutTruoc.Enabled = trangDanhSach > 0;
                nutSau.Enabled = trangDanhSach < soTrang - 1;
            }
            finally { danhSach.EndUpdate(); }
        }

        private void TaoMoi(bool xacNhan = true)
        {
            if (xacNhan && chiTiet.Count > 0 && MessageBox.Show("Bỏ các chi tiết phiếu chưa lưu?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                maPhieu.Text = bus.SinhMa();
                ngayNhap.Value = DateTime.Now;
                chiTiet.Clear();
                HienThiDangLap();
                trangThai.Text = "Đang lập phiếu " + maPhieu.Text + ".";
            }
            catch (Exception ex) { Bao(ex.Message); }
        }

        private void XemChiTietDaLuu()
        {
            if (danhSach.SelectedItems.Count == 0) return;
            try
            {
                daLuu.Items.Clear();
                foreach (DataRow r in bus.ChiTiet(Convert.ToString(danhSach.SelectedItems[0].Tag)).Rows)
                {
                    var item = new ListViewItem(new[] { Convert.ToString(r["ma_sp"]),
                        Convert.ToString(r["ten_sp"]), Convert.ToString(r["so_luong_nhap"]),
                        Convert.ToDecimal(r["don_gia_nhap"]).ToString("N0"),
                        Convert.ToDecimal(r["thanh_tien"]).ToString("N0") });
                    item.Tag = r;
                    daLuu.Items.Add(item);
                }
                CapNhatChieuCaoBang();
            }
            catch (Exception ex) { Bao(ex.Message); }
        }

        private void ChonChiTietDaLuu()
        {
            if (daLuu.SelectedItems.Count == 0) return;
            DataRow r = daLuu.SelectedItems[0].Tag as DataRow;
            if (r == null) return;
            cboSP.SelectedValue = Convert.ToString(r["ma_sp"]);
            soLuong.Value = Math.Min(soLuong.Maximum, Convert.ToDecimal(r["so_luong_nhap"]));
            donGia.Value = Math.Min(donGia.Maximum, Convert.ToDecimal(r["don_gia_nhap"]));
            trangThai.Text = "Đang xem dòng đã lưu, không thể sửa phiếu cũ. Dùng Phiếu mới để nhập tiếp.";
        }

        private void ChonChiTietDangLap()
        {
            if (dangLap.SelectedItems.Count == 0) return;
            var item = dangLap.SelectedItems[0].Tag as ChiTietPhieuNhap;
            if (item == null) return;
            cboSP.SelectedValue = item.MaSP;
            soLuong.Value = Math.Min(soLuong.Maximum, item.SoLuongNhap);
            donGia.Value = Math.Min(donGia.Maximum, item.DonGiaNhap);
        }

        private void ChonSanPham()
        {
            try
            {
                var sanPham = new SanPhamBUS();
                var selected = frmChon.Chon<SanPham>("Chọn sản phẩm", sanPham.DanhSach,
                    new CotHienThi("Mã SP", "MaSP", 110),
                    new CotHienThi("Tên sản phẩm", "TenSP", 260),
                    new CotHienThi("Tồn kho", "SoLuongTon", 100));
                if (selected != null) cboSP.SelectedValue = selected.MaSP;
            }
            catch (Exception ex) { Bao(ex.Message); }
        }

        private void ThemChiTiet()
        {
            if (cboSP.SelectedValue == null) { Bao("Hãy chọn sản phẩm."); return; }
            string id = Convert.ToString(cboSP.SelectedValue);
            if (chiTiet.Any(c => string.Equals(c.MaSP, id, StringComparison.OrdinalIgnoreCase)))
            { Bao("Sản phẩm đã có trong phiếu; hãy chọn dòng và bấm Cập nhật dòng."); return; }
            chiTiet.Add(new ChiTietPhieuNhap { MaSP = id, SoLuongNhap = (int)soLuong.Value, DonGiaNhap = donGia.Value });
            HienThiDangLap();
        }

        private void SuaChiTiet()
        {
            if (dangLap.SelectedItems.Count == 0) { Bao("Chọn dòng đang lập cần cập nhật."); return; }
            var item = dangLap.SelectedItems[0].Tag as ChiTietPhieuNhap;
            if (item == null || cboSP.SelectedValue == null) return;
            string id = Convert.ToString(cboSP.SelectedValue);
            if (chiTiet.Any(c => c != item && string.Equals(c.MaSP, id, StringComparison.OrdinalIgnoreCase)))
            { Bao("Sản phẩm mới đã có trong phiếu."); return; }
            item.MaSP = id;
            item.SoLuongNhap = (int)soLuong.Value;
            item.DonGiaNhap = donGia.Value;
            HienThiDangLap();
        }

        private void XoaChiTiet()
        {
            if (dangLap.SelectedItems.Count == 0) { Bao("Chọn dòng chưa lưu để xóa."); return; }
            var item = dangLap.SelectedItems[0].Tag as ChiTietPhieuNhap;
            if (item != null) chiTiet.Remove(item);
            HienThiDangLap();
        }

        private string LayTenSanPham(string ma)
        {
            if (cboSP.DataSource is DataTable dt)
                foreach (DataRow r in dt.Rows)
                    if (string.Equals(Convert.ToString(r["ma_sp"]), ma, StringComparison.OrdinalIgnoreCase))
                        return Convert.ToString(r["ten_sp"]);
            return ma;
        }

        private void HienThiDangLap()
        {
            dangLap.Items.Clear();
            decimal total = 0;
            foreach (var c in chiTiet)
            {
                total += c.ThanhTien;
                var item = new ListViewItem(new[] { c.MaSP, LayTenSanPham(c.MaSP), c.SoLuongNhap.ToString(),
                    c.DonGiaNhap.ToString("N0"), c.ThanhTien.ToString("N0") });
                item.Tag = c;
                dangLap.Items.Add(item);
            }
            tongTien.Text = "Tổng tiền nhập: " + total.ToString("N0") + " đ";
            CapNhatChieuCaoBang();
        }

        private void Luu()
        {
            if (dangLuu) return;
            if (cboNCC.SelectedValue == null || cboNV.SelectedValue == null)
            { Bao("Chọn nhà cung cấp và nhân viên."); return; }
            if (chiTiet.Count == 0) { Bao("Cần thêm ít nhất một dòng chi tiết."); return; }
            var phieu = new PhieuNhap { MaPhieuNhap = maPhieu.Text,
                MaNCC = Convert.ToString(cboNCC.SelectedValue), MaNV = Convert.ToString(cboNV.SelectedValue),
                NgayNhap = ngayNhap.Value, ChiTiet = chiTiet.ToList() };
            if (MessageBox.Show("Lưu " + phieu.MaPhieuNhap + " và tăng tồn kho một lần?",
                "Xác nhận nhập hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                dangLuu = true;
                luuPhieu.Enabled = false;
                if (!bus.Them(phieu, out string loi)) { Bao(loi); return; }
                MessageBox.Show("Đã lưu phiếu, chi tiết và tăng tồn kho thành công.", "Phiếu nhập",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Tai();
            }
            catch (Exception ex) { Bao(ex.Message); }
            finally { dangLuu = false; luuPhieu.Enabled = true; }
        }

        private static void Bao(string text) => MessageBox.Show(text, "Phiếu nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
