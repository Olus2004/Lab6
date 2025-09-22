using Lab6.Models;

namespace Lab6.Services
{
    public class HocVienRepository : IHocVienRepository
    {
        private readonly AppDbContext _context;

        public HocVienRepository(AppDbContext context)
        {
            _context = context;
        }

        public HocVienVM Add(HocVienVM hv)
        {
           
            var value_hv = new HocVien
            {
                MaHocVien = hv.MaHocVien,
                HoTen = hv.HoTen,
                NgaySinh = hv.NgaySinh,
                GioiTinh = hv.GioiTinh,
                QueQuan = hv.QueQuan,
                DiaChi = hv.DiaChi,
                TrinhDo = hv.TrinhDo,
                DienThoai = hv.DienThoai,
                Email = hv.Email,
                NgayDangKy = hv.NgayDangKy,
                TrangThai = hv.TrangThai
            };

            _context.Add(value_hv);
            _context.SaveChanges();

            return new HocVienVM
            {
                MaHocVien = value_hv.MaHocVien,
                HoTen = value_hv.HoTen,
                NgaySinh = value_hv.NgaySinh,
                GioiTinh = value_hv.GioiTinh,
                QueQuan = value_hv.QueQuan,
                DiaChi = value_hv.DiaChi,
                TrinhDo = value_hv.TrinhDo,
                DienThoai = value_hv.DienThoai,
                Email = value_hv.Email,
                NgayDangKy = value_hv.NgayDangKy,
                TrangThai = value_hv.TrangThai

            };
        }

        // Xoá học viên theo ID
        public HocVienVM Delete(string id)
        {
            var value_hv = _context.hocvien.SingleOrDefault(hv => hv.MaHocVien == id);
            if (value_hv != null)
            {
                _context.Remove(value_hv);
                _context.SaveChanges();

                return new HocVienVM
                {
                    MaHocVien = value_hv.MaHocVien,
                    HoTen = value_hv.HoTen,
                    NgaySinh = value_hv.NgaySinh,
                    GioiTinh = value_hv.GioiTinh,
                    QueQuan = value_hv.QueQuan,
                    DiaChi = value_hv.DiaChi,
                    TrinhDo = value_hv.TrinhDo,
                    DienThoai = value_hv.DienThoai,
                    Email = value_hv.Email,
                    NgayDangKy = value_hv.NgayDangKy,
                    TrangThai = value_hv.TrangThai
                };
            }
            return null;
        }
        public List<HocVienVM> GetAll()
        {
            var value_hv = _context.hocvien.Select(hv => new HocVienVM
            {
                MaHocVien = hv.MaHocVien,
                HoTen = hv.HoTen,
                NgaySinh = hv.NgaySinh,
                GioiTinh = hv.GioiTinh,
                QueQuan = hv.QueQuan,
                DiaChi = hv.DiaChi,
                TrinhDo = hv.TrinhDo,
                DienThoai = hv.DienThoai,
                Email = hv.Email,
                NgayDangKy = hv.NgayDangKy,
                TrangThai = hv.TrangThai
            });

            return value_hv.ToList();
        }
        public HocVienVM GetByID(string id)
        {
            var value_hv = _context.hocvien.SingleOrDefault(hv => hv.MaHocVien == id);
            if (value_hv != null)
            {
                return new HocVienVM
                {
                    MaHocVien = value_hv.MaHocVien,
                    HoTen = value_hv.HoTen,
                    NgaySinh = value_hv.NgaySinh,
                    GioiTinh = value_hv.GioiTinh,
                    QueQuan = value_hv.QueQuan,
                    DiaChi = value_hv.DiaChi,
                    TrinhDo = value_hv.TrinhDo,
                    DienThoai = value_hv.DienThoai,
                    Email = value_hv.Email,
                    NgayDangKy = value_hv.NgayDangKy,
                    TrangThai = value_hv.TrangThai
                };
            }
            return null;
        }
        public HocVienVM Update(HocVienVM hv)
        {
            var value_hv = _context.hocvien
                .SingleOrDefault(x => x.MaHocVien == hv.MaHocVien);

            if (value_hv == null)
                return null;

            value_hv.HoTen = hv.HoTen;
            value_hv.NgaySinh = hv.NgaySinh;
            value_hv.GioiTinh = hv.GioiTinh;
            value_hv.QueQuan = hv.QueQuan;
            value_hv.DiaChi = hv.DiaChi;
            value_hv.TrinhDo = hv.TrinhDo;
            value_hv.DienThoai = hv.DienThoai;
            value_hv.Email = hv.Email;
            value_hv.NgayDangKy = hv.NgayDangKy;
            value_hv.TrangThai = hv.TrangThai;

            _context.SaveChanges();

            return hv;
        }
    }
}
