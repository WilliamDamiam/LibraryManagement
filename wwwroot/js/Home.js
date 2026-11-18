async function loadDashboard() {
    const [totals, overdue] = await Promise.all([api('/api/thongke/tongquan'),api('/api/thongke/quahan')]);
    for (const [key,value] of Object.entries(totals)) {
        if (byId(key)) byId(key).textContent = key === 'tongTienPhat' ? money(value) : value;
    }
    const body = byId('rows');
    for (const item of overdue) addRow(body, [item.maPhieuMuon,item.hoTenDocGia,item.maCuonSach,
        item.tenDauSach,dateText(item.hanTra),tag(item.soNgayQuaHan + ' ngày','warn')]);
    if (!overdue.length) emptyRow(body,'Không có cuốn sách nào quá hạn.');
}

async function loadSachMuonNhieu() {
    const danhSach = await api('/api/thongke/sach-muon-nhieu');
    const body = byId('muonNhieuRows');

    for (const sach of danhSach) {
        addRow(body, [sach.maDauSach, sach.tenDauSach, sach.soLuotMuon]);
    }

    if (!danhSach.length) emptyRow(body, 'Chưa có lượt mượn sách.');
}

async function loadThongKeThang() {
    const [nam, thang] = input('thangThongKe').split('-').map(Number);
    if (!Number.isInteger(thang) || thang < 1 || thang > 12 ||
        !Number.isInteger(nam) || nam < 1000 || nam > 9999) {
        notice('Chọn tháng và năm hợp lệ.', 'danger', 'thongKeThangNotice');
        return;
    }

    const body = byId('thongKeThangRows');
    const button = byId('xemThongKeThang');
    button.disabled = true;
    notice('', 'danger', 'thongKeThangNotice');
    body.replaceChildren();

    try {
        const thongKe = await api('/api/thongke/theo-thang?thang=' + thang + '&nam=' + nam);
        const kyThongKe = String(thongKe.thang).padStart(2, '0') + '/' + thongKe.nam;
        addRow(body, [kyThongKe, thongKe.soPhieuMuon, thongKe.soCuonMuon,
            thongKe.soCuonTra, money(thongKe.tongTienPhat)]);
    } catch (error) {
        notice(error.message, 'danger', 'thongKeThangNotice');
    } finally {
        button.disabled = false;
    }
}

byId('thongKeThangForm').onsubmit = event => {
    event.preventDefault();
    if (!byId('xemThongKeThang').disabled) loadThongKeThang();
};

loadDashboard().catch(error => notice(error.message));
loadSachMuonNhieu().catch(error => notice(error.message, 'danger', 'muonNhieuNotice'));
loadThongKeThang();
