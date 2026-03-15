using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Abstract;

namespace TurboAzApp.Entities.Concrete
{
    public class CarFeature : BaseId
    {
        public int CarId { get; set; }
        public virtual Car Car { get; set; }

        public int FeatureId { get; set; }
        public virtual Feature Feature { get; set; }
    }
}
