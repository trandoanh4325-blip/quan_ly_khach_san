<?php
declare(strict_types=1);

final class HoaDonDTO
{
    public function __construct(
        public array $phieu,
        public string $nhanVien,
        public DateTimeImmutable $ngayThanhToan,
        public array $phong,
        public array $dichVu,
        public array $phuThu,
        public ?array $khuyenMai,
        public int $tongTienPhong,
        public int $tongTienDichVu,
        public int $tongTienPhuThu,
        public int $tienGiam,
        public int $tienDaCoc,
        public int $tongTienHoaDon,
        public int $tienCanThanhToan,
    ) {}
}
