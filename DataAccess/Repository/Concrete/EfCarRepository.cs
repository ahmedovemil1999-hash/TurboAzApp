using System.Linq.Expressions;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;


namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfCarRepository : ICarRepository
    {
        private readonly TurboDbContext _context;
        public EfCarRepository(TurboDbContext context) { _context = context; }

        public void Add(Car entity) { _context.Cars.Add(entity); _context.SaveChanges(); }
        public void Delete(Car entity) { _context.Cars.Remove(entity); _context.SaveChanges(); }
        public void Update(Car entity) { _context.Cars.Update(entity); _context.SaveChanges(); }
        public Car Get(Expression<Func<Car, bool>> filter) => _context.Cars.SingleOrDefault(filter);
        public List<Car> GetAll(Expression<Func<Car, bool>> filter = null) => filter == null ? _context.Cars.ToList() : _context.Cars.Where(filter).ToList();
    }
}
