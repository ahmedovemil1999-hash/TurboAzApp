using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Abstract;

namespace TurboAzApp.Entities.Concrete
{
    public class Feature : BaseId
    {
        public string Name { get; set; } 

     
        public virtual ICollection<CarFeature> CarFeatures { get; set; } = new List<CarFeature>();
    }
}
