const byId = id => document.getElementById(id);

const pageName = document.body.dataset.page;
const apiPath = '/api/' + pageName.toLowerCase();


const canEdit = document.body.dataset.canEdit === 'true';

const money = value => Number(value).toLocaleString('vi-VN') + ' ₫';

const dateText = value =>
    value ? value.slice(0, 10).split('-').reverse().join('/') : '—';


// ==================== MENU ====================

// Đóng/mở menu trên màn hình nhỏ
const menuToggle = byId('menuToggle');

if (menuToggle) {
    menuToggle.onclick = event => {
        const open = byId('menu').classList.toggle('open');
        event.currentTarget.setAttribute('aria-expanded', open);
    };
}


// ==================== THÔNG BÁO ====================

// Hiển thị thông báo thành công hoặc lỗi
function notice(message, type = 'danger', id = 'notice') {
    const box = byId(id);

    if (!box) return;

    box.textContent = message;
    box.className = 'alert alert-' + type;
    box.hidden = !message;
}


// ==================== GỌI WEB API ====================

// Hàm dùng chung để gửi yêu cầu đến Backend
async function api(url, method = 'GET', data) {
    const httpMethod = method.toUpperCase();

    const options = {
        method: httpMethod,
        credentials: 'same-origin'
    };

    // Chuyển dữ liệu thành JSON khi cần
    if (data !== undefined) {
        options.headers = {
            'Content-Type': 'application/json'
        };

        options.body = JSON.stringify(data);
    }

    // Gửi CSRF token nếu Layout đã cung cấp
    if (!['GET', 'HEAD', 'OPTIONS', 'TRACE'].includes(httpMethod)) {
        const token = document.querySelector(
            'meta[name="request-verification-token"]'
        )?.content;


        if (!token) {
            throw new Error(
                'Không tìm thấy CSRF token. Vui lòng tải lại trang.'
            );
        }

        options.headers = options.headers || {};
        options.headers['RequestVerificationToken'] = token;

    }

    let response;

    try {
        response = await fetch(url, options);
    } catch {
        throw new Error(
            'Không kết nối được máy chủ. Vui lòng kiểm tra kết nối và thử lại.'
        );
    }

    // ==================== XỬ LÝ PHÂN QUYỀN ====================

    // Người dùng chưa đăng nhập hoặc phiên đã hết hạn
    if (response.status === 401) {
        throw new Error(
            '401 · Bạn chưa đăng nhập hoặc phiên đăng nhập đã hết hạn. ' +
            'Vui lòng đăng nhập lại để tiếp tục.'
        );
    }

    // Người dùng đã đăng nhập nhưng không đủ quyền
    if (response.status === 403) {
        throw new Error(
            '403 · Tài khoản Viewer chỉ có quyền xem dữ liệu. ' +
            'Bạn không được phép thêm, sửa hoặc xóa.'
        );
    }

    // ==================== ĐỌC KẾT QUẢ API ====================

    const raw = await response.text();

    let result = raw;

    if (
        raw &&
        response.headers.get('content-type')?.includes('json')
    ) {
        try {
            result = JSON.parse(raw);
        } catch {
            result = raw;
        }
    }

    // ==================== XỬ LÝ CÁC LỖI KHÁC ====================

    if (!response.ok) {
        const fallback = {
            400: 'Yêu cầu không hợp lệ. Vui lòng kiểm tra dữ liệu hoặc CSRF token.',
            404: 'Không tìm thấy dữ liệu được yêu cầu.',
            405: 'Phương thức HTTP không được hỗ trợ.',
            409: 'Dữ liệu đang được sử dụng hoặc không thể thực hiện thao tác.',
            500: 'Máy chủ gặp lỗi nội bộ. Vui lòng kiểm tra nhật ký Backend.'
        };

        let message = fallback[response.status] ||
            'Không thể xử lý yêu cầu. Vui lòng thử lại.';

        // Ưu tiên thông báo nghiệp vụ cụ thể từ Backend
        if (response.status < 500) {
            if (result && typeof result === 'object' && result.errors) {
                message = Object.values(result.errors).flat().join(' ');
            } else if (
                typeof result === 'string' &&
                result.trim() &&
                !result.toLowerCase().includes('<html') &&
                !result.toLowerCase().includes('<!doctype')
            ) {
                message = result;
            } else if (
                result &&
                typeof result === 'object' &&
                result.title
            ) {
                message = result.title;
            }
        }

        throw new Error(response.status + ' · ' + message);
    }

    return result;
}


// ==================== TẠO PHẦN TỬ HTML ====================

function element(tag, text, className) {
    const node = document.createElement(tag);

    if (text != null) {
        node.textContent = text;
    }

    if (className) {
        node.className = className;
    }

    return node;
}


// ==================== THÊM DÒNG VÀO BẢNG ====================

function addRow(body, cells) {
    const row = body.insertRow();

    for (const value of cells) {
        const cell = row.insertCell();

        if (value instanceof Node) {
            cell.append(value);
        } else {
            cell.textContent = value ?? '—';
        }
    }
}


// Hiển thị thông báo khi bảng chưa có dữ liệu
function emptyRow(body, text) {
    const cell = body.insertRow().insertCell();

    cell.colSpan =
        body.closest('table').tHead.rows[0].cells.length;

    cell.className = 'text-center text-muted py-4';
    cell.textContent = text;
}


// ==================== HIỂN THỊ TRẠNG THÁI ====================

function tag(text, style = '') {
    return element('span', text, 'tag ' + style);
}


// ==================== TẠO NÚT THAO TÁC ====================

function button(label, action, style = 'outline-primary') {
    const btn = element(
        'button',
        label,
        'btn btn-sm btn-' + style
    );

    btn.type = 'button';

    btn.onclick = async () => {
        btn.disabled = true;

        try {
            await action();
        } catch (error) {
            notice(
                error.message,
                'danger',
                byId('detail')?.open
                    ? 'detailNotice'
                    : 'notice'
            );
        } finally {
            btn.disabled = false;
        }
    };

    return btn;
}


// ==================== DANH SÁCH LỰA CHỌN ====================

function choices(id, items, key, label, selected = []) {
    const field = byId(id);

    field.replaceChildren();

    if (!field.multiple) {
        field.add(new Option('Chọn một mục…', ''));
    }

    for (const item of items) {
        const option = new Option(label(item), item[key]);

        option.selected = selected.includes(item[key]);

        field.add(option);
    }
}


// ==================== HÀM HỖ TRỢ NHẬP LIỆU ====================

const values = id =>
    Array.from(
        byId(id).selectedOptions,
        option => Number(option.value)
    );

const input = id => byId(id).value.trim();

const statusNames = {
    CON: 'Còn',
    DANG_MUON: 'Đang mượn',
    HONG: 'Hỏng',
    MAT: 'Mất'
};


// ==================== QUẢN LÝ CRUD ====================

// Hàm quản lý dùng chung cho các danh mục
function manage(config) {
    let records = [];
    let currentId = null;
    let opening = false;

    const editor = byId('editor');
    const form = byId('entry');
    const body = byId('rows');

    // Đóng hộp thoại
    document.querySelectorAll('[data-close]').forEach(btn => {
        btn.onclick = () => btn.closest('dialog').close();
    });


    // ==================== HIỂN THỊ DANH SÁCH ====================

    function render() {
        body.replaceChildren();

        const query = input('search').toLocaleLowerCase('vi');

        const filtered = records.filter(row =>
            config.search(row)
                .toLocaleLowerCase('vi')
                .includes(query)
        );

        byId('count').textContent =
            '(' + filtered.length + ')';

        for (const item of filtered) {
            const id = item[config.key];

            const actions = element(
                'div',
                null,
                'actions'
            );

            // Chi tiết được phép xem nếu có chức năng
            if (config.detail) {
                actions.append(
                    button(
                        'Chi tiết',
                        () => config.detail(id, reload)
                    )
                );
            }

            // Chỉ Admin được xem nút Sửa và Xóa
            if (
                canEdit &&
                !config.readOnly &&
                !config.locked?.(item)
            ) {
                // Nút sửa
                actions.append(
                    button(
                        'Sửa',
                        () => openEditor(id),
                        'outline-secondary'
                    )
                );

                // Nút xóa
                actions.append(
                    button(
                        'Xóa',
                        async () => {
                            if (!confirm(
                                'Xóa ' + config.name + ' #' + id + '?'
                            )) {
                                return;
                            }

                            await api(
                                apiPath + '/' + id,
                                'DELETE'
                            );

                            notice(
                                'Đã xóa ' +
                                config.name +
                                ' #' + id + '.',
                                'success'
                            );

                            await reload();
                        },
                        'outline-danger'
                    )
                );
            }

            // Khi không có thao tác nào
            if (!actions.children.length) {
                actions.textContent =
                    canEdit && config.locked?.(item)
                        ? 'Đang cho mượn'
                        : 'Chỉ xem';
            }

            addRow(
                body,
                [
                    ...config.cells(item),
                    actions
                ]
            );
        }

        if (!filtered.length) {
            emptyRow(
                body,
                query
                    ? 'Không có kết quả phù hợp.'
                    : 'Chưa có dữ liệu.'
            );
        }
    }


    // ==================== TẢI DỮ LIỆU ====================

    async function reload() {
        try {
            records = await api(apiPath);
            render();
        } catch (error) {
            records = [];
            body.replaceChildren();

            byId('count').textContent = '';

            emptyRow(
                body,
                'Chưa tải được danh sách.'
            );

            throw error;
        }
    }


    // ==================== MỞ FORM THÊM / SỬA ====================

    async function openEditor(id = null) {
        // Không cho Viewer mở form chỉnh sửa
        if (!canEdit) {
            throw new Error(
                'Tài khoản Viewer chỉ có quyền xem dữ liệu.'
            );
        }

        if (opening || editor.open) return;

        opening = true;

        try {
            await prepareEditor(id);
        } finally {
            opening = false;
        }
    }


    async function prepareEditor(id) {
        currentId = id;

        form.reset();

        notice(
            '',
            'danger',
            'formNotice'
        );

        const item = id === null
            ? null
            : await api(apiPath + '/' + id);

        if (item && config.locked?.(item)) {
            throw new Error(
                'Cuốn sách đang được mượn.'
            );
        }

        await config.fill(item);

        byId('formTitle').textContent =
            id === null
                ? config.addLabel || 'Thêm ' + config.name
                : 'Sửa ' + config.name + ' #' + id;

        editor.showModal();
    }


    // ==================== NÚT THÊM ====================

    const addButton = byId('add');

    // Viewer không được nhìn thấy nút Thêm
    if (!canEdit && addButton) {
        addButton.style.display = 'none';
    }

    if (addButton) {
        addButton.onclick = async event => {
            const btn = event.currentTarget;

            btn.disabled = true;

            try {
                await openEditor();
            } catch (error) {
                notice(error.message);
            } finally {
                btn.disabled = false;
            }
        };
    }


    // ==================== XỬ LÝ FORM ====================

    form.oninput = () =>
        notice('', 'danger', 'formNotice');

    form.onsubmit = async event => {
        event.preventDefault();

        // Viewer không được lưu thay đổi
        if (!canEdit) {
            notice(
                'Tài khoản Viewer không có quyền chỉnh sửa dữ liệu.',
                'danger',
                'formNotice'
            );

            return;
        }

        const submit = form.querySelector('[type=submit]');

        if (submit.disabled) return;

        submit.disabled = true;

        try {
            // Xóa khoảng trắng thừa
            form.querySelectorAll(
                'input:not([type=checkbox])'
            ).forEach(field => {
                field.value = field.value.trim();
            });

            if (!form.reportValidity()) return;

            const data = config.payload(currentId);

            await api(
                currentId === null
                    ? apiPath
                    : apiPath + '/' + currentId,

                currentId === null
                    ? 'POST'
                    : 'PUT',

                data
            );

            editor.close();

            notice(
                'Đã lưu ' + config.name + '.',
                'success'
            );

            await reload();

        } catch (error) {
            notice(
                error.message,
                'danger',
                editor.open
                    ? 'formNotice'
                    : 'notice'
            );
        } finally {
            submit.disabled = false;
        }
    };


    // ==================== TÌM KIẾM ====================

    byId('search').oninput = render;

    // Tải danh sách khi mở trang
    reload().catch(error =>
        notice(error.message)
    );
}


// ==================== HIỂN THỊ CHI TIẾT ====================

function showDetail(title) {
    byId('detailTitle').textContent = title;

    byId('detailBody').replaceChildren();

    notice(
        '',
        'success',
        'detailNotice'
    );

    if (!byId('detail').open) {
        byId('detail').showModal();
    }
}
