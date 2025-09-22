namespace Lab6.Models
{
    public class DiemVM
    {
        public string? MaDiem { get; set; }
        public string? MaHocVien { get; set; }
        public string? MaMonHoc { get; set; }
        public decimal? DiemLyThuyet { get; set; }
        public decimal? DiemThucHanh { get; set; }
        public DateTime? NgayThi { get; set; }
        public int LanThi { get; set; } = 1;
        public decimal? DiemTrungBinh { get; set; }
        public short? KetQua { get; set; }
        public string? GhiChu { get; set; }
        public DateTime NgayNhap { get; set; }
    }
}
