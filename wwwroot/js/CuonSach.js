manage({
    key:'maCuonSach', name:'cuốn sách',
    locked: item => item.trangThai === 'DANG_MUON',
    search: item => [item.maCuonSach, item.tenDauSach, statusNames[item.trangThai], item.trangThai].join(' '),
    cells: item => [item.maCuonSach, item.tenDauSach,
        tag(statusNames[item.trangThai] || item.trangThai, item.trangThai === 'CON' ? '' : 'warn')],
    async fill(item) {
        const titles = item ? [item] : (await api('/api/dausach')).filter(book => book.dangSuDung);
        choices('maDauSach', titles, 'maDauSach', book => book.tenDauSach, [item?.maDauSach]);
        byId('maDauSach').disabled = !!item;
        const status = byId('trangThai');
        status.replaceChildren();
        for (const code of ['CON','HONG','MAT']) status.add(new Option(statusNames[code],code));
        status.value = item?.trangThai || 'CON';
        status.disabled = !item;
    },
    payload: id => id === null ? { maDauSach:Number(input('maDauSach')) } : { trangThai:input('trangThai') }
});
