USE `qlthuvien`;

SET NAMES utf8mb4;

CREATE TABLE IF NOT EXISTS `TaiKhoan` (
    `MaTaiKhoan` INT NOT NULL AUTO_INCREMENT,
    `TenDangNhap` VARCHAR(50) NOT NULL,
    `Email` VARCHAR(150) NOT NULL,
    `MatKhauHash` VARCHAR(512) NOT NULL,
    `VaiTro` VARCHAR(20) NOT NULL DEFAULT 'Viewer',
    `DangHoatDong` BOOLEAN NOT NULL DEFAULT TRUE,

    PRIMARY KEY (`MaTaiKhoan`),
    CONSTRAINT `uq_taikhoan_tendangnhap` UNIQUE (`TenDangNhap`),
    CONSTRAINT `uq_taikhoan_email` UNIQUE (`Email`),
    CONSTRAINT `chk_taikhoan_vaitro`
        CHECK (`VaiTro` IN ('Admin', 'Viewer'))
) ENGINE = InnoDB
  DEFAULT CHARSET = utf8mb4
  COLLATE = utf8mb4_unicode_ci;

SHOW TABLES;

DESCRIBE `TaiKhoan`;

SELECT
    `MaTaiKhoan`,
    `TenDangNhap`,
    `Email`,
    `VaiTro`,
    `DangHoatDong`
FROM `TaiKhoan`;
