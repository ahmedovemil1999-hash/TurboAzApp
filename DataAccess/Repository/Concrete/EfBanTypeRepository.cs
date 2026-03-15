using System.Linq.Expressions;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;

namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfBanTypeRepository : IBanTypeRepository
    {
        private readonly TurboDbContext _context;
        public EfBanTypeRepository(TurboDbContext context) { _context = context; }

        public void Add(BanType entity) { _context.BanTypes.Add(entity); _context.SaveChanges(); }
        public void Delete(BanType entity) { _context.BanTypes.Remove(entity); _context.SaveChanges(); }
        public void Update(BanType entity) { _context.BanTypes.Update(entity); _context.SaveChanges(); }
        public BanType Get(Expression<Func<BanType, bool>> filter) => _context.BanTypes.SingleOrDefault(filter);
        public List<BanType> GetAll(Expression<Func<BanType, bool>> filter = null) => filter == null ? _context.BanTypes.ToList() : _context.BanTypes.Where(filter).ToList();
    }
}
