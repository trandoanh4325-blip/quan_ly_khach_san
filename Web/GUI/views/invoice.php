<!doctype html>
<html lang="vi">
<head>
  <meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Hóa đơn | Khách sạn Bình Minh</title>
  <link rel="stylesheet" href="../assets/app.css">
</head>
<body>
<div class="shell">
  <aside class="sidebar">
    <div class="brand"><span class="brand-mark">BM</span><div><strong>Bình Minh</strong><small>QUẢN LÝ KHÁCH SẠN</small></div></div>
    <div class="nav-label">NGHIỆP VỤ</div>
    <a class="nav-item" href="?tab=checkout"><span>▣</span> Lập hóa đơn</a>
    <a class="nav-item <?= $tab==='history'?'active':'' ?>" href="?tab=history"><span>◷</span> Hóa đơn đã thanh toán</a>
    <div class="side-note"><span class="live-dot"></span> Kết nối dữ liệu MySQL</div>
  </aside>
  <main class="main">
    <header class="topbar"><div><div class="eyebrow">QUẢN LÝ KHÁCH SẠN / THANH TOÁN</div><h1><?= $tab==='history'?'Hóa đơn đã thanh toán':'Lập hóa đơn' ?></h1></div><div class="top-caption">PHP · MySQL</div></header>
    <?php if($error): ?><div class="notice error"><strong>Chưa thể thực hiện</strong><span><?= e($error) ?></span></div><?php endif; ?>
    <?php if($success): ?><div class="notice success"><strong>Đã hoàn tất</strong><span><?= e($success) ?></span></div><?php endif; ?>

    <?php if($tab==='checkout'): ?>
      <section class="step-heading"><div><span class="step-number">01</span><div><h2>Thông tin thanh toán</h2><p>Chọn phiếu đang lưu trú, nhân viên và thời điểm checkout.</p></div></div><span class="badge">CHECKOUT</span></section>
      <form method="post" class="panel select-grid">
        <input type="hidden" name="csrf" value="<?= e($csrf) ?>"><input type="hidden" name="action" value="select">
        <label class="field field-wide">Phiếu đặt phòng
          <select name="ma_phieu" required><option value="">Chọn phiếu đang ở...</option>
            <?php foreach(($data['phieu']??[]) as $p): ?><option value="<?= e($p['ma_phieu']) ?>" <?= $draft['ma_phieu']===$p['ma_phieu']?'selected':'' ?>><?= e($p['ma_phieu'].' · '.$p['ten_kh'].' · nhận '.date('d/m/Y H:i',strtotime($p['ngay_checkin']))) ?></option><?php endforeach; ?>
          </select>
        </label>
        <label class="field">Nhân viên thanh toán<select name="ma_nv" required><option value="">Chọn nhân viên...</option><?php foreach(($data['nhan_vien']??[]) as $n): ?><option value="<?= e($n['ma_nv']) ?>" <?= $draft['ma_nv']===$n['ma_nv']?'selected':'' ?>><?= e($n['ho_ten'].' · '.$n['chuc_vu']) ?></option><?php endforeach; ?></select></label>
        <label class="field">Thời điểm trả phòng<input type="datetime-local" name="ngay" value="<?= e($draft['ngay']) ?>" required></label>
        <button class="btn primary align-end" type="submit">Tải thông tin phiếu <span>→</span></button>
      </form>
      <?php if($selected): ?>
        <section class="guest-strip"><div class="guest-icon">⌂</div><div><small>KHÁCH HÀNG</small><strong><?= e($selected['ten_kh']) ?></strong><span><?= e($selected['ma_kh']) ?> · Phiếu <?= e($selected['ma_phieu']) ?></span></div><div class="strip-right"><small>TIỀN CỌC</small><strong><?= money($selected['trang_thai_coc']==='Đã cọc'?$selected['tien_coc']:0) ?></strong></div></section>
        <form method="post" class="panel quick-meta"><input type="hidden" name="csrf" value="<?= e($csrf) ?>"><input type="hidden" name="action" value="update_details"><label class="field">Nhân viên thanh toán<select name="ma_nv" required><?php foreach(($data['nhan_vien']??[]) as $n): ?><option value="<?= e($n['ma_nv']) ?>" <?= $draft['ma_nv']===$n['ma_nv']?'selected':'' ?>><?= e($n['ho_ten'].' · '.$n['chuc_vu']) ?></option><?php endforeach; ?></select></label><label class="field">Thời điểm checkout<input type="datetime-local" name="ngay" value="<?= e($draft['ngay']) ?>" required></label><button class="btn secondary" type="submit">Cập nhật tính tiền</button></form>
        <section class="step-heading compact"><div><span class="step-number">02</span><div><h2>Phòng và khoản thu</h2><p>Thêm dịch vụ, phụ thu theo từng phòng trong phiếu.</p></div></div></section>
        <div class="columns">
          <div class="panel details-panel">
            <div class="panel-title"><div><h3>Phòng lưu trú</h3><span><?= count($rooms) ?> phòng trong phiếu</span></div><span class="icon-soft">⌂</span></div>
            <div class="table-wrap"><table><thead><tr><th>Phòng</th><th>Đơn giá</th><th>Trạng thái</th></tr></thead><tbody><?php foreach($rooms as $r): ?><tr><td><strong><?= e($r['ten_phong']) ?></strong><small><?= e($r['ma_phong']) ?></small></td><td><?= money($r['gia_phong']) ?></td><td><span class="status">Đang ở</span></td></tr><?php endforeach; ?></tbody></table></div>
            <div class="subhead">Thêm dịch vụ</div>
            <form method="post" class="add-row"><input type="hidden" name="csrf" value="<?= e($csrf) ?>"><input type="hidden" name="action" value="add_service">
              <select name="ma_phong" required><option value="">Phòng</option><?php foreach($rooms as $r): ?><option value="<?= e($r['ma_phong']) ?>"><?= e($r['ten_phong']) ?></option><?php endforeach; ?></select>
              <select name="ma_dv" required><option value="">Chọn dịch vụ</option><?php foreach(($data['dich_vu']??[]) as $d): ?><option value="<?= e($d['ma_dv']) ?>"><?= e($d['ten_dv'].' · '.money($d['gia_tien']).'/'.$d['don_vi_tinh']) ?></option><?php endforeach; ?></select>
              <input type="number" name="so_luong" min="1" max="10000" value="1" aria-label="Số lượng"><button class="btn secondary" type="submit">+ Thêm</button>
            </form>
            <?php if($preview&&$preview->dichVu): ?><div class="table-wrap lines"><table><thead><tr><th>Dịch vụ</th><th>Phòng</th><th>SL</th><th>Thành tiền</th><th></th></tr></thead><tbody><?php foreach($preview->dichVu as $i=>$d): ?><tr><td><?= e($d['ten_dv']) ?></td><td><?= e($d['ma_phong']) ?></td><td><?= e($d['so_luong']) ?></td><td><?= money($d['thanh_tien']) ?></td><td><form method="post"><input type="hidden" name="csrf" value="<?= e($csrf) ?>"><input type="hidden" name="action" value="remove_service"><input type="hidden" name="index" value="<?= $i ?>"><button class="remove" title="Xóa">×</button></form></td></tr><?php endforeach; ?></tbody></table></div><?php endif; ?>
            <div class="subhead">Thêm phụ thu</div>
            <form method="post" class="add-row fee-row"><input type="hidden" name="csrf" value="<?= e($csrf) ?>"><input type="hidden" name="action" value="add_fee">
              <select name="ma_phong" required><option value="">Phòng</option><?php foreach($rooms as $r): ?><option value="<?= e($r['ma_phong']) ?>"><?= e($r['ten_phong']) ?></option><?php endforeach; ?></select>
              <select name="ma_phu_thu" required><option value="">Chọn phụ thu</option><?php foreach(($data['phu_thu']??[]) as $p): ?><option value="<?= e($p['ma_phu_thu']) ?>"><?= e($p['ten_phu_thu'].' · '.money($p['don_gia']).'/'.$p['don_vi_tinh']) ?></option><?php endforeach; ?></select>
              <input type="number" name="so_luong" min="1" max="10000" value="1" aria-label="Số lượng"><input class="note-input" name="ghi_chu" maxlength="255" placeholder="Ghi chú (nếu có)"><button class="btn secondary" type="submit">+ Thêm</button>
            </form>
            <?php if($preview&&$preview->phuThu): ?><div class="table-wrap lines"><table><thead><tr><th>Phụ thu</th><th>Phòng</th><th>SL</th><th>Thành tiền</th><th></th></tr></thead><tbody><?php foreach($preview->phuThu as $i=>$p): ?><tr><td><?= e($p['ten_phu_thu']) ?><?= $p['ghi_chu']?'<small>'.e($p['ghi_chu']).'</small>':'' ?></td><td><?= e($p['ma_phong']) ?></td><td><?= e($p['so_luong']) ?></td><td><?= money($p['thanh_tien']) ?></td><td><form method="post"><input type="hidden" name="csrf" value="<?= e($csrf) ?>"><input type="hidden" name="action" value="remove_fee"><input type="hidden" name="index" value="<?= $i ?>"><button class="remove" title="Xóa">×</button></form></td></tr><?php endforeach; ?></tbody></table></div><?php endif; ?>
          </div>
          <aside class="panel summary-panel">
            <div class="panel-title"><div><h3>Tóm tắt hóa đơn</h3><span>Tự động cập nhật theo khoản thu</span></div><span class="icon-soft">≡</span></div>
            <div class="promo-box"><div><strong>Khuyến mãi</strong><small>Chỉ hiển thị ưu đãi khách đủ điều kiện</small></div><form method="post" class="promo-form"><input type="hidden" name="csrf" value="<?= e($csrf) ?>"><input type="hidden" name="action" value="promo"><select name="ma_km"><option value="">Không áp dụng</option><?php foreach($eligible as $km): ?><option value="<?= e($km['ma_km']) ?>" <?= $draft['ma_km']===$km['ma_km']?'selected':'' ?>><?= e($km['ten_km']) ?></option><?php endforeach; ?></select><button class="btn secondary" type="submit">Áp dụng</button></form><?php if($draft['ma_km']): ?><form method="post"><input type="hidden" name="csrf" value="<?= e($csrf) ?>"><input type="hidden" name="action" value="clear_promo"><button class="link-btn">Bỏ khuyến mãi</button></form><?php endif; ?></div>
            <?php if($preview): ?><div class="totals"><div><span>Tiền phòng</span><strong><?= money($preview->tongTienPhong) ?></strong></div><div><span>Dịch vụ</span><strong><?= money($preview->tongTienDichVu) ?></strong></div><div><span>Phụ thu</span><strong><?= money($preview->tongTienPhuThu) ?></strong></div><div class="discount"><span>Khuyến mãi</span><strong>− <?= money($preview->tienGiam) ?></strong></div><div><span>Đã đặt cọc</span><strong><?= money($preview->tienDaCoc) ?></strong></div><div class="total"><span>Tổng hóa đơn</span><strong><?= money($preview->tongTienHoaDon) ?></strong></div><div class="payable"><span><?= $preview->tienCanThanhToan<0?'Hoàn khách':'Cần thu' ?></span><strong><?= money(abs($preview->tienCanThanhToan)) ?></strong></div></div>
              <form method="post" onsubmit="return confirm('Xác nhận đã thu hoặc hoàn tiền và checkout toàn bộ phòng?')"><input type="hidden" name="csrf" value="<?= e($csrf) ?>"><input type="hidden" name="action" value="checkout"><button class="btn primary pay-button" type="submit">Xác nhận thanh toán <span>→</span></button></form>
            <?php else: ?><div class="empty-summary"><span>▤</span><strong>Chưa có dữ liệu hóa đơn</strong><p>Chọn một phiếu lưu trú để bắt đầu tính tiền.</p></div><?php endif; ?>
            <p class="summary-hint">Số tiền được tính lại tại thời điểm xác nhận. Dữ liệu giá lấy trực tiếp từ danh mục hiện hành.</p>
          </aside>
        </div>
      <?php endif; ?>
    <?php else: ?>
      <section class="history-toolbar"><div><h2>Tra cứu hóa đơn</h2><p>Tối đa 100 hóa đơn mới nhất. Chọn một dòng để xem chi tiết.</p></div><form method="get" class="search"><input type="hidden" name="tab" value="history"><input name="q" value="<?= e($query) ?>" placeholder="Mã hóa đơn, phiếu hoặc khách hàng"><button class="btn secondary">Tìm kiếm</button></form></section>
      <section class="panel history-panel"><div class="table-wrap"><table><thead><tr><th>Mã hóa đơn</th><th>Khách hàng</th><th>Thời gian</th><th>Tổng hóa đơn</th><th>Đã cọc</th><th>Thu / hoàn</th><th>Chi tiết</th></tr></thead><tbody>
      <?php foreach($history as $h): ?><tr><td><strong><?= e($h['ma_hoa_don']) ?></strong><small>Phiếu <?= e($h['ma_phieu']) ?></small></td><td><?= e($h['ten_kh']) ?><small>NV: <?= e($h['ten_nv']) ?></small></td><td><?= e(date('d/m/Y H:i',strtotime($h['ngay_thanh_toan']))) ?></td><td><?= money($h['tong_tien_hoa_don']) ?></td><td><?= money($h['tien_da_coc']) ?></td><td><?= (int)$h['tien_can_thanh_toan']<0?'Hoàn ':'' ?><?= money(abs((int)$h['tien_can_thanh_toan'])) ?></td><td><a class="details-link" href="?tab=history&amp;invoice=<?= rawurlencode($h['ma_hoa_don']) ?>">Xem hóa đơn ↗</a></td></tr><?php endforeach; ?>
      <?php if(!$history): ?><tr><td colspan="7" class="no-results">Không tìm thấy hóa đơn phù hợp.</td></tr><?php endif; ?></tbody></table></div></section>
      <?php if(isset($_GET['invoice'])): ?>
        <?php if(!$detail): ?><div class="notice error"><strong>Không tìm thấy</strong><span>Hóa đơn không tồn tại hoặc đã bị xóa.</span></div><?php else: ?>
          <section class="panel invoice-detail" id="invoice"><div class="detail-top"><div><span class="badge">ĐÃ THANH TOÁN</span><h2>Hóa đơn <?= e($detail['ma_hoa_don']) ?></h2><p>Phiếu <?= e($detail['ma_phieu']) ?> · <?= e($detail['ten_kh']) ?> · Nhân viên <?= e($detail['ten_nv']) ?></p></div><button class="btn secondary" onclick="window.print()">In hóa đơn</button></div>
            <div class="detail-grid"><div><small>THỜI GIAN</small><strong><?= e(date('d/m/Y H:i',strtotime($detail['ngay_thanh_toan']))) ?></strong></div><div><small>KHUYẾN MÃI</small><strong><?= e($detail['ten_km']?:'Không áp dụng') ?></strong></div></div>
            <?php foreach([['Phòng','phong','ten_phong','thanh_tien'],['Dịch vụ','dich_vu','ten_dv','thanh_tien'],['Phụ thu','phu_thu','ten_phu_thu','thanh_tien']] as [$label,$key,$name,$amount]): ?><h3 class="detail-section-title"><?= $label ?></h3><div class="table-wrap"><table><thead><tr><th>Khoản mục</th><th>Phòng</th><th>Số lượng / thời gian</th><th>Đơn giá</th><th>Thành tiền</th></tr></thead><tbody><?php foreach($detail[$key] as $line): ?><tr><td><?= e($line[$name]) ?><?= !empty($line['ghi_chu'])?'<small>'.e($line['ghi_chu']).'</small>':'' ?></td><td><?= e($line['ma_phong']) ?></td><td><?= $key==='phong'?((int)$line['so_ngay_o']>0?e($line['so_ngay_o']).' ngày':e($line['so_gio_o']).' giờ'):e($line['so_luong']) ?></td><td><?= money($key==='phong'?$line['gia_phong']:($line['don_gia_su_dung']??$line['don_gia'])) ?></td><td><?= money($line[$amount]) ?></td></tr><?php endforeach; ?><?php if(!$detail[$key]): ?><tr><td colspan="5" class="muted">Không có khoản mục.</td></tr><?php endif; ?></tbody></table></div><?php endforeach; ?>
            <div class="detail-total"><div><span>Tiền phòng</span><strong><?= money($detail['tong_tien_phong']) ?></strong></div><div><span>Dịch vụ</span><strong><?= money($detail['tong_tien_dich_vu']) ?></strong></div><div><span>Phụ thu</span><strong><?= money($detail['tong_tien_phu_thu']) ?></strong></div><div><span>Giảm giá</span><strong>− <?= money($detail['tien_giam']) ?></strong></div><div><span>Tiền đã cọc</span><strong><?= money($detail['tien_da_coc']) ?></strong></div><div class="grand-total"><span>Tổng hóa đơn</span><strong><?= money($detail['tong_tien_hoa_don']) ?></strong></div><div><span><?= (int)$detail['tien_can_thanh_toan']<0?'Hoàn khách':'Đã thu thêm' ?></span><strong><?= money(abs((int)$detail['tien_can_thanh_toan'])) ?></strong></div></div>
          </section>
        <?php endif; ?>
      <?php endif; ?>
    <?php endif; ?>
    <footer>Hệ thống thanh toán khách sạn <span>·</span> Dữ liệu hóa đơn được lưu trong MySQL</footer>
  </main>
</div>
</body></html>
