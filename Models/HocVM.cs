namespace Lab6.Models
{
    public class HocVM
    {
        public string? MaHocVien { get; set; }
        public string? MaMonHoc { get; set; }
        public DateTime? NgayBatDauHoc { get; set; }
        public DateTime? NgayKetThucHoc { get; set; }
        public short TrangThai { get; set; } = 1; // 1: Đang học, 2: Hoàn thành, 3: Bỏ học
    }
}
