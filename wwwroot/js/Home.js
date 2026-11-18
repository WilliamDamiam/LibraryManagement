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
loadDashboard().catch(error => notice(error.message));
