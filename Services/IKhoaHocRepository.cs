using System.Collections.Generic;

namespace Lab6.Models
{
    public interface IKhoaHocRepository
    {
        List<KhoaHocVM> GetAll();
        KhoaHocVM? GetByID(string maKhoaHoc);
        KhoaHocVM Add(KhoaHocVM khoaHoc);
        KhoaHocVM? Update(KhoaHocVM khoaHoc);
        KhoaHocVM? Delete(string maKhoaHoc);
    }
}
