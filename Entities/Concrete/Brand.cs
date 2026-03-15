using TurboAzApp.Entities.Abstract;
using TurboAzApp.Entities.Concrete;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

public class Brand : BaseId
{
    public string Name { get; set; }
    public virtual ICollection<VehicleModel>VehicleModels { get; set; } = new List<VehicleModel>();
}