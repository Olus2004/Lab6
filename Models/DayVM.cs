namespace Lab6.Models
{
    public class DayVM
    {
        public string? MaGiaoVien { get; set; }
        public string? MaLop { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public int SoTietDay { get; set; } = 0;
        public string? GhiChu { get; set; }
    }
}
