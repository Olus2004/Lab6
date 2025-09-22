using Lab6.Models;

namespace Lab6.Services
{
    public class ChungChiRepository : IChungChiRepository
    {
        private readonly AppDbContext _context;

        public ChungChiRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<ChungChiVM> GetAll()
        {
            return _context.chungchi.Select(cc => new ChungChiVM
            {
                MaChungChi = cc.MaChungChi,
                MaHocVien = cc.MaHocVien,
                MaMonHoc = cc.MaMonHoc,
                NgayCap = cc.NgayCap,
                DiemTongKet = cc.DiemTongKet,
                XepLoai = cc.XepLoai,
                TrangThai = cc.TrangThai,
                SoSeri = cc.SoSeri,
                GhiChu = cc.GhiChu,
                NgayTao = cc.NgayTao
            }).ToList();
        }

        public ChungChiVM? GetByID(string id)
        {
            var cc = _context.chungchi.SingleOrDefault(x => x.MaChungChi == id);
            if (cc == null) return null;

            return new ChungChiVM
            {
                MaChungChi = cc.MaChungChi,
                MaHocVien = cc.MaHocVien,
                MaMonHoc = cc.MaMonHoc,
                NgayCap = cc.NgayCap,
                DiemTongKet = cc.DiemTongKet,
                XepLoai = cc.XepLoai,
                TrangThai = cc.TrangThai,
                SoSeri = cc.SoSeri,
                GhiChu = cc.GhiChu,
                NgayTao = cc.NgayTao
            };
        }

        public ChungChiVM Add(ChungChiVM cc)
        {
            var entity = new ChungChi
            {
                MaChungChi = cc.MaChungChi,
                MaHocVien = cc.MaHocVien,
                MaMonHoc = cc.MaMonHoc,
                NgayCap = cc.NgayCap,
                DiemTongKet = cc.DiemTongKet,
                TrangThai = cc.TrangThai,
                SoSeri = cc.SoSeri,
                GhiChu = cc.GhiChu,
                NgayTao = cc.NgayTao ?? DateTime.Now
            };

            _context.chungchi.Add(entity);
            _context.SaveChanges();

            return cc;
        }

        public ChungChiVM? Update(ChungChiVM cc)
        {
            var entity = _context.chungchi.SingleOrDefault(x => x.MaChungChi == cc.MaChungChi);
            if (entity == null) return null;

            entity.MaHocVien = cc.MaHocVien;
            entity.MaMonHoc = cc.MaMonHoc;
            entity.NgayCap = cc.NgayCap;
            entity.DiemTongKet = cc.DiemTongKet;
            entity.TrangThai = cc.TrangThai;
            entity.SoSeri = cc.SoSeri;
            entity.GhiChu = cc.GhiChu;
            entity.NgayTao = cc.NgayTao ?? entity.NgayTao;

            _context.SaveChanges();
            return cc;
        }

        public ChungChiVM? Delete(string id)
        {
            var entity = _context.chungchi.SingleOrDefault(x => x.MaChungChi == id);
            if (entity == null) return null;

            _context.chungchi.Remove(entity);
            _context.SaveChanges();

            return new ChungChiVM
            {
                MaChungChi = entity.MaChungChi,
                MaHocVien = entity.MaHocVien,
                MaMonHoc = entity.MaMonHoc,
                NgayCap = entity.NgayCap,
                DiemTongKet = entity.DiemTongKet,
                XepLoai = entity.XepLoai,
                TrangThai = entity.TrangThai,
                SoSeri = entity.SoSeri,
                GhiChu = entity.GhiChu,
                NgayTao = entity.NgayTao
            };
        }
    }
}
