using Lab6.Models;

namespace Lab6.Services
{
    public interface IHocVienRepository
    {
        List<HocVienVM> GetAll();
        HocVienVM GetByID(string id);
        HocVienVM Add(HocVienVM hv);
        HocVienVM Update(HocVienVM hv);
        HocVienVM Delete(string id);
    }
}
