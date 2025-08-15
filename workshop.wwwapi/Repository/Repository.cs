using Microsoft.EntityFrameworkCore;
using workshop.wwwapi.Data;
using workshop.wwwapi.Models;

namespace workshop.wwwapi.Repository
{
    public class Repository : IRepository
    {
        private DataContext _db;
        public Repository(DataContext db)
        {
            _db = db;

            db.Add(new Band() { Id = 1, Genre = "Rock", MemberCount = 4, Name = "Johansons"});
        }


        public async Task<List<Band>> Get()
        {
            return await _db.Bands.ToListAsync();
        }


        public async Task<Band> Delete(int id)
        {
            var target = await _db.Bands.FindAsync(id);
            _db.Bands.Remove(target);
            await _db.SaveChangesAsync();
            return target;
        }


        public async Task<Band> GetById(int id)
        {
            return await _db.Bands.FindAsync(id);
        }

        public Task<Band> Update(int id, Band model)
        {
            throw new NotImplementedException();
        }
    }
}
