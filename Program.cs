using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using TurboAzApp.DataAccess;
using TurboAzApp.Entities.Concrete;
using TurboAzApp.Helpers;

namespace TurboAzApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using var context = new TurboDbContext();

            SeedData(context);

            while (true)
            {
                Console.Clear();
                MenuHelper.ShowMainMenu();

                string input = Console.ReadLine();
                if (!int.TryParse(input, out int choice)) continue;

                switch (choice)
                {
                    case 1:
                        ShowAllAds(context);
                        break;
                    case 2:
                        SearchCars(context);
                        break;
                    case 3:
                        CreateNewAd(context);
                        break;
                    case 4:
                        DeleteAd(context);
                        break;
                    case 0:
                        return;
                    default:
                        ConsoleHelper.WriteError("\nYanlış seçim! Yenidən cəhd edin.");
                        System.Threading.Thread.Sleep(1000);
                        break;
                }
            }
        }

        static void CreateNewAd(TurboDbContext db)
        {
            Console.Clear();
            MenuHelper.ShowHeader("--- YENİ ELAN YERLƏŞDİR ---");

            var brands = db.Brands.AsNoTracking().ToList();
            var selectedBrand = ConsoleHelper.SelectFromList("Markanı seçin", brands, b => b.Name);
            if (selectedBrand == null) return;

            var models = db.VehicleModels.AsNoTracking().Where(m => m.BrandId == selectedBrand.Id).ToList();
            var selectedModel = ConsoleHelper.SelectFromList("Modeli seçin", models, m => m.Name);
            if (selectedModel == null) return;

            var cities = db.Cities.AsNoTracking().ToList();
            var selectedCity = ConsoleHelper.SelectFromList("Şəhəri seçin", cities, c => c.Name);

            var banTypes = db.BanTypes.AsNoTracking().ToList();
            var selectedBan = ConsoleHelper.SelectFromList("Ban növü", banTypes, b => b.Name);

            var fuelTypes = db.FuelTypes.AsNoTracking().ToList();
            var selectedFuel = ConsoleHelper.SelectFromList("Yanacaq növü", fuelTypes, f => f.Name);

            var transmissions = db.Transmissions.AsNoTracking().ToList();
            var selectedTrans = ConsoleHelper.SelectFromList("Sürətlər qutusu", transmissions, t => t.Name);

            var colors = new List<string> { "Qara", "Ağ", "Gümüşü", "Göy", "Qırmızı", "Yaşıl", "Sarı", "Boz" };
            var selectedColor = ConsoleHelper.SelectFromList("Rəngi seçin", colors, c => c);

            Console.WriteLine("\n--- Texniki məlumatlar ---");

            int year = ConsoleHelper.ReadYear("Buraxılış ili");
            decimal price = ConsoleHelper.ReadPriceRange("Qiymət (AZN)");

            int mileage;
            while ((mileage = ConsoleHelper.ReadInt("Yürüş (km)")) < 0)
                ConsoleHelper.WriteError("Xəta: Yürüş mənfi ola bilməz!");

            Console.WriteLine("\n--- Avtomobilin Özəllikləri ---");
            var allFeatures = db.Features.AsNoTracking().ToList();
            var chosenFeatures = new List<Feature>();

            while (true)
            {
                var feature = ConsoleHelper.SelectFromList("Özəllik seçin", allFeatures, f => f.Name);
                if (feature != null && !chosenFeatures.Any(f => f.Id == feature.Id))
                {
                    chosenFeatures.Add(feature);
                    ConsoleHelper.WriteSuccess($"{feature.Name} əlavə olundu.");
                }
                Console.Write("Başqa bir özəllik əlavə edilsin? (h/y): ");
                if (Console.ReadLine()?.ToLower() != "h") break;
            }

            Console.WriteLine("\n--- Əlaqə məlumatları ---");
            string fullName = ConsoleHelper.ReadString("Adınız və Soyadınız", allowNumbers: false);
            string phone = ConsoleHelper.ReadPhone("Telefon nömrəniz");
            string email = ConsoleHelper.ReadEmail("Email ünvanınız");

            try
            {
                var user = new User { Name = fullName, Email = email, Phone = phone, Surname = "", Password = "123" };
                db.Users.Add(user);
                db.SaveChanges();

                var newCar = new Car
                {
                    VehicleModelId = selectedModel.Id,
                    TransmissionId = selectedTrans?.Id ?? 1,
                    BanTypeId = selectedBan?.Id ?? 1,
                    FuelTypeId = selectedFuel?.Id ?? 1,
                    CityId = selectedCity?.Id ?? 1,
                    UserId = user.Id,
                    Year = year,
                    Price = price,
                    Mileage = mileage,
                    Color = selectedColor ?? "Göstərilməyib",
                    CarFeatures = chosenFeatures.Select(f => new CarFeature { FeatureId = f.Id }).ToList()
                };

                db.Cars.Add(newCar);
                db.SaveChanges();
                ConsoleHelper.WriteSuccess("\n[✔] Elan bütün yoxlamalardan keçdi və uğurla əlavə edildi!");
            }
            catch (Exception ex) { ConsoleHelper.WriteError($"\n[✘] Xəta: {ex.Message}"); }
            MenuHelper.PressAnyKey();
        }

        static void SearchCars(TurboDbContext db)
        {
            Console.Clear();
            MenuHelper.ShowHeader("--- DETALLI AXTARIŞ ---");

            var brands = db.Brands.AsNoTracking().ToList();
            var selectedBrand = ConsoleHelper.SelectFromList("1. MARKA", brands, b => b.Name);

            VehicleModel selectedModel = null;
            if (selectedBrand != null)
            {
                var models = db.VehicleModels.AsNoTracking().Where(m => m.BrandId == selectedBrand.Id).ToList();
                if (models.Any()) selectedModel = ConsoleHelper.SelectFromList("MODELLƏR", models, m => m.Name);
            }

            var statusList = new List<string> { "Hamısı", "Yeni", "İşlənmiş" };
            var selectedStatus = ConsoleHelper.SelectFromList("2. Vəziyyəti", statusList, s => s);

            var cities = db.Cities.AsNoTracking().ToList();
            var selectedCity = ConsoleHelper.SelectFromList("3. ŞƏHƏR", cities, c => c.Name);

            var banTypes = db.BanTypes.AsNoTracking().ToList();
            var selectedBan = ConsoleHelper.SelectFromList("4. BAN NÖVÜ", banTypes, b => b.Name);

            var fuelTypes = db.FuelTypes.AsNoTracking().ToList();
            var selectedFuel = ConsoleHelper.SelectFromList("5. YANACAQ NÖVÜ", fuelTypes, f => f.Name);

            var transmissions = db.Transmissions.AsNoTracking().ToList();
            var selectedTrans = ConsoleHelper.SelectFromList("6. SÜRƏTLƏR QUTUSU", transmissions, t => t.Name);

            Console.WriteLine("\n--- Aralıqlar ---");

            decimal minPrice = ConsoleHelper.ReadPriceRange("Qiymət min");
            decimal maxPrice = ConsoleHelper.ReadPriceRange("Qiymət max", minPrice);

            int minYear = ConsoleHelper.ReadYear("İl min");
            int maxYear = ConsoleHelper.ReadYear("İl max", minYear);

            int minMil = ConsoleHelper.ReadInt("Yürüş min (km)");
            int maxMil = ConsoleHelper.ReadInt("Yürüş max (km)");

            var query = db.Cars.AsNoTracking()
                .Include(c => c.VehicleModel).ThenInclude(m => m.Brand)
                .Include(c => c.User)
                .Include(c => c.City)
                .AsQueryable();

            if (selectedBrand != null) query = query.Where(c => c.VehicleModel.BrandId == selectedBrand.Id);
            if (selectedModel != null) query = query.Where(c => c.VehicleModelId == selectedModel.Id);
            if (selectedCity != null) query = query.Where(c => c.CityId == selectedCity.Id);
            if (selectedBan != null) query = query.Where(c => c.BanTypeId == selectedBan.Id);
            if (selectedFuel != null) query = query.Where(c => c.FuelTypeId == selectedFuel.Id);
            if (selectedTrans != null) query = query.Where(c => c.TransmissionId == selectedTrans.Id);

            query = query.Where(c => c.Price >= minPrice && c.Price <= maxPrice);
            query = query.Where(c => c.Year >= minYear && c.Year <= maxYear);

            if (minMil > 0) query = query.Where(c => c.Mileage >= minMil);
            if (maxMil > 0) query = query.Where(c => c.Mileage <= maxMil);

            if (selectedStatus == "Yeni") query = query.Where(c => c.Mileage <= 5000);
            else if (selectedStatus == "İşlənmiş") query = query.Where(c => c.Mileage > 5000);

            var results = query.OrderByDescending(c => c.Id).ToList();

            Console.Clear();
            MenuHelper.ShowHeader($"Nəticə: {results.Count} maşın tapıldı");

            if (!results.Any())
            {
                MenuHelper.PressAnyKey();
                return;
            }

            foreach (var car in results)
            {
                Console.WriteLine($"[{car.Id}] {car.VehicleModel.Brand.Name} {car.VehicleModel.Name} | {car.Price} AZN | {car.Year} | {car.City?.Name} | Satıcı: {car.User?.Name}");
            }

            Console.WriteLine("\n--------------------------------------------------");
            Console.Write("Ətraflı baxmaq üçün elanın nömrəsini (ID) daxil edin (Geri qayıtmaq üçün 0): ");
            if (int.TryParse(Console.ReadLine(), out int selectedId) && selectedId != 0)
            {
                ShowCarDetails(db, selectedId);
            }
        }

        static void ShowAllAds(TurboDbContext db)
        {
            Console.Clear();
            MenuHelper.ShowHeader("--- BÜTÜN ELANLAR ---");

            var ads = db.Cars.AsNoTracking()
                .Include(c => c.VehicleModel).ThenInclude(m => m.Brand)
                .Include(c => c.City)
                .OrderByDescending(c => c.Id).ToList();

            if (!ads.Any())
            {
                Console.WriteLine("Siyahı boşdur.");
                MenuHelper.PressAnyKey();
                return;
            }

            foreach (var car in ads)
            {
                Console.WriteLine($"[{car.Id}] {car.VehicleModel.Brand.Name} {car.VehicleModel.Name} | {car.Price} AZN | {car.Year} il | {car.City?.Name}");
            }

            Console.WriteLine("\n--------------------------------------------------");
            Console.Write("Ətraflı baxmaq üçün elanın nömrəsini (ID) daxil edin (Geri qayıtmaq üçün 0): ");
            if (int.TryParse(Console.ReadLine(), out int selectedId) && selectedId != 0)
            {
                ShowCarDetails(db, selectedId);
            }
        }

        static void ShowCarDetails(TurboDbContext db, int carId)
        {
            Console.Clear();

            var car = db.Cars.AsNoTracking()
                .Include(c => c.VehicleModel).ThenInclude(m => m.Brand)
                .Include(c => c.Transmission)
                .Include(c => c.FuelType)
                .Include(c => c.City)
                .Include(c => c.BanType)
                .Include(c => c.CarFeatures).ThenInclude(cf => cf.Feature)
                .Include(c => c.User)
                .FirstOrDefault(c => c.Id == carId);

            if (car == null)
            {
                ConsoleHelper.WriteError("Belə bir elan tapılmadı!");
                MenuHelper.PressAnyKey();
                return;
            }

            MenuHelper.ShowHeader($"ELAN № {car.Id}");

            Console.WriteLine($"{car.VehicleModel.Brand.Name} {car.VehicleModel.Name}, {car.Year} il");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"QİYMƏT: {car.Price} AZN");
            Console.ResetColor();

            Console.WriteLine("\n--- Avtomobilin Məlumatları ---");
            Console.WriteLine($"Şəhər:           {car.City?.Name}");
            Console.WriteLine($"Marka:           {car.VehicleModel.Brand.Name}");
            Console.WriteLine($"Model:           {car.VehicleModel.Name}");
            Console.WriteLine($"Buraxılış ili:   {car.Year}");
            Console.WriteLine($"Ban növü:        {car.BanType?.Name}");
            Console.WriteLine($"Rəng:            {car.Color}");
            Console.WriteLine($"Yürüş:           {car.Mileage} km");
            Console.WriteLine($"Sürətlər qutusu: {car.Transmission?.Name}");
            Console.WriteLine($"Yanacaq növü:    {car.FuelType?.Name}");

            Console.WriteLine("\n--- Təchizat ---");
            if (car.CarFeatures != null && car.CarFeatures.Any())
            {
                foreach (var cf in car.CarFeatures)
                    Console.WriteLine($"- {cf.Feature.Name}");
            }
            else
            {
                Console.WriteLine("Qeyd olunmayıb.");
            }

            Console.WriteLine("\n--- Satıcı İlə Əlaqə ---");
            Console.WriteLine($"Ad:      {car.User?.Name}");
            Console.WriteLine($"Telefon: {car.User?.Phone}");
            Console.WriteLine($"Email:   {car.User?.Email}");
            Console.WriteLine("==================================================");

            MenuHelper.PressAnyKey();
        }

        static void DeleteAd(TurboDbContext db)
        {
            Console.Clear();
            MenuHelper.ShowHeader("--- ELANI SİL ---");

            var ads = db.Cars.Include(c => c.VehicleModel).ThenInclude(m => m.Brand).ToList();

            if (!ads.Any())
            {
                Console.WriteLine("Silinəcək elan tapılmadı (Baza boşdur).");
                MenuHelper.PressAnyKey();
                return;
            }

            Console.WriteLine("Mövcud elanlar:");
            foreach (var ad in ads)
            {
                Console.WriteLine($"ID: [{ad.Id}] - {ad.VehicleModel.Brand.Name} {ad.VehicleModel.Name} | {ad.Price} AZN");
            }
            Console.WriteLine("--------------------------------------------------\n");

            Console.Write("Silmək istədiyiniz elanın ID-sini daxil edin (Geri qayıtmaq üçün 0): ");
            if (!int.TryParse(Console.ReadLine(), out int adId) || adId == 0) return;

            var car = ads.FirstOrDefault(c => c.Id == adId);

            if (car == null)
            {
                ConsoleHelper.WriteError("Bu ID ilə elan tapılmadı!");
            }
            else
            {
                Console.WriteLine($"\nSilinəcək avtomobil: {car.VehicleModel.Brand.Name} {car.VehicleModel.Name} ({car.Price} AZN)");
                Console.Write("Bu elanı silməyə əminsiniz? (h/y): ");
                if (Console.ReadLine()?.ToLower() == "h")
                {
                    db.Cars.Remove(car);
                    db.SaveChanges();
                    ConsoleHelper.WriteSuccess("Elan uğurla silindi.");
                }
                else
                {
                    Console.WriteLine("Silmə əməliyyatı ləğv edildi.");
                }
            }
            MenuHelper.PressAnyKey();
        }

        static void SeedData(TurboDbContext db)
        {
            if (!db.Brands.Any())
            {
                var brandsData = new Dictionary<string, string[]>
                {
                    { "BMW", new[] { "F10", "X5", "M5" } },
                    { "Mercedes-Benz", new[] { "E200", "S500", "G63 AMG" } },
                    { "Toyota", new[] { "Prado", "Camry" } }
                };

                foreach (var brandEntry in brandsData)
                {
                    var brand = new Brand { Name = brandEntry.Key };
                    db.Brands.Add(brand);
                    db.SaveChanges();
                    foreach (var modelName in brandEntry.Value)
                        db.VehicleModels.Add(new VehicleModel { Name = modelName, BrandId = brand.Id });
                }
                db.SaveChanges();
            }

            if (!db.Features.Any())
            {
                var featureNames = new[] { "Yüngül lehimli disklər", "Lyuk", "Kondisioner", "Dəri salon", "Kamera", "Oturacaqların isidilməsi" };
                foreach (var fName in featureNames) db.Features.Add(new Feature { Name = fName });
                db.SaveChanges();
            }

            if (!db.Cities.Any())
            {
                var cityNames = new[] { "Bakı", "Gəncə", "Sumqayıt" };
                foreach (var name in cityNames) db.Cities.Add(new City { Name = name });
            }

            if (!db.BanTypes.Any())
            {
                var banNames = new[] { "Sedan", "SUV", "Kupe" };
                foreach (var name in banNames) db.BanTypes.Add(new BanType { Name = name });
            }

            if (!db.FuelTypes.Any())
            {
                var fuelNames = new[] { "Benzin", "Dizel", "Hybrid" };
                foreach (var name in fuelNames) db.FuelTypes.Add(new FuelType { Name = name });
            }

            if (!db.Transmissions.Any())
            {
                var transNames = new[] { "Avtomat", "Mexanika", "Robot" };
                foreach (var name in transNames) db.Transmissions.Add(new Transmission { Name = name });
            }

            db.SaveChanges();
        }
    }
}