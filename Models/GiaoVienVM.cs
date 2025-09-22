namespace Lab6.Models
{
    public class GiaoVienVM
    {
        public string? MaGiaoVien { get; set; }
        public string? TenGiaoVien { get; set; }
        public DateTime? NgaySinh { get; set; }
        public short? GioiTinh { get; set; }
        public string? DiaChi { get; set; }
        public string? NoiCongTac { get; set; }
        public string? DienThoai { get; set; }
        public string? Email { get; set; }
        public string? ChuyenMon { get; set; }
        public short KinhNghiem { get; set; } = 0; // 1: Cao Đẳng, 2: Đại Học, 3: Thạc Sĩ, 4: Tiến Sĩ


    }
}
