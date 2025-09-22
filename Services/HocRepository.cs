using Lab6.Models;

namespace Lab6.Services
{
    public class HocRepository : IHocRepository
    {
        private readonly AppDbContext _context;

        public HocRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<HocVM> GetAll()
        {
            return _context.hoc.Select(h => new HocVM
            {
                MaHocVien = h.MaHocVien,
                MaMonHoc = h.MaMonHoc,
                NgayBatDauHoc = h.NgayBatDauHoc,
                NgayKetThucHoc = h.NgayKetThucHoc,
                TrangThai = h.TrangThai
            }).ToList();
        }

        public HocVM? GetByID(string maHocVien, string maMonHoc)
        {
            var h = _context.hoc
                .SingleOrDefault(x => x.MaHocVien == maHocVien && x.MaMonHoc == maMonHoc);
            if (h == null) return null;

            return new HocVM
            {
                MaHocVien = h.MaHocVien,
                MaMonHoc = h.MaMonHoc,
                NgayBatDauHoc = h.NgayBatDauHoc,
                NgayKetThucHoc = h.NgayKetThucHoc,
                TrangThai = h.TrangThai
            };
        }

        public HocVM Add(HocVM hoc)
        {
            var entity = new Hoc
            {
                MaHocVien = hoc.MaHocVien,
                MaMonHoc = hoc.MaMonHoc,
                NgayBatDauHoc = hoc.NgayBatDauHoc,
                NgayKetThucHoc = hoc.NgayKetThucHoc,
                TrangThai = hoc.TrangThai
            };

            _context.hoc.Add(entity);
            _context.SaveChanges();

            return hoc;
        }

        public HocVM? Update(HocVM hoc)
        {
            var entity = _context.hoc
                .SingleOrDefault(x => x.MaHocVien == hoc.MaHocVien && x.MaMonHoc == hoc.MaMonHoc);

            if (entity == null) return null;

            entity.NgayBatDauHoc = hoc.NgayBatDauHoc;
            entity.NgayKetThucHoc = hoc.NgayKetThucHoc;
            entity.TrangThai = hoc.TrangThai;

            _context.SaveChanges();
            return hoc;
        }

        public HocVM? Delete(string maHocVien, string maMonHoc)
        {
            var entity = _context.hoc
                .SingleOrDefault(x => x.MaHocVien == maHocVien && x.MaMonHoc == maMonHoc);

            if (entity == null) return null;

            _context.hoc.Remove(entity);
            _context.SaveChanges();

            return new HocVM
            {
                MaHocVien = entity.MaHocVien,
                MaMonHoc = entity.MaMonHoc,
                NgayBatDauHoc = entity.NgayBatDauHoc,
                NgayKetThucHoc = entity.NgayKetThucHoc,
                TrangThai = entity.TrangThai
            };
        }
    }
}
