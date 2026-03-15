using System.Linq.Expressions;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;

namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfFuelTypeRepository : IFuelTypeRepository
    {
        private readonly TurboDbContext _context;
        public EfFuelTypeRepository(TurboDbContext context) { _context = context; }

        public void Add(FuelType entity) { _context.FuelTypes.Add(entity); _context.SaveChanges(); }
        public void Delete(FuelType entity) { _context.FuelTypes.Remove(entity); _context.SaveChanges(); }
        public void Update(FuelType entity) { _context.FuelTypes.Update(entity); _context.SaveChanges(); }
        public FuelType Get(Expression<Func<FuelType, bool>> filter) => _context.FuelTypes.SingleOrDefault(filter);
        public List<FuelType> GetAll(Expression<Func<FuelType, bool>> filter = null) => filter == null ? _context.FuelTypes.ToList() : _context.FuelTypes.Where(filter).ToList();
    }
}
