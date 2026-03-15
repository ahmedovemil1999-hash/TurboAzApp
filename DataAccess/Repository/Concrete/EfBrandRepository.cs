using System.Linq.Expressions;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;

namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfBrandRepository : IBrandRepository
    {
        private readonly TurboDbContext _context;
        public EfBrandRepository(TurboDbContext context) { _context = context; }

        public void Add(Brand entity) { _context.Brands.Add(entity); _context.SaveChanges(); }
        public void Delete(Brand entity) { _context.Brands.Remove(entity); _context.SaveChanges(); }
        public void Update(Brand entity) { _context.Brands.Update(entity); _context.SaveChanges(); }
        public Brand Get(Expression<Func<Brand, bool>> filter) => _context.Brands.SingleOrDefault(filter);
        public List<Brand> GetAll(Expression<Func<Brand, bool>> filter = null) => filter == null ? _context.Brands.ToList() : _context.Brands.Where(filter).ToList();
    }
}
