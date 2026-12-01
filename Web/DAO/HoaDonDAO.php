<?php
declare(strict_types=1);

require_once __DIR__ . '/../config/database.php';

final class HoaDonDAO
{
    public function __construct(private readonly PDO $pdo) {}

    public function thamSo(): array
    {
        return $this->pdo->query('SELECT ten_tham_so, gia_tri FROM tham_so')->fetchAll(PDO::FETCH_KEY_PAIR);
    }

    public function nhanVien(): array
    {
        return $this->pdo->query('SELECT ma_nv, ho_ten, chuc_vu FROM nhan_vien ORDER BY ho_ten')->fetchAll();
    }

    public function phieuChuaThanhToan(): array
    {
        return $this->pdo->query("SELECT p.ma_phieu, p.ma_kh, k.ho_ten AS ten_kh, p.ma_nv, n.ho_ten AS ten_nv,
            p.ngay_checkin, p.tien_coc, p.trang_thai_coc, p.o_theo_gio
            FROM phieu_dat_phong p
            JOIN khach_hang k ON k.ma_kh=p.ma_kh
            JOIN nhan_vien n ON n.ma_nv=p.ma_nv
            WHERE NOT EXISTS (SELECT 1 FROM hoa_don h WHERE h.ma_phieu=p.ma_phieu)
              AND EXISTS (SELECT 1 FROM chi_tiet_dat_phong c WHERE c.ma_phieu=p.ma_phieu AND c.trang_thai='Đang ở')
            ORDER BY p.ngay_checkin DESC, p.ma_phieu")->fetchAll();
    }

    public function phieu(string $ma, bool $lock = false): ?array
    {
        $sql = "SELECT p.*, k.ho_ten AS ten_kh, k.tong_thu, k.so_luot_toi,
            n.ho_ten AS ten_nv
            FROM phieu_dat_phong p JOIN khach_hang k ON k.ma_kh=p.ma_kh
            JOIN nhan_vien n ON n.ma_nv=p.ma_nv WHERE p.ma_phieu=?" . ($lock ? ' FOR UPDATE' : '');
        $q = $this->pdo->prepare($sql); $q->execute([$ma]);
        return $q->fetch() ?: null;
    }

    public function phong(string $maPhieu, bool $lock = false): array
    {
        $sql = "SELECT c.ma_phieu,c.ma_phong,ph.ten_phong,c.gia_phong,c.trang_thai,
            c.so_ngay_o,c.so_gio_o,c.thanh_tien
            FROM chi_tiet_dat_phong c JOIN phong ph ON ph.ma_phong=c.ma_phong
            WHERE c.ma_phieu=? ORDER BY c.ma_phong" . ($lock ? ' FOR UPDATE' : '');
        $q = $this->pdo->prepare($sql); $q->execute([$maPhieu]);
        return $q->fetchAll();
    }

    public function dichVu(): array
    {
        return $this->pdo->query('SELECT ma_dv,ten_dv,gia_tien,don_vi_tinh FROM dich_vu ORDER BY ten_dv')->fetchAll();
    }

    public function phuThu(): array
    {
        return $this->pdo->query("SELECT t.ma_phu_thu,t.ten_phu_thu,s.gia_ban AS don_gia,s.don_vi_tinh
            FROM phu_thu t JOIN san_pham s ON s.ma_sp=t.ma_sp ORDER BY t.ten_phu_thu")->fetchAll();
    }

    public function khuyenMaiHopLe(array $phieu, string $ngay): array
    {
        $q = $this->pdo->prepare("SELECT km.* FROM khuyen_mai km
            WHERE ? BETWEEN km.ngay_bat_dau AND km.ngay_ket_thuc
              AND km.tong_thu_toi_thieu <= ? AND km.so_luot_toi_toi_thieu <= ?
              AND NOT EXISTS (SELECT 1 FROM hoa_don h WHERE h.ma_kh=? AND h.ma_km=km.ma_km)
            ORDER BY km.ten_km");
        $q->execute([$ngay, $phieu['tong_thu'], $phieu['so_luot_toi'], $phieu['ma_kh']]);
        return $q->fetchAll();
    }

    public function luuHoaDon(HoaDonDTO $h, string $maPhieu, array $dichVu, array $phuThu): string
    {
        $this->pdo->beginTransaction();
        try {
            $phieu = $this->phieu($maPhieu, true);
            if (!$phieu) throw new RuntimeException('Phiếu đặt phòng không còn tồn tại.');
            $q = $this->pdo->prepare('SELECT ma_hoa_don FROM hoa_don WHERE ma_phieu=?');
            $q->execute([$maPhieu]);
            if ($q->fetch()) throw new RuntimeException('Phiếu này đã có hóa đơn. Hãy tải lại danh sách.');
            $phong = $this->phong($maPhieu, true);
            if (!$phong) throw new RuntimeException('Phiếu chưa có phòng để thanh toán.');

            $maHoaDon = $this->maMoi('HD', 'hoa_don', 'ma_hoa_don');
            $q = $this->pdo->prepare("INSERT INTO hoa_don
                (ma_hoa_don,ma_phieu,ma_kh,ma_nv,ngay_thanh_toan,ma_km,tien_da_coc,tien_giam,
                 tong_tien_phong,tong_tien_dich_vu,tong_tien_phu_thu,tong_tien_hoa_don,tien_can_thanh_toan)
                VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?)");
            $q->execute([$maHoaDon,$maPhieu,$phieu['ma_kh'],$h->nhanVien,$h->ngayThanhToan->format('Y-m-d H:i:s'),
                $h->khuyenMai['ma_km'] ?? null,$h->tienDaCoc,$h->tienGiam,$h->tongTienPhong,$h->tongTienDichVu,
                $h->tongTienPhuThu,$h->tongTienHoaDon,$h->tienCanThanhToan]);

            $insertDv = $this->pdo->prepare('INSERT INTO chi_tiet_su_dung_dich_vu VALUES (?,?,?,?,?,?)');
            foreach ($dichVu as $d) $insertDv->execute([$maHoaDon,$d['ma_phong'],$d['ma_dv'],$d['so_luong'],$d['don_gia'],$d['thanh_tien']]);
            $insertPt = $this->pdo->prepare('INSERT INTO chi_tiet_phu_thu VALUES (?,?,?,?,?,?,?)');
            foreach ($phuThu as $p) $insertPt->execute([$maHoaDon,$p['ma_phong'],$p['ma_phu_thu'],$p['so_luong'],$p['don_gia'],$p['thanh_tien'],$p['ghi_chu']]);

            $update = $this->pdo->prepare("UPDATE chi_tiet_dat_phong SET ngay_gio_checkout=?,trang_thai='Đã checkout',so_ngay_o=?,so_gio_o=?,thanh_tien=? WHERE ma_phieu=? AND ma_phong=? AND trang_thai='Đang ở'");
            foreach ($h->phong as $p) {
                $update->execute([$h->ngayThanhToan->format('Y-m-d H:i:s'),$p['so_ngay_o'],$p['so_gio_o'],$p['thanh_tien'],$maPhieu,$p['ma_phong']]);
                if ($update->rowCount() !== 1) throw new RuntimeException('Trạng thái phòng đã thay đổi. Vui lòng tải lại phiếu.');
                $q = $this->pdo->prepare("SELECT ma_phong FROM chi_tiet_dat_phong WHERE ma_phong=? AND trang_thai='Đang ở' LIMIT 1");
                $q->execute([$p['ma_phong']]);
                $trangThai = $q->fetch() ? 'Đã đủ' : 'Trống';
                $q = $this->pdo->prepare('UPDATE phong SET trang_thai=? WHERE ma_phong=?'); $q->execute([$trangThai,$p['ma_phong']]);
                $q = $this->pdo->prepare('SELECT ma_loai FROM phong WHERE ma_phong=?'); $q->execute([$p['ma_phong']]);
                $maLoai = $q->fetchColumn();
                $q = $this->pdo->prepare("UPDATE loai_phong SET tong_so_phong=(SELECT COUNT(*) FROM phong WHERE ma_loai=?),
                    so_luong_dang_co=(SELECT COUNT(*) FROM phong WHERE ma_loai=? AND trang_thai='Trống') WHERE ma_loai=?");
                $q->execute([$maLoai,$maLoai,$maLoai]);
            }
            $q = $this->pdo->prepare('UPDATE khach_hang SET tong_thu=tong_thu+?,so_luot_toi=so_luot_toi+1 WHERE ma_kh=?');
            $q->execute([$h->tongTienHoaDon,$phieu['ma_kh']]);
            $this->pdo->commit();
            return $maHoaDon;
        } catch (Throwable $e) {
            if ($this->pdo->inTransaction()) $this->pdo->rollBack();
            throw $e;
        }
    }

    public function lichSu(string $tuKhoa = ''): array
    {
        $sql = "SELECT h.*,k.ho_ten AS ten_kh,n.ho_ten AS ten_nv FROM hoa_don h
            JOIN khach_hang k ON k.ma_kh=h.ma_kh JOIN nhan_vien n ON n.ma_nv=h.ma_nv";
        $params = [];
        if ($tuKhoa !== '') { $sql .= ' WHERE h.ma_hoa_don LIKE ? OR h.ma_phieu LIKE ? OR k.ho_ten LIKE ?'; $like='%'.$tuKhoa.'%'; $params=[$like,$like,$like]; }
        $sql .= ' ORDER BY h.ngay_thanh_toan DESC,h.ma_hoa_don DESC LIMIT 100';
        $q=$this->pdo->prepare($sql); $q->execute($params); return $q->fetchAll();
    }

    public function chiTietHoaDon(string $ma): ?array
    {
        $q=$this->pdo->prepare('SELECT h.*,k.ho_ten AS ten_kh,n.ho_ten AS ten_nv,km.ten_km FROM hoa_don h JOIN khach_hang k ON k.ma_kh=h.ma_kh JOIN nhan_vien n ON n.ma_nv=h.ma_nv LEFT JOIN khuyen_mai km ON km.ma_km=h.ma_km WHERE h.ma_hoa_don=?');
        $q->execute([$ma]); $hd=$q->fetch(); if (!$hd) return null;
        $q=$this->pdo->prepare("SELECT c.*,p.ten_phong FROM chi_tiet_dat_phong c JOIN phong p ON p.ma_phong=c.ma_phong WHERE c.ma_phieu=? ORDER BY c.ma_phong"); $q->execute([$hd['ma_phieu']]); $hd['phong']=$q->fetchAll();
        $q=$this->pdo->prepare('SELECT c.*,p.ten_phong,d.ten_dv FROM chi_tiet_su_dung_dich_vu c JOIN phong p ON p.ma_phong=c.ma_phong JOIN dich_vu d ON d.ma_dv=c.ma_dv WHERE c.ma_hoa_don=?'); $q->execute([$ma]); $hd['dich_vu']=$q->fetchAll();
        $q=$this->pdo->prepare('SELECT c.*,p.ten_phong,t.ten_phu_thu FROM chi_tiet_phu_thu c JOIN phong p ON p.ma_phong=c.ma_phong JOIN phu_thu t ON t.ma_phu_thu=c.ma_phu_thu WHERE c.ma_hoa_don=?'); $q->execute([$ma]); $hd['phu_thu']=$q->fetchAll();
        return $hd;
    }

    private function maMoi(string $prefix,string $table,string $column): string
    {
        $q=$this->pdo->prepare("SELECT COALESCE(MAX(CAST(SUBSTRING({$column},3) AS UNSIGNED)),0)+1 FROM {$table} WHERE {$column} LIKE ?");
        $q->execute([$prefix.'%']); return $prefix.str_pad((string)$q->fetchColumn(),3,'0',STR_PAD_LEFT);
    }
}
