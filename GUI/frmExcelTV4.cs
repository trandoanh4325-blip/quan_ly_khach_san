using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using QLKS.BUS;
using QLKS.Common;
using QLKS.DAO;
using QLKS.DTO;

namespace QLKS.GUI
{
    // Excel: export mọi bảng; import danh mục an toàn thông qua BUS, KHÔNG chèn thẳng
    // vào bảng nghiệp vụ vì sẽ bỏ qua các transaction tồn kho / thanh toán / đặt phòng.
    public class frmExcelTV4 : Form
    {
        private sealed class Bang
        {
            public string Ma { get; }
            public string Ten { get; }
            public bool ChoNhap { get; }
            public Bang(string ma, string ten, bool choNhap = false)
            { Ma = ma; Ten = ten; ChoNhap = choNhap; }
            public override string ToString() => Ten;
        }

        private static readonly Bang[] DanhMucBang =
        {
            new Bang("loai_san_pham", "Loại sản phẩm", true),
            new Bang("san_pham", "Sản phẩm", true),
            new Bang("nha_cung_cap", "Nhà cung cấp", true),
            new Bang("phieu_nhap", "Phiếu nhập hàng"),
            new Bang("chi_tiet_phieu_nhap", "Chi tiết phiếu nhập"),
            new Bang("hoa_don", "Hóa đơn"),
            new Bang("chi_tiet_phu_thu", "Chi tiết phụ thu"),
            new Bang("nhan_vien", "Nhân viên"),
            new Bang("khach_hang", "Khách hàng"),
            new Bang("tham_so", "Tham số"),
            new Bang("loai_phong", "Loại phòng"),
            new Bang("phong", "Phòng"),
            new Bang("dich_vu", "Dịch vụ"),
            new Bang("phu_thu", "Phụ thu"),
            new Bang("khuyen_mai", "Khuyến mãi"),
            new Bang("phieu_dat_phong", "Phiếu đặt phòng"),
            new Bang("chi_tiet_dat_phong", "Chi tiết đặt phòng"),
            new Bang("chi_tiet_khach_o", "Chi tiết khách ở"),
            new Bang("chi_tiet_su_dung_dich_vu", "Chi tiết sử dụng dịch vụ")
        };

        private readonly ComboBox cboBang = new ComboBox();
        private readonly DataGridView bangXemTruoc = new DataGridView();
        private readonly Label huongDan = new Label();
        private readonly Label trangThai = new Label();
        private readonly Button btnNhap = new Button { Text = "Nhập Excel", Width = 135, Height = 36 };
        private readonly Button btnXuat = new Button { Text = "Xuất Excel", Width = 135, Height = 36 };
        private readonly Button btnTai = new Button { Text = "Tải lại", Width = 105, Height = 36 };
        private DataTable duLieu;

        public frmExcelTV4()
        {
            TV4Style.Form(this);
            Text = "EXCEL - DỮ LIỆU KHÁCH SẠN";
            var title = new Label {
                Text = "NHẬP VÀ XUẤT DỮ LIỆU EXCEL", Dock = DockStyle.Top, Height = 56,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold), ForeColor = TV4Style.Navy,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var filter = new TableLayoutPanel { Dock = DockStyle.Top, Height = 113,
                BackColor = TV4Style.Pale, Padding = new Padding(14, 10, 14, 6),
                ColumnCount = 1, RowCount = 2 };
            filter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            filter.RowStyles.Add(new RowStyle(SizeType.Absolute, 53));
            filter.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var hangNut = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, WrapContents = false };
            hangNut.Controls.Add(new Label { Text = "Bảng dữ liệu", AutoSize = true,
                ForeColor = TV4Style.Navy, Margin = new Padding(3, 10, 12, 0) });
            cboBang.Width = 238;
            cboBang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBang.DataSource = DanhMucBang;
            cboBang.Margin = new Padding(0, 5, 15, 0);
            hangNut.Controls.Add(cboBang);
            TV4Style.Button(btnTai);
            TV4Style.Button(btnXuat);
            TV4Style.Button(btnNhap);
            hangNut.Controls.AddRange(new Control[] { btnTai, btnXuat, btnNhap });
            huongDan.Dock = DockStyle.Fill;
            huongDan.ForeColor = Color.DimGray;
            huongDan.AutoEllipsis = true;
            filter.Controls.Add(hangNut, 0, 0);
            filter.Controls.Add(huongDan, 0, 1);

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 8, 12, 8) };
            TV4Style.Grid(bangXemTruoc);
            bangXemTruoc.Dock = DockStyle.Fill;
            // Xem trước toàn chiều ngang, không co cụm ở góc trái khi bảng ít cột.
            bangXemTruoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            bangXemTruoc.AutoGenerateColumns = true;
            bangXemTruoc.BorderStyle = BorderStyle.FixedSingle;
            bangXemTruoc.BackgroundColor = Color.White;
            bangXemTruoc.GridColor = Color.FromArgb(228, 232, 237);
            bangXemTruoc.RowHeadersVisible = false;
            bangXemTruoc.ColumnHeadersHeight = 40;
            bangXemTruoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            bangXemTruoc.RowTemplate.Height = 31;
            bangXemTruoc.EnableHeadersVisualStyles = false;
            bangXemTruoc.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 246, 249);
            bangXemTruoc.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(40, 48, 58);
            bangXemTruoc.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 246, 249);
            bangXemTruoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            bangXemTruoc.DefaultCellStyle.BackColor = Color.White;
            bangXemTruoc.DefaultCellStyle.ForeColor = Color.FromArgb(40, 48, 58);
            bangXemTruoc.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 239, 244);
            bangXemTruoc.DefaultCellStyle.SelectionForeColor = Color.Black;
            bangXemTruoc.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);
            bangXemTruoc.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 239, 244);
            bangXemTruoc.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
            bangXemTruoc.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            bangXemTruoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            bangXemTruoc.AllowUserToOrderColumns = true;
            bangXemTruoc.DataBindingComplete += (s, e) => DinhDangBangXemTruoc();
            body.Controls.Add(bangXemTruoc);
            trangThai.Dock = DockStyle.Bottom;
            trangThai.Height = 32;
            trangThai.Padding = new Padding(14, 4, 0, 0);
            trangThai.ForeColor = Color.DimGray;
            Controls.Add(body);
            Controls.Add(trangThai);
            Controls.Add(filter);
            Controls.Add(title);

            cboBang.SelectedIndexChanged += (s, e) => { CapNhatQuyen(); Tai(); };
            btnTai.Click += (s, e) => Tai();
            btnXuat.Click += (s, e) => Xuat();
            btnNhap.Click += (s, e) => Nhap();
            Load += (s, e) => { CapNhatQuyen(); Tai(); };
        }

        private Bang DangChon => cboBang.SelectedItem as Bang;

        private void CapNhatQuyen()
        {
            var b = DangChon;
            btnNhap.Enabled = b != null && b.ChoNhap;
            huongDan.Text = b == null ? "" : b.ChoNhap
                ? "Nhập file .xlsx theo đúng tên cột của bảng; mã trùng sẽ bỏ qua. Tồn kho chỉ cập nhật bằng Phiếu nhập/Phụ thu."
                : "Bảng nghiệp vụ chỉ hỗ trợ xuất Excel để tránh ghi sai công nợ, tồn kho, trạng thái phòng hoặc hóa đơn.";
        }

        private void Tai()
        {
            var b = DangChon;
            if (b == null) return;
            try
            {
                // Tên bảng chỉ lấy từ danh sách cố định phía trên, không nhận SQL từ input.
                duLieu = MyConnection.ExecuteQuery("SELECT * FROM " + b.Ma + " LIMIT 10000");
                bangXemTruoc.DataSource = duLieu;
                DinhDangBangXemTruoc();
                trangThai.Text = "Đang xem " + duLieu.Rows.Count + " dòng đầu tiên (tối đa 10.000 dòng).";
            }
            catch (Exception ex)
            {
                bangXemTruoc.DataSource = null;
                trangThai.Text = "Không thể đọc bảng dữ liệu.";
                MessageBox.Show(ex.Message, "Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Đổi tên cột chỉ trên giao diện. DataTable và tên cột xuất/nhập Excel giữ nguyên
        // để không ảnh hưởng hợp đồng dữ liệu giữa chương trình và database.
        private static string TenCot(string ten)
        {
            switch (ten.ToLowerInvariant())
            {
                case "ma_loai_sp": return "Mã loại sản phẩm";
                case "ten_loai_sp": return "Tên loại sản phẩm";
                case "ma_sp": return "Mã sản phẩm";
                case "ten_sp": return "Tên sản phẩm";
                case "ma_ncc": return "Mã nhà cung cấp";
                case "ten_ncc": return "Tên nhà cung cấp";
                case "ma_nv": return "Mã nhân viên";
                case "ten_nv": return "Tên nhân viên";
                case "ma_kh": return "Mã khách hàng";
                case "ten_kh": return "Tên khách hàng";
                case "ma_phieu_nhap": return "Mã phiếu nhập";
                case "ma_pn": return "Mã phiếu nhập";
                case "ma_hd": return "Mã hóa đơn";
                case "ma_pt": return "Mã phụ thu";
                case "ten_pt": return "Tên phụ thu";
                case "ma_phong": return "Mã phòng";
                case "ma_loai_phong": return "Mã loại phòng";
                case "ma_dv": return "Mã dịch vụ";
                case "ten_dv": return "Tên dịch vụ";
                case "don_vi_tinh": return "Đơn vị tính";
                case "so_luong": return "Số lượng";
                case "so_luong_ton": return "Số lượng tồn";
                case "gia_ban": return "Giá bán (đ)";
                case "don_gia": return "Đơn giá (đ)";
                case "gia_nhap": return "Giá nhập (đ)";
                case "thanh_tien": return "Thành tiền (đ)";
                case "tong_tien": return "Tổng tiền (đ)";
                case "ngay_nhap": return "Ngày nhập";
                case "ngay_lap": return "Ngày lập";
                case "ngay_tao": return "Ngày tạo";
                case "so_dien_thoai": return "Số điện thoại";
                case "dia_chi": return "Địa chỉ";
                case "email": return "Email";
                case "ghi_chu": return "Ghi chú";
                default: return ten.Replace('_', ' ');
            }
        }

        private void DinhDangBangXemTruoc()
        {
            if (bangXemTruoc.Columns.Count == 0) return;
            bangXemTruoc.SuspendLayout();
            try
            {
                // FillWeight phân theo chiều dài tên cột/dữ liệu để các cột không quá lệch.
                // Với bảng chỉ có 2 cột, cột tên nhận nhiều diện tích hơn cột mã.
                bool haiCot = bangXemTruoc.Columns.Count == 2;
                foreach (DataGridViewColumn cot in bangXemTruoc.Columns)
                {
                    string maCot = cot.DataPropertyName;
                    if (string.IsNullOrEmpty(maCot)) maCot = cot.Name;
                    cot.HeaderText = TenCot(maCot);
                    cot.SortMode = DataGridViewColumnSortMode.Automatic;
                    cot.MinimumWidth = 100;
                    bool cotMa = maCot.StartsWith("ma_", StringComparison.OrdinalIgnoreCase);
                    cot.FillWeight = haiCot ? (cotMa ? 36F : 64F) :
                        (cotMa ? 90F : maCot.StartsWith("ten_", StringComparison.OrdinalIgnoreCase) ||
                            maCot == "dia_chi" ? 175F : 115F);
                    if (maCot.StartsWith("gia_", StringComparison.OrdinalIgnoreCase) ||
                        maCot == "don_gia" || maCot == "thanh_tien" || maCot == "tong_tien")
                    {
                        cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        cot.DefaultCellStyle.Format = "N0";
                    }
                    if (maCot.StartsWith("ngay_", StringComparison.OrdinalIgnoreCase))
                        cot.DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                bangXemTruoc.ClearSelection();
                bangXemTruoc.CurrentCell = null;
            }
            finally { bangXemTruoc.ResumeLayout(); }
        }

        private void Xuat()
        {
            var b = DangChon;
            if (b == null) return;
            using (var dlg = new SaveFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx", FileName = b.Ma + ".xlsx" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    DataTable all = MyConnection.ExecuteQuery("SELECT * FROM " + b.Ma);
                    ExcelHelper.Xuat(dlg.FileName, all, b.Ma);
                    MessageBox.Show("Đã xuất " + all.Rows.Count + " dòng dữ liệu.", "Xuất Excel",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }

        private void Nhap()
        {
            var b = DangChon;
            if (b == null || !b.ChoNhap) return;
            using (var dlg = new OpenFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    DataTable duLieuNhap = ExcelHelper.Nhap(dlg.FileName);
                    if (duLieuNhap.Rows.Count == 0) { MessageBox.Show("Excel không có dữ liệu."); return; }
                    string[] batBuoc = b.Ma == "san_pham"
                        ? new[] { "ma_sp", "ten_sp", "ma_loai_sp", "don_vi_tinh", "gia_ban" }
                        : b.Ma == "loai_san_pham"
                            ? new[] { "ma_loai_sp", "ten_loai_sp" }
                            : new[] { "ma_ncc", "ten_ncc", "so_dien_thoai", "dia_chi" };
                    foreach (string col in batBuoc)
                        if (!duLieuNhap.Columns.Contains(col))
                            throw new ArgumentException("Thiếu cột bắt buộc trong Excel: " + col);
                    if (MessageBox.Show("Thêm " + duLieuNhap.Rows.Count + " dòng từ Excel? Mã trùng sẽ bỏ qua.",
                        "Xác nhận nhập", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    int thanhCong = 0;
                    var loi = new List<string>();
                    var busLoai = new LoaiSanPhamBUS();
                    var busNcc = new NhaCungCapBUS();
                    var busSp = new SanPhamBUS();
                    foreach (DataRow row in duLieuNhap.Rows)
                    {
                        int index = duLieuNhap.Rows.IndexOf(row) + 2;
                        try
                        {
                            string Lay(string ten) => Convert.ToString(row[ten]) ?? "";
                            string thongBao;
                            bool ok;
                            switch (b.Ma)
                            {
                                case "loai_san_pham":
                                    ok = busLoai.Luu(new LoaiSanPham { MaLoaiSP = Lay("ma_loai_sp"),
                                        TenLoaiSP = Lay("ten_loai_sp") }, true, out thongBao);
                                    break;
                                case "nha_cung_cap":
                                    ok = busNcc.Luu(new NhaCungCap { MaNCC = Lay("ma_ncc"),
                                        TenNCC = Lay("ten_ncc"), SoDienThoai = Lay("so_dien_thoai"),
                                        DiaChi = Lay("dia_chi") }, true, out thongBao);
                                    break;
                                default:
                                    if (!decimal.TryParse(Lay("gia_ban"), NumberStyles.Number,
                                        CultureInfo.InvariantCulture, out decimal gia))
                                        throw new ArgumentException("Giá bán phải là số hợp lệ.");
                                    ok = busSp.Them(new SanPham { MaSP = Lay("ma_sp"),
                                        TenSP = Lay("ten_sp"), MaLoaiSP = Lay("ma_loai_sp"),
                                        DonViTinh = Lay("don_vi_tinh"), GiaBan = gia, SoLuongTon = 0 }, out thongBao);
                                    break;
                            }
                            if (ok) thanhCong++;
                            else loi.Add("Dòng " + index + ": " + thongBao);
                        }
                        catch (Exception ex) { loi.Add("Dòng " + index + ": " + ex.Message); }
                    }
                    Tai();
                    MessageBox.Show("Nhập được " + thanhCong + "/" + duLieuNhap.Rows.Count + " dòng."
                        + (loi.Count == 0 ? "" : "\nLỗi đầu tiên:\n" + string.Join("\n", loi.Take(5))),
                        "Kết quả nhập", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Nhập Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }
    }
}
