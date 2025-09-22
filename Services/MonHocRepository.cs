using Lab6.Models;

namespace Lab6.Services
{
    public class MonHocRepository : IMonHocRepository
    {
        private readonly AppDbContext _context;

        public MonHocRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<MonHocVM> GetAll()
        {
            return _context.monhoc.Select(m => new MonHocVM
            {
                MaMonHoc = m.MaMonHoc,
                TenMonHoc = m.TenMonHoc,
                CapDo = m.CapDo,
                SoTiet = m.SoTiet,
                HocPhi = m.HocPhi,
                MoTa = m.MoTa
            }).ToList();
        }

        public MonHocVM? GetByID(string maMonHoc)
        {
            var m = _context.monhoc.SingleOrDefault(x => x.MaMonHoc == maMonHoc);
            if (m == null) return null;

            return new MonHocVM
            {
                MaMonHoc = m.MaMonHoc,
                TenMonHoc = m.TenMonHoc,
                CapDo = m.CapDo,
                SoTiet = m.SoTiet,
                HocPhi = m.HocPhi,
                MoTa = m.MoTa
            };
        }

        public MonHocVM Add(MonHocVM monHoc)
        {
            var entity = new MonHoc
            {
                MaMonHoc = monHoc.MaMonHoc,
                TenMonHoc = monHoc.TenMonHoc,
                CapDo = monHoc.CapDo,
                SoTiet = monHoc.SoTiet,
                HocPhi = monHoc.HocPhi,
                MoTa = monHoc.MoTa
            };

            _context.monhoc.Add(entity);
            _context.SaveChanges();

            return monHoc;
        }

        public MonHocVM? Update(MonHocVM monHoc)
        {
            var entity = _context.monhoc.SingleOrDefault(x => x.MaMonHoc == monHoc.MaMonHoc);
            if (entity == null) return null;

            entity.TenMonHoc = monHoc.TenMonHoc;
            entity.CapDo = monHoc.CapDo;
            entity.SoTiet = monHoc.SoTiet;
            entity.HocPhi = monHoc.HocPhi;
            entity.MoTa = monHoc.MoTa;

            _context.SaveChanges();
            return monHoc;
        }

        public MonHocVM? Delete(string maMonHoc)
        {
            var entity = _context.monhoc.SingleOrDefault(x => x.MaMonHoc == maMonHoc);
            if (entity == null) return null;

            _context.monhoc.Remove(entity);
            _context.SaveChanges();

            return new MonHocVM
            {
                MaMonHoc = entity.MaMonHoc,
                TenMonHoc = entity.TenMonHoc,
                CapDo = entity.CapDo,
                SoTiet = entity.SoTiet,
                HocPhi = entity.HocPhi,
                MoTa = entity.MoTa
            };
        }
    }
}
