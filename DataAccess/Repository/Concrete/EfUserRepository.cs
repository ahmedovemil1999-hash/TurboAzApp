using System.Linq.Expressions;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;

namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfUserRepository : IUserRepository
    {
        private readonly TurboDbContext _context;
        public EfUserRepository(TurboDbContext context) { _context = context; }

        public void Add(User entity) { _context.Users.Add(entity); _context.SaveChanges(); }
        public void Delete(User entity) { _context.Users.Remove(entity); _context.SaveChanges(); }
        public void Update(User entity) { _context.Users.Update(entity); _context.SaveChanges(); }
        public User Get(Expression<Func<User, bool>> filter) => _context.Users.SingleOrDefault(filter);
        public List<User> GetAll(Expression<Func<User, bool>> filter = null) => filter == null ? _context.Users.ToList() : _context.Users.Where(filter).ToList();
    }
}
