using QLKS.BUS;
using QLKS.Common;
using QLKS.DTO;
using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLKS.GUI
{
    public class frmHoaDon : Form
    {
        private readonly HoaDonBUS bus = new HoaDonBUS();
        private readonly TabControl tabs = new TabControl { Dock = DockStyle.Fill };
        private readonly ListView lichSu = DanhSach();
        private readonly ListView phong = DanhSach(), dichVu = DanhSach(), phuThu = DanhSach();

        private readonly ListView lsPhong = DanhSach(), lsDichVu = DanhSach(), lsPhuThu = DanhSach();
        private readonly Label thongTinHD = new Label
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(4, 6, 4, 6),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Text = "Chọn một hóa đơn ở bảng trên để xem chi tiết."
        };
        private readonly TextBox phieu = new TextBox { ReadOnly = true, Width = 220 };
        private readonly TextBox nv = new TextBox { ReadOnly = true, Width = 200 };
        private readonly TextBox km = new TextBox { ReadOnly = true, Width = 200, Text = "Không áp dụng" };
        private readonly DateTimePicker ngay = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm:ss", Width = 190 };
        private readonly Label tong = new Label { Dock = DockStyle.Fill, AutoSize = false, Padding = new Padding(8), BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
        private readonly Button thanhToan = new Button { Text = "Thanh toán", AutoSize = true, Height = 36 };
        private readonly Button xoaDichVu = new Button { Text = "Xóa dịch vụ đã chọn", AutoSize = true, Height = 34, Visible = false };
        private readonly Button xoaPhuThu = new Button { Text = "Xóa phụ thu đã chọn", AutoSize = true, Height = 34, Visible = false };
        private readonly TextBox ghiChu = new TextBox { Width = 200, MaxLength = 255, PlaceholderText = "Ghi chú phụ thu" };
        private HoaDon nhap = new HoaDon(), daXem;
        private readonly CotHienThi[] cotPhong = { new CotHienThi("Phòng", "MaPhong", 85), new CotHienThi("Tên phòng", "TenPhong", 150),
            new CotHienThi("Đơn giá", "GiaPhong", 120), new CotHienThi("Ngày", "SoNgayO", 65), new CotHienThi("Giờ", "SoGioO", 65), new CotHienThi("Thành tiền", "ThanhTien", 140) };
        private readonly CotHienThi[] cotDV = { new CotHienThi("Phòng", "MaPhong", 85), new CotHienThi("Dịch vụ", "TenDV", 180),
            new CotHienThi("Số lượng", "SoLuongSuDung", 85), new CotHienThi("Đơn giá", "DonGiaSuDung", 120), new CotHienThi("Thành tiền", "ThanhTien", 140) };
        private readonly CotHienThi[] cotPT = { new CotHienThi("Phòng", "MaPhong", 85), new CotHienThi("Phụ thu", "TenPhuThu", 180),
            new CotHienThi("Số lượng", "SoLuong", 85), new CotHienThi("Đơn giá", "DonGia", 120), new CotHienThi("Thành tiền", "ThanhTien", 140), new CotHienThi("Ghi chú", "GhiChu", 180) };
        private readonly CotHienThi[] cotHD = { new CotHienThi("Hóa đơn", "MaHoaDon", 100), new CotHienThi("Phiếu đặt", "MaPhieu", 100),
            new CotHienThi("Khách hàng", "TenKH", 190), new CotHienThi("Thanh toán lúc", "NgayThanhToan", 160), new CotHienThi("Tổng hóa đơn", "TongTienHoaDon", 150),
            new CotHienThi("Đã cọc", "TienDaCoc", 120), new CotHienThi("Tiền thu", "TienThu", 120), new CotHienThi("Tiền hoàn", "TienHoan", 120), new CotHienThi("Trạng thái", "TrangThaiThanhToan", 150) };

        public frmHoaDon()
        {
            Text = "Hóa đơn và thanh toán"; Font = new Font("Segoe UI", 10); Size = new Size(1100, 650);
            var lap = new TabPage("Lập hóa đơn / checkout"); var xem = new TabPage("Hóa đơn đã thanh toán");
            tabs.TabPages.AddRange(new[] { lap, xem }); Controls.Add(tabs);
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(8) };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 5; i++) root.RowStyles.Add(new RowStyle(i == 2 ? SizeType.Percent : i == 4 ? SizeType.Absolute : SizeType.AutoSize, i == 2 ? 100 : i == 4 ? 60 : 0));
            lap.Controls.Add(root);
            var bar = Hang(); bar.Controls.Add(phieu); Nut(bar, "Chọn phiếu...", ChonPhieu); bar.Controls.Add(nv); bar.Controls.Add(ngay);
            root.Controls.Add(bar, 0, 0);
            var khuyenMai = Hang(); khuyenMai.Controls.Add(km); Nut(khuyenMai, "Khuyến mãi...", ChonKM); Nut(khuyenMai, "Bỏ khuyến mãi", () => { nhap.MaKM = null; km.Text = "Không áp dụng"; TinhTuDong(); });
            khuyenMai.Controls.Add(ghiChu);
            Nut(khuyenMai, "Thêm dịch vụ...", ThemDV); Nut(khuyenMai, "Thêm phụ thu...", ThemPT); root.Controls.Add(khuyenMai, 0, 1);
            var chiTiet = new TabControl { Dock = DockStyle.Fill };
            foreach (var pair in new[] { ("Phòng", phong), ("Dịch vụ", dichVu), ("Phụ thu", phuThu) })
            { var page = new TabPage(pair.Item1); page.Controls.Add(pair.Item2); chiTiet.TabPages.Add(page); }
            root.Controls.Add(chiTiet, 0, 2);
            var actions = Hang();
            xoaDichVu.Click += (s, e) => { if (dichVu.SelectedItems.Count > 0) { nhap.DichVu.Remove((ChiTietSuDungDichVu)dichVu.SelectedItems[0].Tag); HienKhoanThu(); TinhTuDong(); } };
            xoaPhuThu.Click += (s, e) => { if (phuThu.SelectedItems.Count > 0) { nhap.PhuThu.Remove((ChiTietPhuThu)phuThu.SelectedItems[0].Tag); HienKhoanThu(); TinhTuDong(); } };
            actions.Controls.Add(xoaDichVu); actions.Controls.Add(xoaPhuThu); actions.Controls.Add(thanhToan); root.Controls.Add(actions, 0, 3); root.Controls.Add(tong, 0, 4);
            thanhToan.Click += (s, e) => AnToan(ThanhToan); ngay.ValueChanged += (s, e) => TinhTuDong(); thanhToan.Enabled = false;
            var history = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
            history.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            history.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // thanh tìm kiếm
            history.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // tìm nâng cao
            history.RowStyles.Add(new RowStyle(SizeType.Percent, 50));     // phần trên: danh sách hóa đơn
            history.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // dòng tóm tắt hóa đơn
            history.RowStyles.Add(new RowStyle(SizeType.Percent, 50));     // phần dưới: chi tiết
            var filter = Hang(); var tim = new TextBox { Width = 260, PlaceholderText = "Tìm hóa đơn..." }; filter.Controls.Add(tim);
            Nut(filter, "Xuất Excel", XuatExcelHoaDon);
            var nangCao = new ucTimKiemNangCao { Dock = DockStyle.Fill, Visible = false }; nangCao.DatTruong(cotHD);
            Nut(filter, "Tìm nâng cao", () => nangCao.Visible = !nangCao.Visible);
            nangCao.Dong += () => nangCao.Visible = false;
            nangCao.TimKiem += dk => LvHelper.Do(lichSu, bus.TimNangCao(dk), cotHD);
            nangCao.XoaLoc += () => LvHelper.Do(lichSu, bus.DanhSach, cotHD);
            var chiTietLS = new TabControl { Dock = DockStyle.Fill };
            foreach (var pair in new[] { ("Phòng", lsPhong), ("Dịch vụ", lsDichVu), ("Phụ thu", lsPhuThu) })
            { var page = new TabPage(pair.Item1); page.Controls.Add(pair.Item2); chiTietLS.TabPages.Add(page); }
            history.Controls.Add(filter, 0, 0); history.Controls.Add(nangCao, 0, 1); history.Controls.Add(lichSu, 0, 2);
            history.Controls.Add(thongTinHD, 0, 3); history.Controls.Add(chiTietLS, 0, 4); xem.Controls.Add(history);
            tim.TextChanged += (s, e) => AnToan(() => LvHelper.Do(lichSu, bus.TimNhanh(tim.Text), cotHD));
            lichSu.SelectedIndexChanged += (s, e) => AnToan(HienChiTietLichSu);
            chiTiet.SelectedIndexChanged += (s, e) => CapNhatNutXoa(chiTiet.SelectedIndex);
            dichVu.SelectedIndexChanged += (s, e) => CapNhatNutXoa(chiTiet.SelectedIndex);
            phuThu.SelectedIndexChanged += (s, e) => CapNhatNutXoa(chiTiet.SelectedIndex);
            LvHelper.TaoCot(phong, cotPhong); LvHelper.TaoCot(dichVu, cotDV); LvHelper.TaoCot(phuThu, cotPT); LvHelper.TaoCot(lichSu, cotHD);
            LvHelper.TaoCot(lsPhong, cotPhong); LvHelper.TaoCot(lsDichVu, cotDV); LvHelper.TaoCot(lsPhuThu, cotPT);
            Load += (s, e) => AnToan(TaiLichSu);
            FormClosing += (s, e) => { if (CoNhap() && !XacNhanBo()) e.Cancel = true; };
        }

        private static ListView DanhSach() { return new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false, GridLines = true }; }
        private static FlowLayoutPanel Hang() { return new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true }; }
        private void Nut(FlowLayoutPanel p, string text, Action a) { var b = new Button { Text = text, AutoSize = true, Height = 34 }; b.Click += (s, e) => AnToan(a); p.Controls.Add(b); }
        private void Bao(string s) { MessageBox.Show(this, s, "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        private void AnToan(Action a) { try { a(); } catch (Exception ex) { Bao(ex.Message); } }
        private void VoHieu() { daXem = null; thanhToan.Enabled = false; tong.Text = "Chưa có đủ dữ liệu để tính hóa đơn."; }
        private void CapNhatNutXoa(int tab)
        {
            xoaDichVu.Visible = tab == 1 && dichVu.SelectedItems.Count > 0;
            xoaPhuThu.Visible = tab == 2 && phuThu.SelectedItems.Count > 0;
        }
        private bool CoNhap() { return nhap.DichVu.Count > 0 || nhap.PhuThu.Count > 0; }
        private bool XacNhanBo() { return MessageBox.Show(this, "Các khoản dịch vụ/phụ thu chưa thanh toán sẽ không được lưu. Tiếp tục?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes; }

        private void ChonPhieu()
        {
            if (CoNhap() && !XacNhanBo()) return;
            var p = frmChon.Chon<PhieuDatPhong>("Chọn phiếu chưa thanh toán", bus.PhieuChuaThanhToan(), new CotHienThi("Mã phiếu", "MaPhieu", 110), new CotHienThi("Khách hàng", "TenKH", 200), new CotHienThi("Nhận phòng", "NgayCheckin", 170));
            if (p == null) return;
            nhap = new HoaDon { MaPhieu = p.MaPhieu, MaNV = p.MaNV }; phieu.Text = p.MaPhieu + " - " + p.TenKH; nv.Text = p.MaNV + " - " + p.TenNV; km.Text = "Không áp dụng"; ngay.Value = DateTime.Now;
            foreach (ChiTietDatPhong ct in new ChiTietDatPhongBUS().TheoPhieu(p.MaPhieu)) nhap.Phong.Add(ct);
            HienNhap(); TinhTuDong();
        }
        private void ChonNV()
        {
            var n = frmChon.Chon<NhanVien>("Nhân viên thanh toán", new NhanVienBUS().DanhSach, new CotHienThi("Mã", "MaNV", 100), new CotHienThi("Họ tên", "HoTen", 220));
            if (n == null) return; nhap.MaNV = n.MaNV; nv.Text = n.MaNV + " - " + n.HoTen; TinhTuDong();
        }
        private void ChonKM()
        {
            if (string.IsNullOrWhiteSpace(nhap.MaPhieu))
            {
                MessageBox.Show(this, "Vui lòng chọn phiếu đặt phòng trước.", "Khuyến mãi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var dsKM = bus.KhuyenMaiPhuHop(nhap.MaPhieu, ngay.Value);
            if (dsKM.Count == 0)
            {
                MessageBox.Show(this, "Khách hàng chưa đủ điều kiện nhận khuyến mãi nào tại ngày thanh toán này.", "Khuyến mãi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var k = frmChon.Chon<KhuyenMai>("Chọn khuyến mãi (chỉ hiện chương trình khách đủ điều kiện)", dsKM, new CotHienThi("Mã", "MaKM", 85), new CotHienThi("Khuyến mãi", "TenKM", 250), new CotHienThi("Loại giảm", "LoaiGiam", 120), new CotHienThi("Giá trị (% / đ)", "GiaTriGiam", 120, "#,##0.##"), new CotHienThi("Từ ngày", "NgayBatDau", 100), new CotHienThi("Đến ngày", "NgayKetThuc", 100));
            if (k == null) return; nhap.MaKM = k.MaKM; km.Text = k.TenKM; TinhTuDong();
        }
        private string PhongChon()
        {
            if (phong.SelectedItems.Count == 0) throw new InvalidOperationException("Chọn một phòng trong tab Phòng trước khi thêm khoản thu.");
            return ((ChiTietDatPhong)phong.SelectedItems[0].Tag).MaPhong;
        }
        private void ThemDV()
        {
            string ma = PhongChon();
            int soLuong;
            var d = frmChon.Chon<DichVu>("Chọn dịch vụ", new DichVuBUS().DanhSach, out soLuong, new CotHienThi("Mã", "MaDV", 100), new CotHienThi("Dịch vụ", "TenDV", 240), new CotHienThi("Giá", "GiaTien", 130));
            if (d == null) return;
            var cu = nhap.DichVu.Find(x => x.MaPhong == ma && x.MaDV == d.MaDV);
            if (cu != null) { cu.SoLuongSuDung = checked(cu.SoLuongSuDung + soLuong); cu.ThanhTien = cu.SoLuongSuDung * cu.DonGiaSuDung; }
            else nhap.DichVu.Add(new ChiTietSuDungDichVu { MaPhong = ma, MaDV = d.MaDV, TenDV = d.TenDV, SoLuongSuDung = soLuong, DonGiaSuDung = d.GiaTien, ThanhTien = d.GiaTien * soLuong });
            HienKhoanThu(); TinhTuDong();
        }
        private void ThemPT()
        {
            string ma = PhongChon();
            int soLuong;
            var p = frmChon.Chon<LuaChonPhuThu>("Chọn phụ thu", bus.PhuThu(), out soLuong, new CotHienThi("Mã", "MaPhuThu", 100), new CotHienThi("Phụ thu", "TenPhuThu", 280), new CotHienThi("Giá", "DonGia", 130));
            if (p == null) return;
            var cu = nhap.PhuThu.Find(x => x.MaPhong == ma && x.MaPhuThu == p.MaPhuThu);
            if (cu != null) { cu.SoLuong = checked(cu.SoLuong + soLuong); cu.ThanhTien = cu.SoLuong * cu.DonGia; cu.GhiChu = ghiChu.Text; }
            else nhap.PhuThu.Add(new ChiTietPhuThu { MaPhong = ma, MaPhuThu = p.MaPhuThu, TenPhuThu = p.TenPhuThu, SoLuong = soLuong, DonGia = p.DonGia, ThanhTien = soLuong * p.DonGia, GhiChu = ghiChu.Text });
            HienKhoanThu(); TinhTuDong();
        }
        private void HienKhoanThu() { LvHelper.Do(dichVu, new ArrayList(nhap.DichVu), cotDV); LvHelper.Do(phuThu, new ArrayList(nhap.PhuThu), cotPT); }
        private void HienNhap() { LvHelper.Do(phong, new ArrayList(nhap.Phong), cotPhong); HienKhoanThu(); }
        private void TinhTuDong()
        {
            if (string.IsNullOrWhiteSpace(nhap.MaPhieu)) { VoHieu(); return; }
            nhap.NgayThanhToan = ngay.Value;
            if (!bus.XemTruoc(nhap, out var h, out string loi))
            {
                if (nhap.MaKM != null && loi != null && loi.Contains("huyến mãi"))
                {
                    nhap.MaKM = null; km.Text = "Không áp dụng";
                    MessageBox.Show(this, loi + "\nĐã chuyển về \"Không áp dụng\".", "Khuyến mãi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TinhTuDong();
                    return;
                }
                daXem = null;
                thanhToan.Enabled = false;
                tong.Text = "Chưa thể tính hóa đơn: " + loi;
                return;
            }
            nhap = h; daXem = h; HienNhap(); tong.Text = Tong(h); thanhToan.Enabled = true;
        }
        private static string Tong(HoaDon h)
        {
            return $"Phòng: {h.TongTienPhong:N0}   Dịch vụ: {h.TongTienDichVu:N0}   Phụ thu: {h.TongTienPhuThu:N0}   Giảm: {h.TienGiam:N0}\nTổng hóa đơn: {h.TongTienHoaDon:N0}   Đã cọc: {h.TienDaCoc:N0}   " +
                (h.TienCanThanhToan < 0 ? $"Hoàn khách: {-h.TienCanThanhToan:N0} đ" : $"Cần thu: {h.TienCanThanhToan:N0} đ");
        }
        private void ThanhToan()
        {
            if (daXem == null) return;
            if (MessageBox.Show(this, Tong(daXem) + "\nXác nhận đã thu/hoàn tiền và checkout toàn bộ phòng?", "Thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            thanhToan.Enabled = false;
            if (!bus.ThanhToan(daXem, out var h, out string loi)) { VoHieu(); Bao(loi); return; }
            nhap = new HoaDon(); daXem = null; phieu.Clear(); nv.Clear(); km.Text = "Không áp dụng"; HienNhap(); tong.Text = "Đã thanh toán " + h.MaHoaDon;
            Bao("Thanh toán thành công. Mã hóa đơn: " + h.MaHoaDon); TaiLichSu(); tabs.SelectedIndex = 1;
        }
        private void TaiLichSu() { bus.TaiDuLieu(); LvHelper.Do(lichSu, bus.DanhSach, cotHD); }
        private void HienChiTietLichSu()
        {
            if (lichSu.SelectedItems.Count == 0)
            {
                thongTinHD.Text = "Chọn một hóa đơn ở bảng trên để xem chi tiết.";
                LvHelper.Do(lsPhong, new ArrayList(), cotPhong);
                LvHelper.Do(lsDichVu, new ArrayList(), cotDV);
                LvHelper.Do(lsPhuThu, new ArrayList(), cotPT);
                return;
            }
            var h = (HoaDon)lichSu.SelectedItems[0].Tag; bus.DocChiTiet(h);
            thongTinHD.Text = $"{h.MaHoaDon} | Phiếu {h.MaPhieu} | {h.TenKH} | NV: {h.MaNV} | {h.NgayThanhToan:dd/MM/yyyy HH:mm:ss} | KM: {h.MaKM ?? "Không áp dụng"}\n" + Tong(h);
            LvHelper.Do(lsPhong, new ArrayList(h.Phong), cotPhong);
            LvHelper.Do(lsDichVu, new ArrayList(h.DichVu), cotDV);
            LvHelper.Do(lsPhuThu, new ArrayList(h.PhuThu), cotPT);
        }
        private void XuatExcelHoaDon()
        {
            if (lichSu.SelectedItems.Count == 0) { Bao("Chọn hóa đơn cần xuất."); return; }
            var h = (HoaDon)lichSu.SelectedItems[0].Tag; bus.DocChiTiet(h);
            using (var dlg = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = h.MaHoaDon + ".xlsx" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                var dt = new DataTable();
                foreach (var c in new[] { "Loại", "Mục", "Phòng", "Số lượng", "Đơn giá", "Thành tiền" })
                    dt.Columns.Add(c, typeof(object));
                dt.Rows.Add("Hóa đơn", h.MaHoaDon, "", "", "", "");
                dt.Rows.Add("Phiếu đặt", h.MaPhieu, "", "", "", "");
                dt.Rows.Add("Khách hàng", h.TenKH, "", "", "", "");
                dt.Rows.Add("Thanh toán lúc", h.NgayThanhToan.ToString("dd/MM/yyyy HH:mm"), "", "", "", "");
                foreach (var p in h.Phong)
                    dt.Rows.Add("Phòng", p.TenPhong, p.MaPhong, p.SoNgayO > 0 ? p.SoNgayO : p.SoGioO, p.GiaPhong, p.ThanhTien);
                foreach (var d in h.DichVu)
                    dt.Rows.Add("Dịch vụ", d.TenDV, d.MaPhong, d.SoLuongSuDung, d.DonGiaSuDung, d.ThanhTien);
                foreach (var t in h.PhuThu)
                    dt.Rows.Add("Phụ thu", t.TenPhuThu, t.MaPhong, t.SoLuong, t.DonGia, t.ThanhTien);
                dt.Rows.Add("Giảm giá", "", "", "", "", h.TienGiam);
                dt.Rows.Add("Tổng hóa đơn", "", "", "", "", h.TongTienHoaDon);
                dt.Rows.Add("Đã cọc", "", "", "", "", h.TienDaCoc);
                dt.Rows.Add("Còn thu / hoàn (-)", "", "", "", "", h.TienCanThanhToan);
                ExcelHelper.Xuat(dlg.FileName, dt, h.MaHoaDon);
                Bao("Đã xuất Excel.");
            }
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // frmHoaDon
            // 
            ClientSize = new Size(302, 279);
            Name = "frmHoaDon";
            ResumeLayout(false);

        }

        // frmMain chuyển trang bằng Dispose, vì vậy vẫn kiểm tra khoản thu chưa lưu trước khi rời trang.
        public bool CoTheDong() { return !CoNhap() || XacNhanBo(); }
    }
}
