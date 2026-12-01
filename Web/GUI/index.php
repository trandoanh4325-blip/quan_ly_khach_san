<?php
declare(strict_types=1);
session_start();
date_default_timezone_set('Asia/Ho_Chi_Minh');
require_once __DIR__ . '/../BUS/HoaDonBUS.php';

function e(mixed $value): string { return htmlspecialchars((string)$value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8'); }
function money(mixed $value): string { return number_format((float)$value, 0, ',', '.') . ' ₫'; }
function go(string $query=''): never { header('Location: index.php'.$query); exit; }

if (!isset($_SESSION['csrf'])) $_SESSION['csrf']=bin2hex(random_bytes(32));
if (!isset($_SESSION['draft'])) $_SESSION['draft']=['ma_phieu'=>'','ma_nv'=>'','ngay'=>date('Y-m-d\TH:i'),'ma_km'=>'','dich_vu'=>[],'phu_thu'=>[]];
$draft=&$_SESSION['draft']; $flash=$_SESSION['flash']??null; unset($_SESSION['flash']);
$bus=new HoaDonBUS(); $error=''; $success=''; $preview=null; $data=[];

try {
    $data=$bus->duLieuChung();
    if ($_SERVER['REQUEST_METHOD']==='POST') {
        if (!hash_equals($_SESSION['csrf'],(string)($_POST['csrf']??''))) throw new RuntimeException('Phiếu thao tác đã hết hạn. Hãy tải lại trang.');
        $action=(string)($_POST['action']??'');
        if($action==='select'){
            $ma=(string)($_POST['ma_phieu']??'');$p=$bus->phieu($ma);
            if(!$p)throw new RuntimeException('Vui lòng chọn phiếu đang ở hợp lệ.');
            $draft['ma_phieu']=$ma;$draft['ma_nv']=(string)($_POST['ma_nv']??'')?:$p['ma_nv'];$draft['ngay']=(string)($_POST['ngay']??date('Y-m-d\TH:i'));$draft['ma_km']='';$draft['dich_vu']=[];$draft['phu_thu']=[];
        } elseif($action==='update_details'){
            $draft['ma_nv']=(string)($_POST['ma_nv']??'');$draft['ngay']=(string)($_POST['ngay']??'');
        } elseif($action==='add_service'){
            $qty=(int)($_POST['so_luong']??0);if($qty<1||$qty>10000)throw new RuntimeException('Số lượng dịch vụ phải từ 1 đến 10.000.');
            $room=(string)($_POST['ma_phong']??'');$id=(string)($_POST['ma_dv']??'');$found=false;
            foreach($draft['dich_vu'] as &$line)if($line['ma_phong']===$room&&$line['ma_dv']===$id){if($line['so_luong']+$qty>10000)throw new RuntimeException('Tổng số lượng một dịch vụ không được vượt 10.000.');$line['so_luong']+=$qty;$found=true;break;}unset($line);
            if(!$found)$draft['dich_vu'][]=['ma_phong'=>$room,'ma_dv'=>$id,'so_luong'=>$qty];
        } elseif($action==='add_fee'){
            $qty=(int)($_POST['so_luong']??0);$note=trim((string)($_POST['ghi_chu']??''));if($qty<1||$qty>10000||mb_strlen($note)>255)throw new RuntimeException('Số lượng phụ thu phải từ 1 đến 10.000 và ghi chú tối đa 255 ký tự.');
            $room=(string)($_POST['ma_phong']??'');$id=(string)($_POST['ma_phu_thu']??'');$found=false;
            foreach($draft['phu_thu'] as &$line)if($line['ma_phong']===$room&&$line['ma_phu_thu']===$id){if($line['so_luong']+$qty>10000)throw new RuntimeException('Tổng số lượng một phụ thu không được vượt 10.000.');$line['so_luong']+=$qty;$line['ghi_chu']=$note;$found=true;break;}unset($line);
            if(!$found)$draft['phu_thu'][]=['ma_phong'=>$room,'ma_phu_thu'=>$id,'so_luong'=>$qty,'ghi_chu'=>$note];
        } elseif($action==='remove_service'||$action==='remove_fee'){
            $key=$action==='remove_service'?'dich_vu':'phu_thu';$idx=filter_var($_POST['index']??null,FILTER_VALIDATE_INT);if($idx!==false&&isset($draft[$key][$idx]))array_splice($draft[$key],$idx,1);
        } elseif($action==='promo'){
            $draft['ma_km']=(string)($_POST['ma_km']??'');
        } elseif($action==='clear_promo'){
            $draft['ma_km']='';
        } elseif($action==='checkout'){
            $preview=$bus->tinh($draft['ma_phieu'],$draft['ma_nv'],$draft['ngay'],$draft['dich_vu'],$draft['phu_thu'],$draft['ma_km']?:null);
            $maHD=$bus->thanhToan($preview,$draft['ma_phieu'],$preview->dichVu,$preview->phuThu);
            $_SESSION['flash']=['type'=>'success','text'=>'Thanh toán và checkout thành công. Mã hóa đơn: '.$maHD];
            $_SESSION['draft']=['ma_phieu'=>'','ma_nv'=>'','ngay'=>date('Y-m-d\TH:i'),'ma_km'=>'','dich_vu'=>[],'phu_thu'=>[]];
            go('?tab=history&invoice='.rawurlencode($maHD));
        }
        if($draft['ma_phieu']!=='')$preview=$bus->tinh($draft['ma_phieu'],$draft['ma_nv'],$draft['ngay'],$draft['dich_vu'],$draft['phu_thu'],$draft['ma_km']?:null);
        go('?tab=checkout');
    }
    if($flash){if(($flash['type']??'')==='success')$success=$flash['text'];else $error=$flash['text'];}
    if($draft['ma_phieu']!==''){
        try{$preview=$bus->tinh($draft['ma_phieu'],$draft['ma_nv'],$draft['ngay'],$draft['dich_vu'],$draft['phu_thu'],$draft['ma_km']?:null);}
        catch(Throwable $ex){$error=$error?:$ex->getMessage();}
    }
} catch(Throwable $ex) { $error=$ex->getMessage(); }

$tab=(string)($_GET['tab']??'checkout');$tab=$tab==='history'?'history':'checkout';
$query=trim((string)($_GET['q']??''));$history=[];$detail=null;
if($tab==='history'&&!$error){try{$history=$bus->lichSu($query);if(isset($_GET['invoice']))$detail=$bus->chiTiet((string)$_GET['invoice']);}catch(Throwable $ex){$error=$ex->getMessage();}}
$selected=$draft['ma_phieu']!==''?($bus->phieu($draft['ma_phieu'])??null):null;
$rooms=$selected?$bus->phong($selected['ma_phieu']):[];
$eligible=[];if($selected){try{$eligible=$bus->khuyenMaiHopLe($selected,new DateTimeImmutable($draft['ngay']));}catch(Throwable){}}
$csrf=$_SESSION['csrf'];
require __DIR__ . '/views/invoice.php';
