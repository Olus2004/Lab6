using Lab6.Models;
using System.Collections.Generic;

namespace Lab6.Services
{
    public interface ILopHocRepository
    {
        List<LopHocVM> GetAll();
        LopHocVM? GetByID(string maLop);
        LopHocVM Add(LopHocVM lopHoc);
        LopHocVM? Update(LopHocVM lopHoc);
        LopHocVM? Delete(string maLop);
    }
}
