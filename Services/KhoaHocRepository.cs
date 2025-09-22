using System.Linq;

namespace Lab6.Models
{
    public class KhoaHocRepository : IKhoaHocRepository
    {
        private readonly AppDbContext _context;

        public KhoaHocRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<KhoaHocVM> GetAll()
        {
            return _context.khoahoc.Select(k => new KhoaHocVM
            {
                MaKhoaHoc = k.MaKhoaHoc,
                TenKhoaHoc = k.TenKhoaHoc,
                NgayKhaiGiang = k.NgayKhaiGiang,
                TrangThai = k.TrangThai,
                NgayTao = k.NgayTao
            }).ToList();
        }

        public KhoaHocVM? GetByID(string maKhoaHoc)
        {
            var k = _context.khoahoc.SingleOrDefault(x => x.MaKhoaHoc == maKhoaHoc);
            if (k == null) return null;

            return new KhoaHocVM
            {
                MaKhoaHoc = k.MaKhoaHoc,
                TenKhoaHoc = k.TenKhoaHoc,
                NgayKhaiGiang = k.NgayKhaiGiang,
                TrangThai = k.TrangThai,
                NgayTao = k.NgayTao
            };
        }

        public KhoaHocVM Add(KhoaHocVM khoaHoc)
        {
            var entity = new KhoaHoc
            {
                MaKhoaHoc = khoaHoc.MaKhoaHoc,
                TenKhoaHoc = khoaHoc.TenKhoaHoc,
                NgayKhaiGiang = khoaHoc.NgayKhaiGiang,
                TrangThai = khoaHoc.TrangThai,
                NgayTao = khoaHoc.NgayTao
            };

            _context.khoahoc.Add(entity);
            _context.SaveChanges();

            return khoaHoc;
        }

        public KhoaHocVM? Update(KhoaHocVM khoaHoc)
        {
            var entity = _context.khoahoc.SingleOrDefault(x => x.MaKhoaHoc == khoaHoc.MaKhoaHoc);
            if (entity == null) return null;

            entity.TenKhoaHoc = khoaHoc.TenKhoaHoc;
            entity.NgayKhaiGiang = khoaHoc.NgayKhaiGiang;
            entity.TrangThai = khoaHoc.TrangThai;
            entity.NgayTao = khoaHoc.NgayTao;

            _context.SaveChanges();
            return khoaHoc;
        }

        public KhoaHocVM? Delete(string maKhoaHoc)
        {
            var entity = _context.khoahoc.SingleOrDefault(x => x.MaKhoaHoc == maKhoaHoc);
            if (entity == null) return null;

            _context.khoahoc.Remove(entity);
            _context.SaveChanges();

            return new KhoaHocVM
            {
                MaKhoaHoc = entity.MaKhoaHoc,
                TenKhoaHoc = entity.TenKhoaHoc,
                NgayKhaiGiang = entity.NgayKhaiGiang,
                TrangThai = entity.TrangThai,
                NgayTao = entity.NgayTao
            };
        }
    }
}
