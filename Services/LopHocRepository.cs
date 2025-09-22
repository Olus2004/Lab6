using Lab6.Models;

namespace Lab6.Services
{
    public class LopHocRepository : ILopHocRepository
    {
        private readonly AppDbContext _context;

        public LopHocRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<LopHocVM> GetAll()
        {
            return _context.lophoc.Select(l => new LopHocVM
            {
                MaLop = l.MaLop,
                TenLop = l.TenLop,
                SoHocVienDuKien = l.SoHocVienDuKien,
                SoHocVienThucTe = l.SoHocVienThucTe,
                NgayBatDau = l.NgayBatDau,
                NgayKetThuc = l.NgayKetThuc,
                ThoiGianHoc = l.ThoiGianHoc,
                PhongHoc = l.PhongHoc,
                TrangThai = l.TrangThai,
                MaKhoaHoc = l.MaKhoaHoc,
                MaMonHoc = l.MaMonHoc,
                MaGiaoVien = l.MaGiaoVien
            }).ToList();
        }

        public LopHocVM? GetByID(string maLop)
        {
            var l = _context.lophoc.SingleOrDefault(x => x.MaLop == maLop);
            if (l == null) return null;

            return new LopHocVM
            {
                MaLop = l.MaLop,
                TenLop = l.TenLop,
                SoHocVienDuKien = l.SoHocVienDuKien,
                SoHocVienThucTe = l.SoHocVienThucTe,
                NgayBatDau = l.NgayBatDau,
                NgayKetThuc = l.NgayKetThuc,
                ThoiGianHoc = l.ThoiGianHoc,
                PhongHoc = l.PhongHoc,
                TrangThai = l.TrangThai,
                MaKhoaHoc = l.MaKhoaHoc,
                MaMonHoc = l.MaMonHoc,
                MaGiaoVien = l.MaGiaoVien
            };
        }

        public LopHocVM Add(LopHocVM lopHoc)
        {
            var entity = new LopHoc
            {
                MaLop = lopHoc.MaLop,
                TenLop = lopHoc.TenLop,
                SoHocVienDuKien = lopHoc.SoHocVienDuKien,
                SoHocVienThucTe = lopHoc.SoHocVienThucTe,
                NgayBatDau = lopHoc.NgayBatDau,
                NgayKetThuc = lopHoc.NgayKetThuc,
                ThoiGianHoc = lopHoc.ThoiGianHoc,
                PhongHoc = lopHoc.PhongHoc,
                TrangThai = lopHoc.TrangThai,
                MaKhoaHoc = lopHoc.MaKhoaHoc,
                MaMonHoc = lopHoc.MaMonHoc,
                MaGiaoVien = lopHoc.MaGiaoVien
            };

            _context.lophoc.Add(entity);
            _context.SaveChanges();

            return lopHoc;
        }

        public LopHocVM? Update(LopHocVM lopHoc)
        {
            var entity = _context.lophoc.SingleOrDefault(x => x.MaLop == lopHoc.MaLop);
            if (entity == null) return null;

            entity.TenLop = lopHoc.TenLop;
            entity.SoHocVienDuKien = lopHoc.SoHocVienDuKien;
            entity.SoHocVienThucTe = lopHoc.SoHocVienThucTe;
            entity.NgayBatDau = lopHoc.NgayBatDau;
            entity.NgayKetThuc = lopHoc.NgayKetThuc;
            entity.ThoiGianHoc = lopHoc.ThoiGianHoc;
            entity.PhongHoc = lopHoc.PhongHoc;
            entity.TrangThai = lopHoc.TrangThai;
            entity.MaKhoaHoc = lopHoc.MaKhoaHoc;
            entity.MaMonHoc = lopHoc.MaMonHoc;
            entity.MaGiaoVien = lopHoc.MaGiaoVien;

            _context.SaveChanges();
            return lopHoc;
        }

        public LopHocVM? Delete(string maLop)
        {
            var entity = _context.lophoc.SingleOrDefault(x => x.MaLop == maLop);
            if (entity == null) return null;

            _context.lophoc.Remove(entity);
            _context.SaveChanges();

            return new LopHocVM
            {
                MaLop = entity.MaLop,
                TenLop = entity.TenLop,
                SoHocVienDuKien = entity.SoHocVienDuKien,
                SoHocVienThucTe = entity.SoHocVienThucTe,
                NgayBatDau = entity.NgayBatDau,
                NgayKetThuc = entity.NgayKetThuc,
                ThoiGianHoc = entity.ThoiGianHoc,
                PhongHoc = entity.PhongHoc,
                TrangThai = entity.TrangThai,
                MaKhoaHoc = entity.MaKhoaHoc,
                MaMonHoc = entity.MaMonHoc,
                MaGiaoVien = entity.MaGiaoVien
            };
        }
    }
}
