using System;
using System.Collections.Generic;
using TurboAzApp.Entities.Abstract;

namespace TurboAzApp.Entities.Concrete
{
    
    public class Color : BaseId
    {
        public string Name { get; set; }

        
        public ICollection<Car> Cars { get; set; }
    }
}
