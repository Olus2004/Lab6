using Lab6.Models;

namespace Lab6.Services
{
    public interface IChungChiRepository
    {
        List<ChungChiVM> GetAll();
        ChungChiVM? GetByID(string id);
        ChungChiVM Add(ChungChiVM cc);
        ChungChiVM? Update(ChungChiVM cc);
        ChungChiVM? Delete(string id);
    }
}
