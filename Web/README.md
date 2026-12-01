# Web hóa đơn PHP

Giao diện web cho nghiệp vụ hóa đơn hiện có, kết nối trực tiếp CSDL MySQL `qlks` và dùng lại dữ liệu trong `Database/qlks.sql`. Mã nguồn PHP giữ cách chia lớp của ứng dụng: `DAO` truy vấn CSDL, `BUS` xử lý nghiệp vụ, `DTO` chứa hóa đơn tính trước, `GUI` nhận thao tác và hiển thị.

## Chạy bằng XAMPP

1. Khởi động Apache và MySQL.
2. Import `Database/qlks.sql` vào MySQL nếu chưa có CSDL `qlks`.
3. Mở `http://localhost/QLKS/Web/GUI/` (đặt repo trong `htdocs/QLKS`) hoặc trỏ Apache document root vào thư mục `Web/GUI`.
4. Mặc định kết nối giống dự án C#: `127.0.0.1:3306`, database `qlks`, user `root`, mật khẩu rỗng. Có thể ghi đè bằng các biến môi trường `QLKS_DB_HOST`, `QLKS_DB_PORT`, `QLKS_DB_NAME`, `QLKS_DB_USER`, `QLKS_DB_PASS`.

PHP 8.2 trở lên cần bật `pdo_mysql` và `mbstring`. Không cần Composer hay thư viện ngoài.

## Luồng hỗ trợ

- Chọn phiếu còn phòng đang lưu trú và nhân viên thanh toán.
- Tính tiền phòng theo giờ/ngày, tham số giờ trả phòng và số phút miễn từ bảng `tham_so`.
- Gắn dịch vụ và phụ thu vào từng phòng, sửa số lượng bằng cách xóa và thêm lại; giá được lấy lại từ danh mục trong CSDL.
- Chỉ đưa ra khuyến mãi còn hạn, đạt ngưỡng khách hàng và chưa được khách dùng.
- Tính cọc, giảm giá, số cần thu hoặc hoàn; xác nhận sẽ ghi hóa đơn, chi tiết và checkout phòng trong một transaction.
- Tra cứu tối đa 100 hóa đơn mới nhất, xem chi tiết và in từ trình duyệt.

Trang này không đăng nhập thay cho hệ thống nhân viên; nhân viên thanh toán được chọn từ bảng `nhan_vien`.
