using workshop.wwwapi.Models;

namespace workshop.wwwapi.Repository
{
    public interface IRepository
    {
        Task<List<Band>> Get();
        Task<Band> GetById(int id);
        Task<Band> Delete(int id);
        Task<Band> Update(int id, Band model);
    }
}
