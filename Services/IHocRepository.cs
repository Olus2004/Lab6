using Lab6.Models;

namespace Lab6.Services
{
    public interface IHocRepository
    {
        List<HocVM> GetAll();
        HocVM? GetByID(string maHocVien, string maMonHoc);
        HocVM Add(HocVM hoc);
        HocVM? Update(HocVM hoc);
        HocVM? Delete(string maHocVien, string maMonHoc);
    }
}
