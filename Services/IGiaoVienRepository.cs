using Lab6.Models;

namespace Lab6.Services
{
    public interface IGiaoVienRepository
    {
        List<GiaoVienVM> GetAll();
        GiaoVienVM GetByID(string id);
        GiaoVienVM Add (GiaoVienVM gv);
        GiaoVienVM Update (GiaoVienVM gv);
        GiaoVienVM Delete (string id);
    }
}
    