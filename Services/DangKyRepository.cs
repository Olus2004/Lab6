using Lab6.Models;

namespace Lab6.Services
{
    public class DangKyRepository : IDangKyRepository
    {
        private readonly AppDbContext _context;

        public DangKyRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<DangKyVM> GetAll()
        {
            return _context.dangky.Select(dk => new DangKyVM
            {
                MaDangKy = dk.MaDangKy,
                MaHocVien = dk.MaHocVien,
                MaLop = dk.MaLop,
                NgayDangKy = dk.NgayDangKy,
                BienLai = dk.BienLai,
                SoTienDong = dk.SoTienDong,
                TrangThaiDong = dk.TrangThaiDong,
                GhiChu = dk.GhiChu
            }).ToList();
        }

        public DangKyVM? GetByID(string id)
        {
            var dk = _context.dangky.SingleOrDefault(x => x.MaDangKy == id);
            if (dk == null) return null;

            return new DangKyVM
            {
                MaDangKy = dk.MaDangKy,
                MaHocVien = dk.MaHocVien,
                MaLop = dk.MaLop,
                NgayDangKy = dk.NgayDangKy,
                BienLai = dk.BienLai,
                SoTienDong = dk.SoTienDong,
                TrangThaiDong = dk.TrangThaiDong,
                GhiChu = dk.GhiChu
            };
        }

        public DangKyVM Add(DangKyVM dk)
        {
            var entity = new DangKy
            {
                MaDangKy = dk.MaDangKy,
                MaHocVien = dk.MaHocVien,
                MaLop = dk.MaLop,
                NgayDangKy = dk.NgayDangKy,
                BienLai = dk.BienLai,
                SoTienDong = dk.SoTienDong,
                TrangThaiDong = dk.TrangThaiDong,
                GhiChu = dk.GhiChu
            };

            _context.dangky.Add(entity);
            _context.SaveChanges();

            return dk;
        }

        public DangKyVM? Update(DangKyVM dk)
        {
            var entity = _context.dangky.SingleOrDefault(x => x.MaDangKy == dk.MaDangKy);
            if (entity == null) return null;

            entity.MaHocVien = dk.MaHocVien;
            entity.MaLop = dk.MaLop;
            entity.NgayDangKy = dk.NgayDangKy;
            entity.BienLai = dk.BienLai;
            entity.SoTienDong = dk.SoTienDong;
            entity.TrangThaiDong = dk.TrangThaiDong;
            entity.GhiChu = dk.GhiChu;

            _context.SaveChanges();
            return dk;
        }

        public DangKyVM? Delete(string id)
        {
            var entity = _context.dangky.SingleOrDefault(x => x.MaDangKy == id);
            if (entity == null) return null;

            _context.dangky.Remove(entity);
            _context.SaveChanges();

            return new DangKyVM
            {
                MaDangKy = entity.MaDangKy,
                MaHocVien = entity.MaHocVien,
                MaLop = entity.MaLop,
                NgayDangKy = entity.NgayDangKy,
                BienLai = entity.BienLai,
                SoTienDong = entity.SoTienDong,
                TrangThaiDong = entity.TrangThaiDong,
                GhiChu = entity.GhiChu
            };
        }
    }
}
