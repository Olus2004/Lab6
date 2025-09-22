using Lab6.Models;

namespace Lab6.Services
{
    public interface IDayRepository
    {
        List<DayVM> GetAll();
        DayVM? GetByID(string maGiaoVien, string maLop);
        DayVM Add(DayVM day);
        DayVM? Update(DayVM day);
        DayVM? Delete(string maGiaoVien, string maLop);
    }
}
