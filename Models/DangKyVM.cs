namespace Lab6.Models
{
    public class DangKyVM
    {
        public string? MaDangKy { get; set; }
        public string? MaHocVien { get; set; }
        public string? MaLop { get; set; }
        public DateTime NgayDangKy { get; set; }
        public string? BienLai { get; set; }
        public decimal? SoTienDong { get; set; }
        public short TrangThaiDong { get; set; } = 1; // 1: Chưa đóng, 2: Đã đóng, 3: Đóng một phần
        public string? GhiChu { get; set; }
    }
}
