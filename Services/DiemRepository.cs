using Lab6.Models;

namespace Lab6.Services
{
    public class DiemRepository : IDiemRepository
    {
        private readonly AppDbContext _context;

        public DiemRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<DiemVM> GetAll()
        {
            return _context.diem.Select(d => new DiemVM
            {
                MaDiem = d.MaDiem,
                MaHocVien = d.MaHocVien,
                MaMonHoc = d.MaMonHoc,
                DiemLyThuyet = d.DiemLyThuyet,
                DiemThucHanh = d.DiemThucHanh,
                NgayThi = d.NgayThi,
                LanThi = d.LanThi,
                DiemTrungBinh = d.DiemTrungBinh,
                KetQua = d.KetQua,
                GhiChu = d.GhiChu,
                NgayNhap = d.NgayNhap
            }).ToList();
        }

        public DiemVM? GetByID(string maDiem)
        {
            var d = _context.diem.SingleOrDefault(x => x.MaDiem == maDiem);
            if (d == null) return null;

            return new DiemVM
            {
                MaDiem = d.MaDiem,
                MaHocVien = d.MaHocVien,
                MaMonHoc = d.MaMonHoc,
                DiemLyThuyet = d.DiemLyThuyet,
                DiemThucHanh = d.DiemThucHanh,
                NgayThi = d.NgayThi,
                LanThi = d.LanThi,
                DiemTrungBinh = d.DiemTrungBinh,
                KetQua = d.KetQua,
                GhiChu = d.GhiChu,
                NgayNhap = d.NgayNhap
            };
        }

        public DiemVM Add(DiemVM diem)
        {
            var entity = new Diem
            {
                MaDiem = diem.MaDiem,
                MaHocVien = diem.MaHocVien,
                MaMonHoc = diem.MaMonHoc,
                DiemLyThuyet = diem.DiemLyThuyet,
                DiemThucHanh = diem.DiemThucHanh,
                NgayThi = diem.NgayThi,
                LanThi = diem.LanThi,
                GhiChu = diem.GhiChu,
                NgayNhap = diem.NgayNhap
            };

            entity.CapNhatDiem(); // tính lại điểm TB và kết quả

            _context.diem.Add(entity);
            _context.SaveChanges();
            return diem;
        }

        public DiemVM? Update(DiemVM diem)
        {
            var entity = _context.diem.SingleOrDefault(x => x.MaDiem == diem.MaDiem);
            if (entity == null) return null;

            entity.MaHocVien = diem.MaHocVien;
            entity.MaMonHoc = diem.MaMonHoc;
            entity.DiemLyThuyet = diem.DiemLyThuyet;
            entity.DiemThucHanh = diem.DiemThucHanh;
            entity.NgayThi = diem.NgayThi;
            entity.LanThi = diem.LanThi;
            entity.GhiChu = diem.GhiChu;
            entity.NgayNhap = diem.NgayNhap;

            entity.CapNhatDiem();

            _context.SaveChanges();
            return diem;
        }

        public DiemVM? Delete(string maDiem)
        {
            var entity = _context.diem.SingleOrDefault(x => x.MaDiem == maDiem);
            if (entity == null) return null;

            _context.diem.Remove(entity);
            _context.SaveChanges();

            return new DiemVM
            {
                MaDiem = entity.MaDiem,
                MaHocVien = entity.MaHocVien,
                MaMonHoc = entity.MaMonHoc,
                DiemLyThuyet = entity.DiemLyThuyet,
                DiemThucHanh = entity.DiemThucHanh,
                NgayThi = entity.NgayThi,
                LanThi = entity.LanThi,
                DiemTrungBinh = entity.DiemTrungBinh,
                KetQua = entity.KetQua,
                GhiChu = entity.GhiChu,
                NgayNhap = entity.NgayNhap
            };
        }
    }
}
