namespace QLKS.DTO
{
    public class Phong
    {
        public string MaPhong { get; set; }
        public string TenPhong { get; set; }
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }      // chỉ để hiển thị (JOIN loai_phong)
        public string TrangThai { get; set; }    // "Trống" / "Đã đủ" - read-only trên form, do check-in / thanh toán đổi
        public int SoNguoiToiDa { get; set; }    // 2 / 4 / 6 / 8
        public int SoNguoiDangO { get; set; }    // số khách đang ở phòng (tính từ chi tiết đặt phòng "Đang ở")

        // Hiển thị dạng "đang ở/tối đa", ví dụ 2/4, 1/2 (chỉ đọc, không lưu DB)
        public string NguoiO { get { return SoNguoiDangO + "/" + SoNguoiToiDa; } }
    }
}