using System.Linq.Expressions;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;

namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfTransmissionRepository : ITransmissionRepository
    {
        private readonly TurboDbContext _context;
        public EfTransmissionRepository(TurboDbContext context) { _context = context; }

        public void Add(Transmission entity) { _context.Transmissions.Add(entity); _context.SaveChanges(); }
        public void Delete(Transmission entity) { _context.Transmissions.Remove(entity); _context.SaveChanges(); }
        public void Update(Transmission entity) { _context.Transmissions.Update(entity); _context.SaveChanges(); }
        public Transmission Get(Expression<Func<Transmission, bool>> filter) => _context.Transmissions.SingleOrDefault(filter);
        public List<Transmission> GetAll(Expression<Func<Transmission, bool>> filter = null) => filter == null ? _context.Transmissions.ToList() : _context.Transmissions.Where(filter).ToList();
    }
}
