using TurboAzApp.Entities.Abstract;

namespace TurboAzApp.Entities.Concrete
{
    public class BanType : BaseId
    {
        public string Name { get; set; } 
       
        public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}