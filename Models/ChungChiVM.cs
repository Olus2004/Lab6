namespace Lab6.Models
{
    public class ChungChiVM
    {
        public string? MaChungChi { get; set; }
        public string? MaHocVien { get; set; }
        public string? MaMonHoc { get; set; }
        public DateTime NgayCap { get; set; }
        public decimal? DiemTongKet { get; set; }
        public short? XepLoai { get; set; }  // tự sinh từ DB (Computed)
        public short TrangThai { get; set; } = 1;
        public string? SoSeri { get; set; }
        public string? GhiChu { get; set; }
        public DateTime? NgayTao { get; set; }
    }
}
