using System.Linq.Expressions;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;

namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfCarFeatureRepository : ICarFeatureRepository
    {
        private readonly TurboDbContext _context;
        public EfCarFeatureRepository(TurboDbContext context) { _context = context; }

        public void Add(CarFeature entity) { _context.CarFeatures.Add(entity); _context.SaveChanges(); }
        public void Delete(CarFeature entity) { _context.CarFeatures.Remove(entity); _context.SaveChanges(); }
        public void Update(CarFeature entity) { _context.CarFeatures.Update(entity); _context.SaveChanges(); }
        public CarFeature Get(Expression<Func<CarFeature, bool>> filter) => _context.CarFeatures.SingleOrDefault(filter);
        public List<CarFeature> GetAll(Expression<Func<CarFeature, bool>> filter = null) => filter == null ? _context.CarFeatures.ToList() : _context.CarFeatures.Where(filter).ToList();
    }
}
