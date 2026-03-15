using System.Linq.Expressions;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;

namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfFeatureRepository : IFeatureRepository
    {
        private readonly TurboDbContext _context;
        public EfFeatureRepository(TurboDbContext context) { _context = context; }

        public void Add(Feature entity) { _context.Features.Add(entity); _context.SaveChanges(); }
        public void Delete(Feature entity) { _context.Features.Remove(entity); _context.SaveChanges(); }
        public void Update(Feature entity) { _context.Features.Update(entity); _context.SaveChanges(); }
        public Feature Get(Expression<Func<Feature, bool>> filter) => _context.Features.SingleOrDefault(filter);
        public List<Feature> GetAll(Expression<Func<Feature, bool>> filter = null) => filter == null ? _context.Features.ToList() : _context.Features.Where(filter).ToList();
    }
}
