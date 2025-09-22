namespace Lab6.Models
{
    public class HocVienVM
    {
        public string? MaHocVien { get; set; }
        public string? HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public short? GioiTinh { get; set; } // 1: Nam, 2: Nữ, 3: Khác
        public string? QueQuan { get; set; }
        public string? DiaChi { get; set; }
        public string? TrinhDo { get; set; }
        public string? DienThoai { get; set; }
        public string? Email { get; set; }
        public DateTime NgayDangKy { get; set; }
        public short TrangThai { get; set; } = 1; // 1: Đang học, 2: Tạm nghỉ, 3: Nghỉ học
    }
}
