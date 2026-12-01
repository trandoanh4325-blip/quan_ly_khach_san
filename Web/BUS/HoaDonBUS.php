<?php
declare(strict_types=1);

require_once __DIR__ . '/../DAO/HoaDonDAO.php';
require_once __DIR__ . '/../DTO/HoaDonDTO.php';

final class HoaDonBUS
{
    private const MAX_MONEY = 999999999999999;
    private HoaDonDAO $dao;

    public function __construct() { $this->dao = new HoaDonDAO(db()); }
    public function duLieuChung(): array
    {
        return ['phieu'=>$this->dao->phieuChuaThanhToan(),'nhan_vien'=>$this->dao->nhanVien(),
            'dich_vu'=>$this->dao->dichVu(),'phu_thu'=>$this->dao->phuThu(),'tham_so'=>$this->dao->thamSo()];
    }
    public function phieu(string $ma): ?array { return $this->dao->phieu($ma); }
    public function phong(string $ma): array { return $this->dao->phong($ma); }
    public function khuyenMaiHopLe(array $phieu, DateTimeImmutable $ngay): array
    {
        return $this->dao->khuyenMaiHopLe($phieu,$ngay->format('Y-m-d'));
    }
    public function tinh(string $maPhieu,string $maNV,string $ngay,array $dvInput,array $ptInput,?string $maKM): HoaDonDTO
    {
        $phieu=$this->dao->phieu($maPhieu);
        if (!$phieu) throw new RuntimeException('Phiếu đặt phòng không còn tồn tại.');
        $ngayTT=$this->parseDate($ngay);
        $checkin=new DateTimeImmutable($phieu['ngay_checkin']);
        if ($ngayTT < $checkin || $ngayTT > new DateTimeImmutable('+1 minute')) throw new RuntimeException('Giờ thanh toán phải từ giờ nhận phòng đến hiện tại.');
        if (!$this->nhanVienTonTai($maNV)) throw new RuntimeException('Vui lòng chọn nhân viên thanh toán hợp lệ.');
        $thamSo=$this->dao->thamSo();
        $phutMien=max(0,min(59,(int)($thamSo['so_phut_le_mien']??15)));
        $gioTra=(string)($thamSo['gio_tra_phong']??'12:00');
        $rooms=$this->dao->phong($maPhieu);
        if (!$rooms) throw new RuntimeException('Phiếu chưa có phòng để thanh toán.');
        $roomMap=[];$phong=[];$sumRoom=0;
        foreach($rooms as $r){
            if($r['trang_thai']!=='Đang ở') throw new RuntimeException('Phiếu có phòng đã checkout. Vui lòng kiểm tra lại dữ liệu.');
            $roomMap[$r['ma_phong']]=$r;
            [$days,$hours]=$this->tinhThoiGian($checkin,$ngayTT,(int)$phieu['o_theo_gio'],$phutMien,$gioTra);
            $units=$days>0?$days:$hours;$price=(int)$r['gia_phong'];$total=$this->multiplyMoney($price,$units);
            $r['so_ngay_o']=$days;$r['so_gio_o']=$hours;$r['thanh_tien']=$total;$phong[]=$r;$this->addMoney($sumRoom,$total);
        }
        $services=$this->dao->dichVu();$serviceMap=[];foreach($services as $x)$serviceMap[$x['ma_dv']]=$x;
        $dichVu=[];$sumDv=0;$seen=[];
        foreach($dvInput as $d){
            $room=(string)($d['ma_phong']??'');$id=(string)($d['ma_dv']??'');$qty=$this->qty($d['so_luong']??0);
            if(!isset($roomMap[$room],$serviceMap[$id])||$qty<1)throw new RuntimeException('Chi tiết dịch vụ không hợp lệ.');
            $key=$room.'|'.$id;if(isset($seen[$key]))throw new RuntimeException('Dịch vụ bị trùng phòng/dịch vụ.');$seen[$key]=true;
            $price=(int)$serviceMap[$id]['gia_tien'];$line=['ma_phong'=>$room,'ten_phong'=>$roomMap[$room]['ten_phong'],'ma_dv'=>$id,'ten_dv'=>$serviceMap[$id]['ten_dv'],'don_vi_tinh'=>$serviceMap[$id]['don_vi_tinh'],'so_luong'=>$qty,'don_gia'=>$price,'thanh_tien'=>$qty*$price];
            $dichVu[]=$line;$this->addMoney($sumDv,$line['thanh_tien']);
        }
        $fees=$this->dao->phuThu();$feeMap=[];foreach($fees as $x)$feeMap[$x['ma_phu_thu']]=$x;
        $phuThu=[];$sumPt=0;$seen=[];
        foreach($ptInput as $p){
            $room=(string)($p['ma_phong']??'');$id=(string)($p['ma_phu_thu']??'');$qty=$this->qty($p['so_luong']??0);$note=trim((string)($p['ghi_chu']??''));
            if(!isset($roomMap[$room],$feeMap[$id])||$qty<1||mb_strlen($note)>255)throw new RuntimeException('Chi tiết phụ thu không hợp lệ.');
            $key=$room.'|'.$id;if(isset($seen[$key]))throw new RuntimeException('Phụ thu bị trùng phòng/phụ thu.');$seen[$key]=true;
            $price=(int)$feeMap[$id]['don_gia'];$line=['ma_phong'=>$room,'ten_phong'=>$roomMap[$room]['ten_phong'],'ma_phu_thu'=>$id,'ten_phu_thu'=>$feeMap[$id]['ten_phu_thu'],'don_vi_tinh'=>$feeMap[$id]['don_vi_tinh'],'so_luong'=>$qty,'don_gia'=>$price,'thanh_tien'=>$qty*$price,'ghi_chu'=>$note];
            $phuThu[]=$line;$this->addMoney($sumPt,$line['thanh_tien']);
        }
        $km=null;$discount=0;
        if($maKM){
            $eligible=$this->dao->khuyenMaiHopLe($phieu,$ngayTT->format('Y-m-d'));
            foreach($eligible as $item)if($item['ma_km']===$maKM)$km=$item;
            if(!$km)throw new RuntimeException('Khuyến mãi hết hạn, đã dùng hoặc khách chưa đủ điều kiện.');
            $before=$sumRoom;$this->addMoney($before,$sumDv);$this->addMoney($before,$sumPt);
            $discount=$this->tinhGiam($km,$before);
        }
        $deposit=$phieu['trang_thai_coc']==='Đã cọc'?(int)$phieu['tien_coc']:0;
        $invoice=$sumRoom;$this->addMoney($invoice,$sumDv);$this->addMoney($invoice,$sumPt);$invoice-=$discount;
        return new HoaDonDTO($phieu,$maNV,$ngayTT,$phong,$dichVu,$phuThu,$km,$sumRoom,$sumDv,$sumPt,$discount,$deposit,$invoice,$invoice-$deposit);
    }
    public function thanhToan(HoaDonDTO $hoaDon,string $maPhieu,array $dichVu,array $phuThu): string
    { return $this->dao->luuHoaDon($hoaDon,$maPhieu,$dichVu,$phuThu); }
    public function lichSu(string $q=''): array { return $this->dao->lichSu($q); }
    public function chiTiet(string $ma): ?array { return $this->dao->chiTietHoaDon($ma); }

    private function nhanVienTonTai(string $ma): bool
    { $q=db()->prepare('SELECT 1 FROM nhan_vien WHERE ma_nv=?');$q->execute([$ma]);return(bool)$q->fetchColumn(); }
    private function qty(mixed $value): int
    { if(filter_var($value,FILTER_VALIDATE_INT)===false)return 0;$n=(int)$value;return $n>0&&$n<=10000?$n:0; }
    private function multiplyMoney(int $unit,int $qty): int
    { if($unit<0||$qty<0||($unit>0&&$qty>intdiv(self::MAX_MONEY,$unit)))throw new RuntimeException('Số tiền vượt giới hạn lưu trữ (15 chữ số).');return $unit*$qty; }
    private function addMoney(int &$sum,int $amount): void
    { if($amount<0||$sum>self::MAX_MONEY-$amount)throw new RuntimeException('Số tiền vượt giới hạn lưu trữ (15 chữ số).');$sum+=$amount; }
    private function tinhGiam(array $km,int $tong): int
    {
        $value=(string)$km['gia_tri_giam'];
        if(!preg_match('/^(\d+)(?:\.(\d{1,2}))?$/',$value,$parts))throw new RuntimeException('Giá trị khuyến mãi không hợp lệ.');
        $whole=(int)$parts[1];$fraction=(int)str_pad($parts[2]??'',2,'0');
        if($km['loai_giam']==='Phần trăm'){
            $basis=$whole*100+$fraction;if($basis<0||$basis>10000)throw new RuntimeException('Giá trị khuyến mãi không hợp lệ.');
            $quotient=intdiv($tong,10000);$remainder=$tong%10000;
            return min($tong,$quotient*$basis+intdiv($remainder*$basis+5000,10000));
        }
        if($km['loai_giam']!=='Số tiền'||$fraction!==0||$whole>self::MAX_MONEY)throw new RuntimeException('Giá trị khuyến mãi không hợp lệ.');
        return min($tong,$whole);
    }
    private function parseDate(string $value): DateTimeImmutable
    { try{return new DateTimeImmutable($value);}catch(Throwable){throw new RuntimeException('Ngày thanh toán không hợp lệ.');} }
    private function tinhThoiGian(DateTimeImmutable $checkin,DateTimeImmutable $checkout,int $theoGio,int $phutMien,string $gioTra): array
    {
        if($checkout<$checkin)throw new RuntimeException('Giờ trả phòng phải từ giờ nhận phòng trở đi.');
        if($theoGio===1){$minutes=($checkout->getTimestamp()-$checkin->getTimestamp())/60;$hours=(int)floor($minutes/60);if($minutes-$hours*60>$phutMien)$hours++;return[0,max(1,$hours)];}
        $days=(int)$checkin->setTime(0,0)->diff($checkout->setTime(0,0))->format('%r%a');
        $cutoff=$checkout->setTime((int)substr($gioTra,0,2),(int)substr($gioTra,3,2))->modify("+{$phutMien} minutes");
        if($checkout>$cutoff)$days++;
        return[max(1,$days),0];
    }
}
