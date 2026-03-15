using System.Linq.Expressions;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.DataAccess.Repository.Abstract;
using TurboAzApp.DataAccess;

namespace TurboAzApp.DataAccess.Repository.Concrete
{
    public class EfVehicleModelRepository : IVehicleModelRepository
    {
        private readonly TurboDbContext _context;
        public EfVehicleModelRepository(TurboDbContext context) { _context = context; }

        public void Add(VehicleModel entity) { _context.VehicleModels.Add(entity); _context.SaveChanges(); }
        public void Delete(VehicleModel entity) { _context.VehicleModels.Remove(entity); _context.SaveChanges(); }
        public void Update(VehicleModel entity) { _context.VehicleModels.Update(entity); _context.SaveChanges(); }
        public VehicleModel Get(Expression<Func<VehicleModel, bool>> filter) => _context.VehicleModels.SingleOrDefault(filter);
        public List<VehicleModel> GetAll(Expression<Func<VehicleModel, bool>> filter = null) => filter == null ? _context.VehicleModels.ToList() : _context.VehicleModels.Where(filter).ToList();
    }
}
