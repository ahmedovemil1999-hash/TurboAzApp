using System.Linq.Expressions;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;

namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfColorRepository : IColorRepository
    {
        private readonly TurboDbContext _context;
        public EfColorRepository(TurboDbContext context) { _context = context; }

        public void Add(TurboAzApp.Entities.Concrete.Color entity) { _context.Colors.Add(entity); _context.SaveChanges(); }
        public void Delete(TurboAzApp.Entities.Concrete.Color entity) { _context.Colors.Remove(entity); _context.SaveChanges(); }
        public void Update(TurboAzApp.Entities.Concrete.Color entity) { _context.Colors.Update(entity); _context.SaveChanges(); }
        public TurboAzApp.Entities.Concrete.Color Get(Expression<Func<TurboAzApp.Entities.Concrete.Color, bool>> filter) => _context.Colors.SingleOrDefault(filter);
        public List<TurboAzApp.Entities.Concrete.Color> GetAll(Expression<Func<TurboAzApp.Entities.Concrete.Color, bool>> filter = null) => filter == null ? _context.Colors.ToList() : _context.Colors.Where(filter).ToList();
    }
}