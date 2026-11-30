using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLKS.BUS;
using QLKS.Common;
using QLKS.DTO;

namespace QLKS.GUI
{
    public partial class frmSanPham : Form
    {
        private readonly SanPhamBUS bus = new SanPhamBUS();
        private readonly BangTimKiemSanPham bangTim = new BangTimKiemSanPham();
        private bool dangThem;
        private bool dangNhap;

        private readonly CotHienThi[] cot =
        {
            new CotHienThi("Mã SP", "MaSP", 90),
            new CotHienThi("Tên sản phẩm", "TenSP", 240),
            new CotHienThi("Mã loại", "MaLoaiSP", 100),
            new CotHienThi("Đơn vị tính", "DonViTinh", 110),
            new CotHienThi("Giá bán / đền bù", "GiaBan", 150),
            new CotHienThi("Số lượng tồn", "SoLuongTon", 110)
        };

        public frmSanPham()
        {
            InitializeComponent();
            TV4Style.Form(this);
            TV4Style.List(lvSanPham);
            btnThem.Text = "Sản phẩm mới";
            btnSua.Text = "Sửa sản phẩm";
            btnXoa.Text = "Xóa sản phẩm";
            btnLuu.Text = "Lưu sản phẩm";
            foreach (var b in new[] { btnThem, btnSua, btnXoa, btnLuu }) b.Width = 142;
            foreach (var b in new[] { btnThem, btnSua, btnXoa, btnLuu, btnHuy, btnTaiLai, btnTimNangCao })
                TV4Style.Button(b);
            Load += frmSanPham_Load;
            btnThem.Click += (s, e) => BatDauThem();
            btnSua.Click += (s, e) => BatDauSua();
            btnXoa.Click += (s, e) => Xoa();
            btnLuu.Click += (s, e) => Luu();
            btnHuy.Click += (s, e) => Huy();
            btnTaiLai.Click += (s, e) => TaiLai();
            txtTimNhanh.TextChanged += (s, e) => { if (!dangNhap) HienThi(bus.TimKiem(txtTimNhanh.Text)); };
            lvSanPham.SelectedIndexChanged += (s, e) => ChonDong();
            btnTimNangCao.Click += (s, e) => { bangTim.Visible = !bangTim.Visible; DongBoChieuCaoTim(); };
            pnlTimNangCao.Controls.Add(bangTim);
            bangTim.Dock = DockStyle.Top;
            bangTim.Visible = false;
            bangTim.SizeChanged += (s, e) => { if (bangTim.Visible) DongBoChieuCaoTim(); };
            bangTim.Dong += () => { bangTim.Visible = false; DongBoChieuCaoTim(); };
            bangTim.TimKiem += dk => HienThi(bus.TimNangCao(dk));
            bangTim.XoaLoc += () => { txtTimNhanh.Clear(); HienThi(bus.DanhSach); };
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                LvHelper.TaoCot(lvSanPham, cot);
                DataTable loai = bus.LayLoaiSanPham();
                cboLoaiSP.DisplayMember = "ten_loai_sp";
                cboLoaiSP.ValueMember = "ma_loai_sp";
                cboLoaiSP.DataSource = loai;
                HienThi(bus.DanhSach);
                DatCheDo(false);
                LamTrongO();
            }
            catch (Exception ex) { BaoLoi("Không tải được dữ liệu: " + ex.Message); }
        }

        private void DongBoChieuCaoTim()
        {
            bangChinh.RowStyles[4].Height = bangTim.Visible ? Math.Max(bangTim.Height, 90) : 0;
        }

        private void HienThi(ArrayList ds) => LvHelper.Do(lvSanPham, ds, cot);

        private SanPham DongDangChon()
        {
            if (lvSanPham.SelectedItems.Count == 0) return null;
            return lvSanPham.SelectedItems[0].Tag as SanPham;
        }

        private void ChonDong()
        {
            if (dangNhap) return;
            SanPham sp = DongDangChon();
            if (sp == null) return;
            txtMaSP.Text = sp.MaSP;
            txtTenSP.Text = sp.TenSP;
            cboLoaiSP.SelectedValue = sp.MaLoaiSP;
            txtDonViTinh.Text = sp.DonViTinh;
            nudGiaBan.Value = Math.Min(nudGiaBan.Maximum, Math.Max(nudGiaBan.Minimum, sp.GiaBan));
            txtSoLuongTon.Text = sp.SoLuongTon.ToString();
        }

        private void LamTrongO()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtDonViTinh.Clear();
            txtSoLuongTon.Text = "0";
            nudGiaBan.Value = 0;
            if (cboLoaiSP.Items.Count > 0) cboLoaiSP.SelectedIndex = 0;
        }

        private void DatCheDo(bool nhap)
        {
            dangNhap = nhap;
            lblTieuDe.Text = nhap ? (dangThem ? "THÊM SẢN PHẨM MỚI" : "CHỈNH SỬA SẢN PHẨM") : "QUẢN LÝ SẢN PHẨM";
            txtTenSP.ReadOnly = !nhap;
            txtDonViTinh.ReadOnly = !nhap;
            cboLoaiSP.Enabled = nhap;
            nudGiaBan.Enabled = nhap;
            txtMaSP.ReadOnly = true;       // mã tự sinh
            txtSoLuongTon.ReadOnly = true; // tồn thay đổi qua nhập hàng / phụ thu
            btnThem.Enabled = !nhap;
            btnSua.Enabled = !nhap;
            btnXoa.Enabled = !nhap;
            btnLuu.Enabled = nhap;
            btnHuy.Enabled = nhap;
            btnTaiLai.Enabled = !nhap;
            lvSanPham.Enabled = !nhap;
            txtTimNhanh.Enabled = !nhap;
            btnTimNangCao.Enabled = !nhap;
        }

        private void BatDauThem()
        {
            try
            {
                LamTrongO();
                txtMaSP.Text = bus.SinhMa();
                dangThem = true;
                DatCheDo(true);
                txtTenSP.Focus();
            }
            catch (Exception ex) { BaoLoi(ex.Message); }
        }

        private void BatDauSua()
        {
            if (DongDangChon() == null) { ThongBao("Hãy chọn sản phẩm cần chỉnh sửa."); return; }
            dangThem = false;
            DatCheDo(true);
            txtTenSP.Focus();
        }

        private void Luu()
        {
            if (cboLoaiSP.SelectedValue == null) { BaoLoi("Hãy chọn loại sản phẩm."); return; }
            var sp = new SanPham
            {
                MaSP = txtMaSP.Text,
                TenSP = txtTenSP.Text,
                MaLoaiSP = Convert.ToString(cboLoaiSP.SelectedValue),
                DonViTinh = txtDonViTinh.Text,
                GiaBan = nudGiaBan.Value
            };
            string loi;
            bool ok = dangThem ? bus.Them(sp, out loi) : bus.Sua(sp, out loi);
            if (!ok) { BaoLoi(loi); return; }
            DatCheDo(false);
            txtTimNhanh.Clear();
            HienThi(bus.DanhSach);
            ChonTheoMa(sp.MaSP);
            ThongBao(dangThem ? "Đã thêm sản phẩm mới thành công." : "Đã cập nhật sản phẩm thành công.");
        }

        private void Huy()
        {
            DatCheDo(false);
            if (DongDangChon() != null) ChonDong();
            else LamTrongO();
        }

        private void Xoa()
        {
            SanPham sp = DongDangChon();
            if (sp == null) { ThongBao("Hãy chọn sản phẩm cần xóa."); return; }
            if (MessageBox.Show("Xóa sản phẩm " + sp.TenSP + "?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string loi;
            if (!bus.Xoa(sp.MaSP, out loi)) { BaoLoi(loi); return; }
            HienThi(bus.DanhSach);
            LamTrongO();
        }

        private void TaiLai()
        {
            try { bus.TaiDuLieu(); txtTimNhanh.Clear(); HienThi(bus.DanhSach); LamTrongO(); }
            catch (Exception ex) { BaoLoi(ex.Message); }
        }

        private void ChonTheoMa(string ma)
        {
            foreach (ListViewItem item in lvSanPham.Items)
                if ((item.Tag as SanPham)?.MaSP == ma)
                {
                    item.Selected = true;
                    item.EnsureVisible();
                    break;
                }
        }

        private void ThongBao(string text) => MessageBox.Show(text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private void BaoLoi(string text) => MessageBox.Show(text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    internal sealed class BangTimKiemSanPham : Panel
    {
        public event Action<List<TieuChi>> TimKiem;
        public event Action XoaLoc;
        public event Action Dong;

        private const int ChieuCaoDong = 38;
        private const int ChieuCaoNut = 75;
        private readonly List<DongLoc> danhSach = new List<DongLoc>();
        private readonly Panel thanhNut = new Panel();
        private readonly Label huongDan = new Label();
        private readonly Button them = new Button { Text = "+ Thêm điều kiện", Width = 145, Height = 30 };
        private readonly Button tim = new Button { Text = "Tìm sản phẩm", Width = 115, Height = 30 };
        private readonly Button xoa = new Button { Text = "Xóa lọc", Width = 90, Height = 30 };
        private readonly Button dong = new Button { Text = "Đóng", Width = 75, Height = 30 };

        private class DongLoc
        {
            public Panel Khung;
            public ComboBox Logic, Truong, Phep;
            public CheckBox PhuDinh;
            public TextBox GiaTriTu, GiaTriDen;
            public Label NhanDen;
            public Button Bo;
        }

        private class TruongTim
        {
            public string Ten { get; }
            public string ThuocTinh { get; }
            public bool LaSo { get; }
            public TruongTim(string ten, string thuocTinh, bool laSo = false)
            {
                Ten = ten; ThuocTinh = thuocTinh; LaSo = laSo;
            }
            public override string ToString() => Ten;
        }

        private static readonly TruongTim[] CacTruong =
        {
            new TruongTim("Mã sản phẩm", "MaSP"),
            new TruongTim("Tên sản phẩm", "TenSP"),
            new TruongTim("Mã loại", "MaLoaiSP"),
            new TruongTim("Đơn vị tính", "DonViTinh"),
            new TruongTim("Giá bán / đền bù", "GiaBan", true),
            new TruongTim("Số lượng tồn", "SoLuongTon", true)
        };

        public BangTimKiemSanPham()
        {
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            thanhNut.Left = 0;
            thanhNut.Width = 1050;
            thanhNut.Height = ChieuCaoNut;
            var cacNut = new[] { them, tim, xoa, dong };
            int x = 8;
            foreach (Button nut in cacNut)
            {
                nut.Left = x; nut.Top = 5;
                nut.FlatStyle = FlatStyle.Flat;
                nut.FlatAppearance.BorderColor = Color.FromArgb(210, 218, 230);
                nut.BackColor = Color.White;
                nut.ForeColor = Color.FromArgb(30, 57, 95);
                thanhNut.Controls.Add(nut);
                x += nut.Width + 8;
            }
            huongDan.Left = 9;
            huongDan.Top = 40;
            huongDan.Width = 970;
            huongDan.Height = 27;
            huongDan.ForeColor = Color.DimGray;
            huongDan.Text = "Ví dụ: Giá bán / đền bù  Trong khoảng  10.000 đến 100.000; hoặc Số lượng tồn  Trong khoảng  10 đến 50.";
            thanhNut.Controls.Add(huongDan);
            Controls.Add(thanhNut);

            them.Click += (s, e) => { if (danhSach.Count < 6) ThemDong(); };
            tim.Click += (s, e) => ThucHienTim();
            xoa.Click += (s, e) => { DatLai(); XoaLoc?.Invoke(); };
            dong.Click += (s, e) => Dong?.Invoke();
            DatLai();
        }

        private void DatLai()
        {
            foreach (DongLoc d in danhSach) { Controls.Remove(d.Khung); d.Khung.Dispose(); }
            danhSach.Clear();
            ThemDong();
        }

        private void ThemDong()
        {
            var d = new DongLoc();
            d.Khung = new Panel { Left = 0, Width = 1040, Height = ChieuCaoDong };
            d.Logic = TaoChon(8, 60, "AND", "OR");
            d.PhuDinh = new CheckBox { Left = 75, Top = 9, Width = 57, Text = "NOT" };
            d.Truong = new ComboBox { Left = 140, Top = 5, Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (TruongTim f in CacTruong) d.Truong.Items.Add(f);
            d.Truong.SelectedIndex = 1;
            d.Phep = new ComboBox { Left = 319, Top = 5, Width = 112, DropDownStyle = ComboBoxStyle.DropDownList };
            d.GiaTriTu = new TextBox { Left = 441, Top = 5, Width = 185, PlaceholderText = "Giá trị" };
            d.NhanDen = new Label { Left = 634, Top = 9, Width = 35, Text = "đến" };
            d.GiaTriDen = new TextBox { Left = 669, Top = 5, Width = 170, PlaceholderText = "Đến giá trị" };
            d.Bo = new Button { Left = 849, Top = 5, Width = 80, Height = 27, Text = "Bỏ dòng" };
            d.Bo.Click += (s, e) =>
            {
                if (danhSach.Count == 1)
                {
                    d.GiaTriTu.Clear(); d.GiaTriDen.Clear(); d.PhuDinh.Checked = false;
                    return;
                }
                danhSach.Remove(d); Controls.Remove(d.Khung); d.Khung.Dispose(); CanChinh();
            };
            d.Truong.SelectedIndexChanged += (s, e) => CapNhatPhep(d);
            d.Phep.SelectedIndexChanged += (s, e) => CapNhatKhoang(d);
            d.Khung.Controls.AddRange(new Control[]
            {
                d.Logic, d.PhuDinh, d.Truong, d.Phep, d.GiaTriTu, d.NhanDen, d.GiaTriDen, d.Bo
            });
            danhSach.Add(d);
            Controls.Add(d.Khung);
            CapNhatPhep(d);
            CanChinh();
        }

        private static ComboBox TaoChon(int x, int width, params string[] ds)
        {
            var c = new ComboBox { Left = x, Top = 5, Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            c.Items.AddRange(ds);
            c.SelectedIndex = 0;
            return c;
        }

        private static void CapNhatPhep(DongLoc d)
        {
            var f = (TruongTim)d.Truong.SelectedItem;
            string cu = d.Phep.Text;
            d.Phep.Items.Clear();
            d.Phep.Items.AddRange(f.LaSo
                ? new object[] { "=", "<>", ">", ">=", "<", "<=", "Trong khoảng" }
                : new object[] { "=", "<>", ">", ">=", "<", "<=", "chứa" });
            int index = d.Phep.Items.IndexOf(cu);
            d.Phep.SelectedIndex = index >= 0 ? index : 0;
            CapNhatKhoang(d);
        }

        private static void CapNhatKhoang(DongLoc d)
        {
            bool khoang = d.Phep.Text == "Trong khoảng";
            d.NhanDen.Visible = khoang;
            d.GiaTriDen.Visible = khoang;
            d.GiaTriTu.PlaceholderText = khoang ? "Từ giá trị" : "Giá trị tìm kiếm";
        }

        private void CanChinh()
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                danhSach[i].Khung.Top = i * ChieuCaoDong;
                danhSach[i].Logic.Visible = i != 0;
            }
            thanhNut.Top = danhSach.Count * ChieuCaoDong;
            Height = thanhNut.Top + ChieuCaoNut + 3;
            them.Enabled = danhSach.Count < 6;
        }

        private void ThucHienTim()
        {
            var dieuKien = new List<TieuChi>();
            for (int i = 0; i < danhSach.Count; i++)
            {
                DongLoc d = danhSach[i];
                string dau = d.GiaTriTu.Text.Trim();
                string cuoi = d.GiaTriDen.Text.Trim();
                if (dau.Length == 0 && d.Phep.Text != "Trong khoảng") continue;
                if (d.Phep.Text == "Trong khoảng")
                {
                    decimal tu, den;
                    if (!decimal.TryParse(dau, NumberStyles.Number, CultureInfo.CurrentCulture, out tu) ||
                        !decimal.TryParse(cuoi, NumberStyles.Number, CultureInfo.CurrentCulture, out den) || tu < 0 || den < 0 || tu > den)
                    {
                        MessageBox.Show("Khoảng tìm kiếm không hợp lệ. Hãy nhập hai số không âm và đảm bảo Từ <= Đến.",
                            "Tìm kiếm sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        d.GiaTriTu.Focus();
                        return;
                    }
                    if (((TruongTim)d.Truong.SelectedItem).ThuocTinh == "SoLuongTon" &&
                        (decimal.Truncate(tu) != tu || decimal.Truncate(den) != den))
                    {
                        MessageBox.Show("Số lượng tồn phải là số nguyên.", "Tìm kiếm sản phẩm",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    dau = tu.ToString(CultureInfo.InvariantCulture) + "|" + den.ToString(CultureInfo.InvariantCulture);
                }
                else if (((TruongTim)d.Truong.SelectedItem).LaSo)
                {
                    decimal so;
                    if (!decimal.TryParse(dau, NumberStyles.Number, CultureInfo.CurrentCulture, out so) ||
                        ( ((TruongTim)d.Truong.SelectedItem).ThuocTinh == "SoLuongTon" && decimal.Truncate(so) != so))
                    {
                        MessageBox.Show("Trường số yêu cầu giá trị hợp lệ (số lượng tồn phải là số nguyên).",
                            "Tìm kiếm sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        d.GiaTriTu.Focus();
                        return;
                    }
                    dau = so.ToString(CultureInfo.InvariantCulture);
                }
                dieuKien.Add(new TieuChi
                {
                    Field = ((TruongTim)d.Truong.SelectedItem).ThuocTinh,
                    Op = d.Phep.Text,
                    Value = dau,
                    Logic = d.Logic.Text,
                    Not = d.PhuDinh.Checked
                });
            }
            TimKiem?.Invoke(dieuKien);
        }
    }
}
