using Lab6.Models;
using System.Collections.Generic;

namespace Lab6.Services
{
    public interface IMonHocRepository
    {
        List<MonHocVM> GetAll();
        MonHocVM? GetByID(string maMonHoc);
        MonHocVM Add(MonHocVM monHoc);
        MonHocVM? Update(MonHocVM monHoc);
        MonHocVM? Delete(string maMonHoc);
    }
}
