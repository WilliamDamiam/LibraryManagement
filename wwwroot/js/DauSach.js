const authors = item => item.danhSachTacGia.map(a => a.tenTacGia).join(', ');
manage({
    key: 'maDauSach', name: 'đầu sách',
    search: item => [item.maDauSach, item.tenDauSach, item.tenTheLoai, authors(item), item.isbn].join(' '),
    cells: item => [item.maDauSach, item.tenDauSach, item.tenTheLoai, authors(item),
        item.dangSuDung ? tag('Đang sử dụng') : tag('Ngừng sử dụng','muted')],
    async fill(item) {
        const [categories, people] = await Promise.all([api('/api/theloai'), api('/api/tacgia')]);
        choices('maTheLoai', categories, 'maTheLoai', c => c.tenTheLoai, [item?.maTheLoai]);
        choices(
            'maTacGia', people, 'maTacGia',
            tacGia => `${tacGia.tenTacGia} (#${tacGia.maTacGia})`,
            item?.danhSachTacGia.map(tacGia => tacGia.maTacGia) || []
        );
        byId('tenDauSach').value = item?.tenDauSach ?? '';
        byId('namXuatBan').value = item?.namXuatBan ?? '';
        byId('isbn').value = item?.isbn ?? '';
        byId('dangSuDung').checked = item?.dangSuDung ?? true;
    },
    payload: () => ({
        tenDauSach: input('tenDauSach'), maTheLoai: Number(input('maTheLoai')),
        maTacGia: values('maTacGia'), namXuatBan: Number(input('namXuatBan')) || null,
        isbn: input('isbn') || null, dangSuDung: byId('dangSuDung').checked
    }),
    async detail(id) {
        const item = await api(apiPath + '/' + id);
        showDetail('Đầu sách #' + id);
        const list = element('dl', null, 'row mb-0');
        for (const [label, value] of Object.entries({
            'Tên đầu sách':item.tenDauSach, 'Thể loại':item.tenTheLoai, 'Tác giả':authors(item),
            'Năm xuất bản':item.namXuatBan, 'ISBN':item.isbn, 'Trạng thái':item.dangSuDung ? 'Đang sử dụng' : 'Ngừng sử dụng'
        })) list.append(element('dt',label,'col-sm-4'), element('dd',value ?? '—','col-sm-8'));
        byId('detailBody').append(list);
    }
});
