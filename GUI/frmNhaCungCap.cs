using System;
using System.Collections;
using System.Windows.Forms;
using QLKS.BUS;
using QLKS.Common;
using QLKS.DAO;
using QLKS.DTO;

namespace QLKS.GUI
{
    public partial class frmNhaCungCap : Form
    {
        private readonly NhaCungCapBUS bus = new NhaCungCapBUS();
        private readonly ucTimKiemNangCao timNangCao = new ucTimKiemNangCao();
        private bool dangThem;
        private bool dangSua;
        private readonly CotHienThi[] cot = new CotHienThi[]
        {
            new CotHienThi("Mã nhà cung cấp", "MaNCC", 160), 
            new CotHienThi("Tên nhà cung cấp", "TenNCC", 230), 
            new CotHienThi("Số điện thoại", "SoDienThoai", 160), 
            new CotHienThi("Địa chỉ", "DiaChi", 160), 
        };

        public frmNhaCungCap()
        {
            InitializeComponent();
            TV4Style.Form(this);
            TV4Style.List(lvDuLieu);
            foreach (var btn in new[] { btnThem, btnSua, btnXoa, btnLuu, btnHuy, btnTaiLai, btnNangCao }) TV4Style.Button(btn);
            Resize += (sender, args) => BoTriLai();
            BoTriLai();
            timNangCao.Dock = DockStyle.Fill;
            pnlTimNangCao.Controls.Add(timNangCao);
            timNangCao.DatTruong(cot);
            timNangCao.TimKiem += dk => LvHelper.Do(lvDuLieu, TimKiemBUS.Loc(bus.DanhSach, dk), cot);
            timNangCao.XoaLoc += () => HienThi();
            timNangCao.Dong += () => AnTimNangCao();
            btnNangCao.Click += (s,e) => { if (pnlTimNangCao.Visible) AnTimNangCao(); else MoTimNangCao(); };
            btnThem.Click += (s,e) => Them();
            btnSua.Click += (s,e) => Sua();
            btnXoa.Click += (s,e) => Xoa();
            btnLuu.Click += (s,e) => Luu();
            btnHuy.Click += (s,e) => Huy();
            btnTaiLai.Click += (s,e) => Tai();
            txtTim.TextChanged += (s,e) => { if (!dangSua) HienThi(); };
            lvDuLieu.SelectedIndexChanged += (s,e) => Chon();
            LvHelper.TaoCot(lvDuLieu, cot);
            Load += (s,e) => Tai();
            ChinhSua(false);
        }

        private void BoTriLai()
        {
            int w = Math.Max(690, ClientSize.Width);
            lblTieuDe.Left = 18;
            lblTieuDe.Width = w - 36;
            lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            int cot = Math.Max(330, (w - 60) / 2);
            lblMaNCC.Left = lblSoDienThoai.Left = 24;
            txtMaNCC.Left = txtSoDienThoai.Left = 24 + 155;
            lblTenNCC.Left = lblDiaChi.Left = 30 + cot;
            txtTenNCC.Left = txtDiaChi.Left = 30 + cot + 155;
            foreach (var t in new[] { txtMaNCC, txtTenNCC, txtSoDienThoai, txtDiaChi })
                t.Width = Math.Max(140, cot - 175);
            pnlTimNangCao.Width = Math.Max(300, w - 48);
            lvDuLieu.Left = 24;
            lvDuLieu.Width = Math.Max(300, w - 48);
            lvDuLieu.Top = pnlTimNangCao.Visible ? 510 : 345;
            lvDuLieu.Height = Math.Max(90, ClientSize.Height - lvDuLieu.Top - 20);
        }

        private void MoTimNangCao()
        {
            pnlTimNangCao.Visible = true;
            pnlTimNangCao.BringToFront();
            BoTriLai();
        }
        private void AnTimNangCao()
        {
            pnlTimNangCao.Visible = false;
            BoTriLai();
        }
        private void HienThi() => LvHelper.Do(lvDuLieu, bus.TimKiem(txtTim.Text), cot);
        private NhaCungCap DangChon() => lvDuLieu.SelectedItems.Count > 0 ? lvDuLieu.SelectedItems[0].Tag as NhaCungCap : null;

        private void Chon()
        {
            if (dangSua) return;
            NhaCungCap o = DangChon();
            if (o == null) return;
            txtMaNCC.Text = o.MaNCC;
            txtTenNCC.Text = o.TenNCC;
            txtSoDienThoai.Text = o.SoDienThoai;
            txtDiaChi.Text = o.DiaChi;
        }
        private TextBox[] CAC_TRUONG_NHAP => new[] { txtTenNCC, txtSoDienThoai, txtDiaChi };
        private void ChinhSua(bool mo)
        {
            dangSua = mo;
            // Chỉ bật ô dữ liệu nghiệp vụ, không mở khóa nhầm ô tìm kiếm.
            foreach (var t in CAC_TRUONG_NHAP) t.ReadOnly = !mo;
            txtMaNCC.ReadOnly = true; // mã sinh tự động
            btnLuu.Enabled = btnHuy.Enabled = mo;
            btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = btnTaiLai.Enabled = !mo;
            lvDuLieu.Enabled = !mo;
            txtTim.Enabled = btnNangCao.Enabled = !mo;
        }
        private void Tai()
        {
            try { bus.TaiDuLieu(); HienThi(); }
            catch(Exception e) { ThongBao(MyConnection.ThongBaoLoi(e)); }
        }
        private void Them()
        {
            try
            {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
                txtMaNCC.Text = MaTuDongDAO.Sinh("NCC", "nha_cung_cap", "ma_ncc");
                dangThem = true;
                ChinhSua(true);
                txtTenNCC.Focus();
            }
            catch(Exception ex) { ThongBao(MyConnection.ThongBaoLoi(ex)); }
        }
        private void Sua()
        {
            if (DangChon() == null) { ThongBao("Chọn dòng cần sửa."); return; }
            dangThem = false;
            ChinhSua(true);
        }
        private void Luu()
        {
            string loi;
            var o = new NhaCungCap { MaNCC = txtMaNCC.Text.Trim(), TenNCC = txtTenNCC.Text.Trim(), SoDienThoai = txtSoDienThoai.Text.Trim(), DiaChi = txtDiaChi.Text.Trim() };
            if (!bus.Luu(o, dangThem, out loi)) { ThongBao(loi); return; }
            ChinhSua(false);
            HienThi();
            MessageBox.Show("Đã lưu thành công.");
        }
        private void Xoa()
        {
            NhaCungCap o = DangChon();
            if (o == null) { ThongBao("Chọn dòng cần xóa."); return; }
            if (MessageBox.Show("Xóa dữ liệu đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string loi;
            if (!bus.Xoa(o.MaNCC, out loi)) { ThongBao(loi); return; }
            HienThi();
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
        }
        private void Huy()
        {
            ChinhSua(false);
            Chon();
        }
        private static void ThongBao(string message) => MessageBox.Show(message, "Quản lý danh mục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
