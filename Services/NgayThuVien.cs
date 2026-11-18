namespace LibraryManagement.Services
{
    public static class NgayThuVien
    {
        // Ngày nghiệp vụ dùng giờ Việt Nam (UTC+7), kể cả khi Railway chạy theo UTC.
        public static DateTime HomNay()
        {
            return DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7)).Date;
        }

        public static int TinhSoNgayTre(DateTime hanTra, DateTime ngayDoiChieu)
        {
            return Math.Max(0, (ngayDoiChieu.Date - hanTra.Date).Days);
        }
    }
}
