using System;
using System.Collections;
using System.Windows.Forms;
using QLKS.BUS;
using QLKS.Common;
using QLKS.DAO;
using QLKS.DTO;

namespace QLKS.GUI
{
    public partial class frmLoaiSanPham : Form
    {
        private readonly LoaiSanPhamBUS bus = new LoaiSanPhamBUS();
        private readonly ucTimKiemNangCao timNangCao = new ucTimKiemNangCao();
        private bool dangThem;
        private bool dangSua;
        private readonly CotHienThi[] cot = new CotHienThi[]
        {
            new CotHienThi("Mã loại sản phẩm", "MaLoaiSP", 160), 
            new CotHienThi("Tên loại sản phẩm", "TenLoaiSP", 230), 
        };

        public frmLoaiSanPham()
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
            // Hai dòng nhập độc lập; đặt thao tác và danh sách sát bên dưới.
            int w = Math.Max(680, ClientSize.Width);
            lblTieuDe.Left = 18;
            lblTieuDe.Top = 14;
            lblTieuDe.Width = w - 36;
            lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            const int left = 24;
            const int labelWidth = 166;
            int inputLeft = left + labelWidth;
            int inputWidth = Math.Min(690, Math.Max(270, w - inputLeft - 28));

            lblMaLoaiSP.SetBounds(left, 83, labelWidth - 5, 30);
            txtMaLoaiSP.SetBounds(inputLeft, 79, inputWidth, 29);
            lblTenLoaiSP.SetBounds(left, 133, labelWidth - 5, 30);
            txtTenLoaiSP.SetBounds(inputLeft, 129, inputWidth, 29);

            var buttons = new[] { btnThem, btnSua, btnXoa, btnLuu, btnHuy, btnTaiLai };
            for (int i = 0; i < buttons.Length; i++)
                buttons[i].SetBounds(left + i * 112, 183, 100, 34);

            lblTim.SetBounds(left, 236, 90, 29);
            txtTim.SetBounds(left + 100, 233, Math.Min(360, Math.Max(170, w - 310)), 29);
            btnNangCao.SetBounds(txtTim.Right + 12, 231, 145, 34);

            pnlTimNangCao.SetBounds(left, 277, Math.Max(300, w - 48), 165);
            lvDuLieu.Left = left;
            lvDuLieu.Width = Math.Max(300, w - 48);
            lvDuLieu.Top = pnlTimNangCao.Visible ? 452 : 282;
            lvDuLieu.Height = Math.Max(90, ClientSize.Height - lvDuLieu.Top - 16);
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
        private LoaiSanPham DangChon() => lvDuLieu.SelectedItems.Count > 0 ? lvDuLieu.SelectedItems[0].Tag as LoaiSanPham : null;

        private void Chon()
        {
            if (dangSua) return;
            LoaiSanPham o = DangChon();
            if (o == null) return;
            txtMaLoaiSP.Text = o.MaLoaiSP;
            txtTenLoaiSP.Text = o.TenLoaiSP;
        }
        private TextBox[] CAC_TRUONG_NHAP => new[] { txtTenLoaiSP };
        private void ChinhSua(bool mo)
        {
            dangSua = mo;
            // Chỉ bật ô dữ liệu nghiệp vụ, không mở khóa nhầm ô tìm kiếm.
            foreach (var t in CAC_TRUONG_NHAP) t.ReadOnly = !mo;
            txtMaLoaiSP.ReadOnly = true; // mã sinh tự động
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
            txtMaLoaiSP.Clear();
            txtTenLoaiSP.Clear();
                txtMaLoaiSP.Text = MaTuDongDAO.Sinh("LSP", "loai_san_pham", "ma_loai_sp");
                dangThem = true;
                ChinhSua(true);
                txtTenLoaiSP.Focus();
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
            var o = new LoaiSanPham { MaLoaiSP = txtMaLoaiSP.Text.Trim(), TenLoaiSP = txtTenLoaiSP.Text.Trim() };
            if (!bus.Luu(o, dangThem, out loi)) { ThongBao(loi); return; }
            ChinhSua(false);
            HienThi();
            MessageBox.Show("Đã lưu thành công.");
        }
        private void Xoa()
        {
            LoaiSanPham o = DangChon();
            if (o == null) { ThongBao("Chọn dòng cần xóa."); return; }
            if (MessageBox.Show("Xóa dữ liệu đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string loi;
            if (!bus.Xoa(o.MaLoaiSP, out loi)) { ThongBao(loi); return; }
            HienThi();
            txtMaLoaiSP.Clear();
            txtTenLoaiSP.Clear();
        }
        private void Huy()
        {
            ChinhSua(false);
            Chon();
        }
        private static void ThongBao(string message) => MessageBox.Show(message, "Quản lý danh mục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
