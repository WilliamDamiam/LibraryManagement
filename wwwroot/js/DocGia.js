manage({
    key:'maDocGia', name:'độc giả',
    search: item => [item.maDocGia, item.hoTen, item.soDienThoai, item.email, item.diaChi].join(' '),
    cells: item => [item.maDocGia, item.hoTen, item.soDienThoai, item.email, item.diaChi,
        item.dangHoatDong ? tag('Hoạt động') : tag('Ngừng hoạt động','muted')],
    fill(item) {
        for (const field of ['hoTen','soDienThoai','diaChi','email']) byId(field).value = item?.[field] ?? '';
        byId('dangHoatDong').checked = item?.dangHoatDong ?? true;
    },
    payload: () => ({
        hoTen:input('hoTen'), soDienThoai:input('soDienThoai') || null, diaChi:input('diaChi') || null,
        email:input('email') || null, dangHoatDong:byId('dangHoatDong').checked
    })
});
