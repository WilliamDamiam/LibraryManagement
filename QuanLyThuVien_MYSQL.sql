-- ==========================================================
-- DO AN: HE THONG QUAN LY THU VIEN
-- CONG NGHE: ASP.NET CORE MVC + WEB API + EF CORE + MYSQL
-- DATABASE: QLThuVien
-- ==========================================================

-- ==========================================================
-- PHAN 1: TAO DATABASE
-- ==========================================================

CREATE DATABASE IF NOT EXISTS QLThuVien
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE QLThuVien;

SET NAMES utf8mb4;

-- ==========================================================
-- PHAN 2: TAO 8 BANG DU LIEU
-- ==========================================================

-- 1. THE LOAI
CREATE TABLE TheLoai (
    MaTheLoai INT AUTO_INCREMENT PRIMARY KEY,
    TenTheLoai VARCHAR(100) NOT NULL UNIQUE
) ENGINE = InnoDB;


-- 2. TAC GIA
CREATE TABLE TacGia (
    MaTacGia INT AUTO_INCREMENT PRIMARY KEY,
    TenTacGia VARCHAR(100) NOT NULL
) ENGINE = InnoDB;


-- 3. DAU SACH
-- Moi dau sach la mot tua sach.
-- Vi du: "Lap trinh C#" co the co 3 cuon sach vat ly.

CREATE TABLE DauSach (
    MaDauSach INT AUTO_INCREMENT PRIMARY KEY,
    TenDauSach VARCHAR(200) NOT NULL,
    MaTheLoai INT NOT NULL,
    NamXuatBan SMALLINT UNSIGNED NULL,
    ISBN VARCHAR(20) NULL UNIQUE,
    DangSuDung BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT fk_dausach_theloai
        FOREIGN KEY (MaTheLoai)
        REFERENCES TheLoai(MaTheLoai)
        ON DELETE RESTRICT,

    CONSTRAINT chk_namxuatban
        CHECK (
            NamXuatBan IS NULL
            OR NamXuatBan BETWEEN 1400 AND 2100
        )
) ENGINE = InnoDB;


-- 4. DAU SACH - TAC GIA
-- Quan he nhieu - nhieu:
-- 1 dau sach co nhieu tac gia.
-- 1 tac gia co the viet nhieu dau sach.

CREATE TABLE DauSachTacGia (
    MaDauSach INT NOT NULL,
    MaTacGia INT NOT NULL,

    PRIMARY KEY (MaDauSach, MaTacGia),

    CONSTRAINT fk_dstg_dausach
        FOREIGN KEY (MaDauSach)
        REFERENCES DauSach(MaDauSach)
        ON DELETE CASCADE,

    CONSTRAINT fk_dstg_tacgia
        FOREIGN KEY (MaTacGia)
        REFERENCES TacGia(MaTacGia)
        ON DELETE RESTRICT
) ENGINE = InnoDB;


-- 5. CUON SACH
-- Moi cuon sach vat ly co ma rieng.
--
-- CON       : Co the cho muon
-- DANG_MUON : Dang duoc doc gia muon
-- HONG      : Sach bi hong
-- MAT       : Sach bi mat

CREATE TABLE CuonSach (
    MaCuonSach INT AUTO_INCREMENT PRIMARY KEY,
    MaDauSach INT NOT NULL,
    TrangThai VARCHAR(20) NOT NULL DEFAULT 'CON',

    CONSTRAINT fk_cuonsach_dausach
        FOREIGN KEY (MaDauSach)
        REFERENCES DauSach(MaDauSach)
        ON DELETE RESTRICT,

    CONSTRAINT chk_cuonsach_trangthai
        CHECK (
            TrangThai IN (
                'CON',
                'DANG_MUON',
                'HONG',
                'MAT'
            )
        )
) ENGINE = InnoDB;


-- 6. DOC GIA
CREATE TABLE DocGia (
    MaDocGia INT AUTO_INCREMENT PRIMARY KEY,
    HoTen VARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) NULL,
    DiaChi VARCHAR(200) NULL,
    Email VARCHAR(150) NULL UNIQUE,
    DangHoatDong BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE = InnoDB;


-- 7. PHIEU MUON
-- Moi phieu muon thuoc ve mot doc gia.

CREATE TABLE PhieuMuon (
    MaPhieuMuon INT AUTO_INCREMENT PRIMARY KEY,
    MaDocGia INT NOT NULL,
    NgayMuon DATE NOT NULL,
    HanTra DATE NOT NULL,

    CONSTRAINT fk_phieumuon_docgia
        FOREIGN KEY (MaDocGia)
        REFERENCES DocGia(MaDocGia)
        ON DELETE RESTRICT,

    CONSTRAINT chk_ngay_muon
        CHECK (HanTra >= NgayMuon)
) ENGINE = InnoDB;


-- 8. CHI TIET MUON
-- Moi dong bieu dien mot cuon trong phieu muon.
-- NgayTraThucTe = NULL nghia la chua tra.

CREATE TABLE ChiTietMuon (
    MaPhieuMuon INT NOT NULL,
    MaCuonSach INT NOT NULL,
    NgayTraThucTe DATE NULL,
    TienPhat DECIMAL(12,0) NOT NULL DEFAULT 0,

    PRIMARY KEY (MaPhieuMuon, MaCuonSach),

    CONSTRAINT fk_ctmuon_phieumuon
        FOREIGN KEY (MaPhieuMuon)
        REFERENCES PhieuMuon(MaPhieuMuon)
        ON DELETE RESTRICT,

    CONSTRAINT fk_ctmuon_cuonsach
        FOREIGN KEY (MaCuonSach)
        REFERENCES CuonSach(MaCuonSach)
        ON DELETE RESTRICT,

    CONSTRAINT chk_tienphat
        CHECK (TienPhat >= 0)
) ENGINE = InnoDB;


-- ==========================================================
-- PHAN 3: TAO INDEX DE HO TRO TIM KIEM
-- ==========================================================

CREATE INDEX idx_dausach_ten
ON DauSach(TenDauSach);

CREATE INDEX idx_cuonsach_trangthai
ON CuonSach(MaDauSach, TrangThai);

CREATE INDEX idx_docgia_hoten
ON DocGia(HoTen);

CREATE INDEX idx_phieumuon_docgia
ON PhieuMuon(MaDocGia, HanTra);

CREATE INDEX idx_ctmuon_ngaytra
ON ChiTietMuon(NgayTraThucTe);

INSERT INTO TheLoai (TenTheLoai) VALUES
('Công nghệ thông tin'),
('Văn học'),
('Khoa học'),
('Kinh tế'),
('Lịch sử'),
('Ngoại ngữ'),
('Thiếu nhi'),
('Kỹ năng sống');


INSERT INTO TacGia (TenTacGia) VALUES
('Nguyễn Nhật Ánh'),
('Tô Hoài'),
('Nguyễn Văn A'),
('Nguyễn Du'),
('Nam Cao'),
('Ngô Tất Tố'),
('Vũ Trọng Phụng'),
('Kim Lân'),
('Nguyễn Minh Châu'),
('Trần Đăng Khoa'),
('Lê Thị Lan'),
('Phạm Minh Hoàng');


INSERT INTO DauSach
(TenDauSach, MaTheLoai, NamXuatBan)
VALUES
('Lập trình C#', 1, 2023),
('Mắt biếc', 2, 1990),
('Dế Mèn phiêu lưu ký', 2, 1941),
('Tôi thấy hoa vàng trên cỏ xanh', 2, 2010),
('Cho tôi xin một vé đi tuổi thơ', 7, 2008),
('Truyện Kiều', 2, 1820),
('Chí Phèo', 2, 1941),
('Lão Hạc', 2, 1943),
('Tắt đèn', 2, 1939),
('Số đỏ', 2, 1936),
('Vợ nhặt', 2, 1962),
('Chiếc thuyền ngoài xa', 2, 1983),
('Góc sân và khoảng trời', 7, 1968),
('Cơ sở dữ liệu SQL Server', 1, 2024),
('Nhập môn cơ sở dữ liệu', 1, 2022),
('Lập trình Windows Forms', 1, 2023),
('Cấu trúc dữ liệu và giải thuật', 1, 2021),
('Nhập môn Python', 1, 2025),
('Tiếng Anh giao tiếp cơ bản', 6, 2024),
('Kỹ năng quản lý thời gian', 8, 2020),
('Tìm hiểu khoa học', 3, 2022),
('Kinh tế học cơ bản', 4, 2021),
('Lược sử Việt Nam', 5, 2020),
('Tự học tiếng Nhật', 6, 2023),
('Phân tích và thiết kế hệ thống', 1, 2025);


INSERT INTO DauSachTacGia
(MaDauSach, MaTacGia)
VALUES
(1, 3),
(2, 1),
(3, 2),
(4, 1),
(5, 1),
(6, 4),
(7, 5),
(8, 5),
(9, 6),
(10, 7),
(11, 8),
(12, 9),
(13, 10),
(14, 11),
(15, 11),
(16, 3),
(17, 12),
(18, 12),
(19, 11),
(20, 12),
(21, 11),
(22, 12),
(23, 11),
(24, 12),
(25, 3),
(25, 11);


INSERT INTO CuonSach (MaDauSach)
SELECT ds.MaDauSach
FROM DauSach AS ds
CROSS JOIN (
    SELECT 1 AS Lan
    UNION ALL SELECT 2
    UNION ALL SELECT 3
) AS soLan
ORDER BY soLan.Lan, ds.MaDauSach;


INSERT INTO DocGia
(HoTen, SoDienThoai, DiaChi, Email)
VALUES
('Nguyễn Văn An', '0900000001', 'TP.HCM', 'an@example.com'),
('Trần Thị Bình', '0900000002', 'TP.HCM', 'binh@example.com'),
('Lê Minh Khang', '0900000003', 'Đồng Nai', 'khang@example.com'),
('Phạm Thị Hương', '0900000004', 'TP.HCM', 'huong@example.com'),
('Võ Quốc Bảo', '0900000005', 'Bình Dương', 'bao@example.com'),
('Hoàng Ngọc Mai', '0900000006', 'TP.HCM', 'mai@example.com'),
('Đặng Minh Quân', '0900000007', 'Long An', 'quan@example.com'),
('Bùi Thị Lan', '0900000008', 'TP.HCM', 'lan@example.com'),
('Đỗ Thành Nam', '0900000009', 'Đồng Nai', 'nam@example.com'),
('Ngô Thu Hà', '0900000010', 'TP.HCM', 'ha@example.com'),
('Lý Văn Phúc', '0900000011', 'Tây Ninh', 'phuc@example.com'),
('Trịnh Ngọc Anh', '0900000012', 'TP.HCM', 'ngocanh@example.com'),
('Hồ Thanh Tùng', '0900000013', 'Bình Dương', 'tung@example.com'),
('Phan Thảo Vy', '0900000014', 'TP.HCM', 'vy@example.com'),
('Đinh Đức Huy', '0900000015', 'Long An', 'huy@example.com');


INSERT INTO PhieuMuon
(MaDocGia, NgayMuon, HanTra)
VALUES
(1, CURDATE() - INTERVAL 20 DAY, CURDATE() - INTERVAL 6 DAY),
(2, CURDATE() - INTERVAL 5 DAY, CURDATE() + INTERVAL 9 DAY),
(3, CURDATE() - INTERVAL 23 DAY, CURDATE() - INTERVAL 9 DAY),
(4, CURDATE() - INTERVAL 2 DAY, CURDATE() + INTERVAL 12 DAY),
(5, CURDATE() - INTERVAL 30 DAY, CURDATE() - INTERVAL 16 DAY),
(6, CURDATE() - INTERVAL 10 DAY, CURDATE() + INTERVAL 4 DAY),
(7, CURDATE() - INTERVAL 7 DAY, CURDATE() + INTERVAL 7 DAY),
(8, CURDATE() - INTERVAL 24 DAY, CURDATE() - INTERVAL 10 DAY);



INSERT INTO ChiTietMuon
(MaPhieuMuon, MaCuonSach, NgayTraThucTe, TienPhat)
VALUES
(1, 1, NULL, 0),
(1, 2, CURDATE() - INTERVAL 1 DAY, 25000),

(2, 3, NULL, 0),
(2, 4, NULL, 0),

(3, 5, CURDATE() - INTERVAL 12 DAY, 0),
(3, 6, CURDATE() - INTERVAL 4 DAY, 25000),

(4, 7, NULL, 0),

(5, 8, NULL, 0),
(5, 9, CURDATE() - INTERVAL 15 DAY, 5000),

(6, 10, NULL, 0),
(6, 11, NULL, 0),

(7, 12, NULL, 0),
(7, 13, NULL, 0),

(8, 14, CURDATE() - INTERVAL 11 DAY, 0),
(8, 15, CURDATE() - INTERVAL 8 DAY, 10000);


UPDATE CuonSach AS cs
JOIN ChiTietMuon AS ct
    ON cs.MaCuonSach = ct.MaCuonSach
SET cs.TrangThai = 'DANG_MUON'
WHERE ct.NgayTraThucTe IS NULL;


SELECT 'TheLoai' AS TenBang, COUNT(*) AS SoDong FROM TheLoai
UNION ALL
SELECT 'TacGia', COUNT(*) FROM TacGia
UNION ALL
SELECT 'DauSach', COUNT(*) FROM DauSach
UNION ALL
SELECT 'DauSachTacGia', COUNT(*) FROM DauSachTacGia
UNION ALL
SELECT 'CuonSach', COUNT(*) FROM CuonSach
UNION ALL
SELECT 'DocGia', COUNT(*) FROM DocGia
UNION ALL
SELECT 'PhieuMuon', COUNT(*) FROM PhieuMuon
UNION ALL
SELECT 'ChiTietMuon', COUNT(*) FROM ChiTietMuon;


-- Kiem tra sach con va sach dang muon.
SELECT
    ds.MaDauSach,
    ds.TenDauSach,
    COUNT(cs.MaCuonSach) AS TongCuon,
    SUM(CASE WHEN cs.TrangThai = 'CON' THEN 1 ELSE 0 END) AS SoCuonCon,
    SUM(CASE WHEN cs.TrangThai = 'DANG_MUON' THEN 1 ELSE 0 END) AS SoDangMuon
FROM DauSach AS ds
LEFT JOIN CuonSach AS cs
    ON ds.MaDauSach = cs.MaDauSach
GROUP BY ds.MaDauSach, ds.TenDauSach
ORDER BY ds.MaDauSach;


SELECT
    pm.MaPhieuMuon,
    dg.HoTen,
    ds.TenDauSach,
    cs.MaCuonSach,
    pm.NgayMuon,
    pm.HanTra,
    GREATEST(DATEDIFF(CURDATE(), pm.HanTra), 0) AS SoNgayQuaHan
FROM ChiTietMuon AS ct
JOIN PhieuMuon AS pm
    ON ct.MaPhieuMuon = pm.MaPhieuMuon
JOIN DocGia AS dg
    ON pm.MaDocGia = dg.MaDocGia
JOIN CuonSach AS cs
    ON ct.MaCuonSach = cs.MaCuonSach
JOIN DauSach AS ds
    ON cs.MaDauSach = ds.MaDauSach
WHERE ct.NgayTraThucTe IS NULL
ORDER BY pm.MaPhieuMuon, cs.MaCuonSach;
 
