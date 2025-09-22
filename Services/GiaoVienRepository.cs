using Lab6.Models;

namespace Lab6.Services
{
    public class GiaoVienRepository : IGiaoVienRepository
    {
        private readonly AppDbContext _context;

        public GiaoVienRepository(AppDbContext context)
        {
            _context = context;
        }

        public GiaoVienVM Add(GiaoVienVM gv)
        {
            var value_gv = new GiaoVien
            {
                MaGiaoVien = gv.MaGiaoVien,
                HoTen = gv.TenGiaoVien,
                NgaySinh = gv.NgaySinh,
                GioiTinh = gv.GioiTinh,
                DiaChi = gv.DiaChi,
                NoiCongTac = gv.NoiCongTac,
                DienThoai = gv.DienThoai,
                Email = gv.Email,
                ChuyenMon = gv.ChuyenMon,
                KinhNghiem = gv.KinhNghiem


            };
            _context.Add(value_gv);
            _context.SaveChanges();
            return new GiaoVienVM
            {
                MaGiaoVien = gv.MaGiaoVien,
                TenGiaoVien = gv.TenGiaoVien,
                NgaySinh = gv.NgaySinh,
                GioiTinh = gv.GioiTinh,
                DiaChi = gv.DiaChi,
                NoiCongTac = gv.NoiCongTac,
                DienThoai = gv.DienThoai,
                Email = gv.Email,
                ChuyenMon = gv.ChuyenMon,
                KinhNghiem = gv.KinhNghiem
            };
        }

        public GiaoVienVM Delete(string id)
        {
            var value_gv = _context.giaovien.SingleOrDefault(gv => gv.MaGiaoVien == id);
            if (value_gv != null)
            {
                _context.Remove(value_gv);
                _context.SaveChanges();
            }
            //return StatusCodes.Status204NoContent();
            return null;
        }
        public List<GiaoVienVM> GetAll()
        {
           var value_gv = _context.giaovien.Select(gv => new GiaoVienVM
           {
               MaGiaoVien = gv.MaGiaoVien,
               TenGiaoVien = gv.HoTen,
               NgaySinh = gv.NgaySinh,
               GioiTinh = gv.GioiTinh,
               DiaChi = gv.DiaChi,
               NoiCongTac = gv.NoiCongTac,
               DienThoai = gv.DienThoai,
               Email = gv.Email,
               ChuyenMon = gv.ChuyenMon,
               KinhNghiem = gv.KinhNghiem
           });
            return value_gv.ToList();
        }

        public GiaoVienVM GetByID(string id)
        {
            var value_gv = _context.giaovien.SingleOrDefault(gv => gv.MaGiaoVien == id);
            if (value_gv != null)
            {
                return new GiaoVienVM
                {
                    MaGiaoVien = value_gv.MaGiaoVien,
                    TenGiaoVien = value_gv.HoTen,
                    NgaySinh = value_gv.NgaySinh,
                    GioiTinh = value_gv.GioiTinh,
                    DiaChi = value_gv.DiaChi,
                    NoiCongTac = value_gv.NoiCongTac,
                    DienThoai = value_gv.DienThoai,
                    Email = value_gv.Email,
                    ChuyenMon = value_gv.ChuyenMon,
                    KinhNghiem = value_gv.KinhNghiem
                };
            }
            return null;

        }
        public GiaoVienVM Update(GiaoVienVM gv)
        {
            var value_gv = _context.giaovien
                .SingleOrDefault(x => x.MaGiaoVien == gv.MaGiaoVien);

            if (value_gv == null)
                return null;

            value_gv.HoTen = gv.TenGiaoVien;
            value_gv.NgaySinh = gv.NgaySinh;
            value_gv.GioiTinh = gv.GioiTinh;
            value_gv.DiaChi = gv.DiaChi;
            value_gv.NoiCongTac = gv.NoiCongTac;
            value_gv.DienThoai = gv.DienThoai;
            value_gv.Email = gv.Email;
            value_gv.ChuyenMon = gv.ChuyenMon;
            value_gv.KinhNghiem = gv.KinhNghiem;

            _context.SaveChanges();

            return new GiaoVienVM
            {
                MaGiaoVien = value_gv.MaGiaoVien,
                TenGiaoVien = value_gv.HoTen,
                NgaySinh = value_gv.NgaySinh,
                GioiTinh = value_gv.GioiTinh,
                DiaChi = value_gv.DiaChi,
                NoiCongTac = value_gv.NoiCongTac,
                DienThoai = value_gv.DienThoai,
                Email = value_gv.Email,
                ChuyenMon = value_gv.ChuyenMon,
                KinhNghiem = value_gv.KinhNghiem
            };
        }

    }
}
