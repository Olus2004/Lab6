using Lab6.Models;

namespace Lab6.Services
{
    public interface IDangKyRepository
    {
        List<DangKyVM> GetAll();
        DangKyVM? GetByID(string id);
        DangKyVM Add(DangKyVM dk);
        DangKyVM? Update(DangKyVM dk);
        DangKyVM? Delete(string id);
    }
}
