using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Reflection;
using TurboAzApp.Entities.Abstract;

namespace TurboAzApp.Entities.Concrete

{
    public class Car : BaseId
    {
        // Standart xüsusiyyətlər
        public int Year { get; set; }
        public decimal Price { get; set; }
        public double EngineVolume { get; set; }
        public int HorsePower { get; set; }
        public string? Color { get; set; }
        public int Mileage { get; set; }

        // Foreign Keys (Xarici açarlar)
        public int BanTypeId { get; set; }
        public virtual BanType BanType { get; set; }

        public int FuelTypeId { get; set; }
        public virtual FuelType FuelType { get; set; }

        public int TransmissionId { get; set; }
        public virtual Transmission Transmission { get; set; }

        public int CityId { get; set; }
        public virtual City City { get; set; }

        public int VehicleModelId { get; set; }
        public virtual VehicleModel VehicleModel { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; }

        public virtual ICollection<CarFeature> CarFeatures { get; set; } = new List<CarFeature>();
    }
}