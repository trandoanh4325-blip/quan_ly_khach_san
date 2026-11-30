namespace QLKS.GUI
{
    partial class frmLoaiSanPham
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblMaLoaiSP;
        private System.Windows.Forms.Label lblTenLoaiSP;
        private System.Windows.Forms.TextBox txtMaLoaiSP;
        private System.Windows.Forms.TextBox txtTenLoaiSP;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Button btnThem, btnSua, btnXoa, btnLuu, btnHuy, btnTaiLai;
        private System.Windows.Forms.ListView lvDuLieu;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnTaiLai = new System.Windows.Forms.Button();
            this.lvDuLieu = new System.Windows.Forms.ListView();
            this.lblMaLoaiSP = new System.Windows.Forms.Label();
            this.lblTenLoaiSP = new System.Windows.Forms.Label();
            this.txtMaLoaiSP = new System.Windows.Forms.TextBox();
            this.txtTenLoaiSP = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Location = new System.Drawing.Point(24, 18);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "QUẢN LÝ LOẠI SẢN PHẨM";
            this.lblTieuDe.ForeColor = System.Drawing.Color.Navy;
            this.lblMaLoaiSP.Location = new System.Drawing.Point(24, 83);
            this.lblMaLoaiSP.Size = new System.Drawing.Size(155, 30);
            this.lblMaLoaiSP.Name = "lblMaLoaiSP";
            this.lblMaLoaiSP.Text = "Mã loại sản phẩm:";
            this.txtMaLoaiSP.Location = new System.Drawing.Point(190, 79);
            this.txtMaLoaiSP.Size = new System.Drawing.Size(690, 29);
            this.txtMaLoaiSP.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.txtMaLoaiSP.Name = "txtMaLoaiSP";
            this.txtMaLoaiSP.MaxLength = 10;
            this.lblTenLoaiSP.Location = new System.Drawing.Point(24, 133);
            this.lblTenLoaiSP.Size = new System.Drawing.Size(155, 30);
            this.lblTenLoaiSP.Name = "lblTenLoaiSP";
            this.lblTenLoaiSP.Text = "Tên loại sản phẩm:";
            this.txtTenLoaiSP.Location = new System.Drawing.Point(190, 129);
            this.txtTenLoaiSP.Size = new System.Drawing.Size(690, 29);
            this.txtTenLoaiSP.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.txtTenLoaiSP.Name = "txtTenLoaiSP";
            this.txtTenLoaiSP.MaxLength = 100;
            this.btnThem.Location = new System.Drawing.Point(24, 183);
            this.btnThem.Size = new System.Drawing.Size(100, 33);
            this.btnThem.Name = "btnThem";
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnSua.Location = new System.Drawing.Point(136, 183);
            this.btnSua.Size = new System.Drawing.Size(100, 33);
            this.btnSua.Name = "btnSua";
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnXoa.Location = new System.Drawing.Point(248, 183);
            this.btnXoa.Size = new System.Drawing.Size(100, 33);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnLuu.Location = new System.Drawing.Point(360, 183);
            this.btnLuu.Size = new System.Drawing.Size(100, 33);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnHuy.Location = new System.Drawing.Point(472, 183);
            this.btnHuy.Size = new System.Drawing.Size(100, 33);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnTaiLai.Location = new System.Drawing.Point(584, 183);
            this.btnTaiLai.Size = new System.Drawing.Size(100, 33);
            this.btnTaiLai.Name = "btnTaiLai";
            this.btnTaiLai.Text = "Tải lại";
            this.btnTaiLai.UseVisualStyleBackColor = true;
            this.lblTim.Location = new System.Drawing.Point(24, 236);
            this.lblTim.Size = new System.Drawing.Size(90, 30);
            this.lblTim.Text = "Tìm kiếm:";
            this.txtTim.Location = new System.Drawing.Point(124, 233);
            this.txtTim.Size = new System.Drawing.Size(356, 29);
            this.txtTim.Name = "txtTim";
            this.lvDuLieu.Location = new System.Drawing.Point(24, 282);
            this.lvDuLieu.Size = new System.Drawing.Size(960, 363);
            this.lvDuLieu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lvDuLieu.Name = "lvDuLieu";
            this.lvDuLieu.FullRowSelect = true;
            this.lvDuLieu.GridLines = true;
            this.lvDuLieu.HideSelection = false;
            this.lvDuLieu.MultiSelect = false;
            this.lvDuLieu.View = System.Windows.Forms.View.Details;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1010, 680);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.White;
            this.Name = "frmLoaiSanPham";
            this.Text = "QUẢN LÝ LOẠI SẢN PHẨM";
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblMaLoaiSP);
            this.Controls.Add(this.lblTenLoaiSP);
            this.Controls.Add(this.txtMaLoaiSP);
            this.Controls.Add(this.txtTenLoaiSP);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnTaiLai);
            this.Controls.Add(this.lblTim);
            this.Controls.Add(this.txtTim);
            this.Controls.Add(this.lvDuLieu);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
