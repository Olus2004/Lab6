using Lab6.Models;

namespace Lab6.Services
{
    public interface IDiemRepository
    {
        List<DiemVM> GetAll();
        DiemVM? GetByID(string maDiem);
        DiemVM Add(DiemVM diem);
        DiemVM? Update(DiemVM diem);
        DiemVM? Delete(string maDiem);
    }
}
