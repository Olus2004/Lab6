using Lab6.Models;

namespace Lab6.Services
{
    public class DayRepository : IDayRepository
    {
        private readonly AppDbContext _context;

        public DayRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<DayVM> GetAll()
        {
            return _context.day.Select(d => new DayVM
            {
                MaGiaoVien = d.MaGiaoVien,
                MaLop = d.MaLop,
                NgayBatDau = d.NgayBatDau,
                NgayKetThuc = d.NgayKetThuc,
                SoTietDay = d.SoTietDay,
                GhiChu = d.GhiChu
            }).ToList();
        }

        public DayVM? GetByID(string maGiaoVien, string maLop)
        {
            var d = _context.day.SingleOrDefault(x => x.MaGiaoVien == maGiaoVien && x.MaLop == maLop);
            if (d == null) return null;

            return new DayVM
            {
                MaGiaoVien = d.MaGiaoVien,
                MaLop = d.MaLop,
                NgayBatDau = d.NgayBatDau,
                NgayKetThuc = d.NgayKetThuc,
                SoTietDay = d.SoTietDay,
                GhiChu = d.GhiChu
            };
        }

        public DayVM Add(DayVM day)
        {
            var entity = new Day
            {
                MaGiaoVien = day.MaGiaoVien,
                MaLop = day.MaLop,
                NgayBatDau = day.NgayBatDau,
                NgayKetThuc = day.NgayKetThuc,
                SoTietDay = day.SoTietDay,
                GhiChu = day.GhiChu
            };

            _context.day.Add(entity);
            _context.SaveChanges();
            return day;
        }

        public DayVM? Update(DayVM day)
        {
            var entity = _context.day.SingleOrDefault(x => x.MaGiaoVien == day.MaGiaoVien && x.MaLop == day.MaLop);
            if (entity == null) return null;

            entity.NgayBatDau = day.NgayBatDau;
            entity.NgayKetThuc = day.NgayKetThuc;
            entity.SoTietDay = day.SoTietDay;
            entity.GhiChu = day.GhiChu;

            _context.SaveChanges();
            return day;
        }

        public DayVM? Delete(string maGiaoVien, string maLop)
        {
            var entity = _context.day.SingleOrDefault(x => x.MaGiaoVien == maGiaoVien && x.MaLop == maLop);
            if (entity == null) return null;

            _context.day.Remove(entity);
            _context.SaveChanges();

            return new DayVM
            {
                MaGiaoVien = entity.MaGiaoVien,
                MaLop = entity.MaLop,
                NgayBatDau = entity.NgayBatDau,
                NgayKetThuc = entity.NgayKetThuc,
                SoTietDay = entity.SoTietDay,
                GhiChu = entity.GhiChu
            };
        }
    }
}
