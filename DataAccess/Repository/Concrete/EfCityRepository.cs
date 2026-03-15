using System.Linq.Expressions;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;

namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfCityRepository : ICityRepository
    {
        private readonly TurboDbContext _context;
        public EfCityRepository(TurboDbContext context) { _context = context; }

        public void Add(City entity) { _context.Cities.Add(entity); _context.SaveChanges(); }
        public void Delete(City entity) { _context.Cities.Remove(entity); _context.SaveChanges(); }
        public void Update(City entity) { _context.Cities.Update(entity); _context.SaveChanges(); }
        public City Get(Expression<Func<City, bool>> filter) => _context.Cities.SingleOrDefault(filter);
        public List<City> GetAll(Expression<Func<City, bool>> filter = null) => filter == null ? _context.Cities.ToList() : _context.Cities.Where(filter).ToList();
    }
}
