function daysLate(deadline, returned) {
    // So sánh ngày lịch, bỏ phần giờ. Phiếu chưa trả dùng ngày hiện tại.
    const today = new Date();
    const end = returned ? Date.parse(returned.slice(0,10)) :
        Date.UTC(today.getFullYear(), today.getMonth(), today.getDate());
    return Math.max(0, Math.round((end - Date.parse(deadline.slice(0,10))) / 86400000));
}

async function loanDetail(id, reload) {
    const loan = await api(apiPath + '/' + id);
    showDetail('Phiếu mượn #' + id);
    const body = byId('detailBody');
    body.append(element('h3',loan.hoTenDocGia,'h5'),
        element('p','Ngày mượn: ' + dateText(loan.ngayMuon) + '  ·  Hạn trả: ' + dateText(loan.hanTra),'text-muted'));
    const wrap = element('div', null, 'table-responsive');
    const table = element('table', null, 'table');
    const head = table.createTHead().insertRow();
    for (const label of ['Cuốn','Đầu sách','Trạng thái','Ngày trả','Ngày trễ','Tiền phạt','Thao tác']) head.append(element('th',label));
    const rows = table.createTBody();
    for (const copy of loan.danhSachCuonSach) {
        const returned = copy.ngayTraThucTe;
        const action = returned ? '—' : button('Trả cuốn', async () => {
            if (!confirm('Xác nhận trả cuốn #' + copy.maCuonSach + '?')) return;
            const result = await api(apiPath + '/' + id + '/tra','POST',{ maCuonSach:copy.maCuonSach });
            await reload();
            await loanDetail(id,reload);
            notice('Đã trả cuốn #' + copy.maCuonSach + '. Trễ ' + result.soNgayTre + ' ngày · Tiền phạt ' + money(result.tienPhat), 'success','detailNotice');
        });
        addRow(rows, [copy.maCuonSach,copy.tenDauSach,returned ? tag('Đã trả') : tag('Đang mượn','warn'),
            dateText(returned),daysLate(loan.hanTra,returned),money(copy.tienPhat),action]);
    }
    wrap.append(table);
    body.append(wrap);
}

manage({
    key:'maPhieuMuon', name:'phiếu mượn', addLabel:'Lập phiếu mượn', readOnly:true,
    search: loan => [loan.maPhieuMuon,loan.hoTenDocGia].join(' '),
    cells: loan => [loan.maPhieuMuon,loan.hoTenDocGia,dateText(loan.ngayMuon),dateText(loan.hanTra),
        loan.danhSachCuonSach.filter(copy => copy.ngayTraThucTe).length + ' / ' + loan.danhSachCuonSach.length],
    async fill() {
        const [readers,copies,titles] = await Promise.all([api('/api/docgia'),api('/api/cuonsach'),api('/api/dausach')]);
        choices('maDocGia',readers.filter(r => r.dangHoatDong),'maDocGia',r => r.hoTen + ' · #' + r.maDocGia);
        const active = new Set(titles.filter(t => t.dangSuDung).map(t => t.maDauSach));
        choices('maCuonSach',copies.filter(c => c.trangThai === 'CON' && active.has(c.maDauSach)),
            'maCuonSach',c => '#' + c.maCuonSach + ' · ' + c.tenDauSach);
    },
    payload() {
        const copies = values('maCuonSach');
        if (copies.length > 3) throw new Error('Mỗi lần chỉ được chọn tối đa 3 cuốn!');
        return { maDocGia:Number(input('maDocGia')), maCuonSach:copies };
    },
    detail:loanDetail
});
