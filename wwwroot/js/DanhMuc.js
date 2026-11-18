const isCategory = pageName === 'TheLoai';
const key = isCategory ? 'maTheLoai' : 'maTacGia';
const field = isCategory ? 'tenTheLoai' : 'tenTacGia';
manage({
    key, name: isCategory ? 'thể loại' : 'tác giả',
    search: item => item[key] + ' ' + item[field],
    cells: item => [item[key], item[field]],
    fill: item => { byId(field).value = item?.[field] ?? ''; },
    payload: () => ({ [field]: input(field) })
});
