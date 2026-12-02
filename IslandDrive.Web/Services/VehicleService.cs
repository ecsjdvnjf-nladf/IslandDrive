using IslandDrive.Web.Models;

namespace IslandDrive.Web.Services
{
    public interface IVehicleService
    {
        Vehicle? Find(int id);
        Vehicle? FindByPlate(string plate);
        IEnumerable<Vehicle> ByCategory(string category);
        IEnumerable<Vehicle> AvailableToday(int count);
    }

    public class VehicleService : IVehicleService
    {
       public class VehicleService : IVehicleService
{
    private readonly List<Vehicle> _vehicles = new()
    {
        new Vehicle()
        {
            Id = 31,
            Year = 2024,
            Make = "Honda",
            Model = "CR-V",
            Plate = "6781 JK",
            Category = "SUV",
            Seats = 5,
            DailyRate = 12500m,
            Status = VehiclesStatus.Active,
            Photos = new()
            {
                new VehiclePhoto { Id = 1, FileName = "crv1.webp", IsMain = true },
                new VehiclePhoto { Id = 2, FileName = "Sideview crv.webp", IsMain = false },
                new VehiclePhoto { Id = 3, FileName = "2024-honda-crv-interior.webp", IsMain = false },
                new VehiclePhoto { Id = 4, FileName = "crv rear folded.webp", IsMain = false },
                new VehiclePhoto { Id = 5, FileName = "Trunk crv.webp", IsMain = false }
            }
        },
        new Vehicle()
        {
            Id = 32,
            Year = 2021,
            Make = "Mercedes Benz",
            Model = "CLA250",
            Plate = "6440 GZ",
            Category = "Luxury",
            Seats = 5,
            DailyRate = 18000m,
            Status = VehiclesStatus.Active,
            Photos = new()
            {
                new VehiclePhoto { Id = 6, FileName = "CLA.webp", IsMain = true },
                new VehiclePhoto { Id = 7, FileName = "cla-frontview.webp", IsMain = false },
                new VehiclePhoto { Id = 8, FileName = "cla 2021 interior.webp", IsMain = false },
                new VehiclePhoto { Id = 9, FileName = "cla rearseats.webp", IsMain = false },
                new VehiclePhoto { Id = 10, FileName = "clatrunk.webp", IsMain = false }
            }
        }
    };

    public Vehicle? Find(int id) => _vehicles.FirstOrDefault(Vehicle => Vehicle.Id == id);
    // ... rest of VehicleService stays as-is

        public Vehicle? FindByPlate(string plate) =>
            _vehicles.FirstOrDefault(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<Vehicle> ByCategory(string category) =>
            _vehicles.Where(v => v.Category.Equals(category, StringComparison.CurrentCultureIgnoreCase));

        private readonly IBookingService _bookings;
        public VehicleService(IBookingService bookings)
        {
            _bookings = bookings;
        }

        public IEnumerable<Vehicle> AvailableToday(int count)
        {
            var now = DateTime.Now;
            var endOfDay = DateTime.Now.AddDays(1);

            var bookedVehicleIds = _bookings.All()
                .Where(b => b.PickUp < endOfDay && b.Return > now)
                .Select(b => b.VehicleId);

            return _vehicles
                .Where(v => v.Status == VehiclesStatus.Active && !bookedVehicleIds.Contains(v.Id))
                .Take(count);
        }

    }
}
