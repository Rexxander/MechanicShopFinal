using MechanicShop.Domain;
using MechanicShop.Persistence;
using MechanicShop.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Services
{
    public class VehicleService
    {
        private readonly DataContext _context;

        public VehicleService()
        {
            _context = new DataContext();
        }

        public List<VehicleModel> GetAll()
        {
            return ToModels(_context.Vehicles.AsNoTracking());
        }

        public List<VehicleModel> GetByCustomer(int customerId)
        {
            return ToModels(_context.Vehicles.AsNoTracking().Where(v => v.CustomerId == customerId));
        }

        public List<VehicleModel> Search(string text)
        {
            return ToModels(_context.Vehicles.AsNoTracking()
                .Where(v => v.Plate.Contains(text) || v.Brand.Contains(text) || v.Model.Contains(text) || v.Customer.Name.Contains(text)));
        }

        public List<VehicleModel> Search(string text, string field)
        {
            if (field == "Plate")
            {
                return ToModels(_context.Vehicles.AsNoTracking().Where(v => v.Plate.Contains(text)));
            }
            if (field == "Brand")
            {
                return ToModels(_context.Vehicles.AsNoTracking().Where(v => v.Brand.Contains(text)));
            }
            if (field == "Owner")
            {
                return ToModels(_context.Vehicles.AsNoTracking().Where(v => v.Customer.Name.Contains(text)));
            }
            return Search(text);
        }

        public void Add(string plate, string brand, string model, int year, int customerId)
        {
            Validate(plate, brand, model, year, customerId);

            if (_context.Vehicles.Any(v => v.Plate == plate.Trim()))
            {
                throw new InvalidOperationException("There is already a vehicle with that license plate.");
            }

            var vehicle = new Vehicle(plate.Trim().ToUpper(), brand.Trim(), model.Trim(), year, customerId);
            _context.Vehicles.Add(vehicle);
            _context.SaveChanges();
        }

        public void Update(int id, string plate, string brand, string model, int year, int customerId)
        {
            Validate(plate, brand, model, year, customerId);

            var vehicle = _context.Vehicles.Find(id);
            if (vehicle == null)
            {
                throw new InvalidOperationException("The selected vehicle does not exist.");
            }

            if (_context.Vehicles.Any(v => v.Plate == plate.Trim() && v.Id != id))
            {
                throw new InvalidOperationException("Another vehicle already has that license plate.");
            }

            if (vehicle.CustomerId != customerId && _context.Appointments.Any(a => a.VehicleId == id))
            {
                throw new InvalidOperationException("You cannot change the owner of a vehicle that has appointments.");
            }

            vehicle.Plate = plate.Trim().ToUpper();
            vehicle.Brand = brand.Trim();
            vehicle.Model = model.Trim();
            vehicle.Year = year;
            vehicle.CustomerId = customerId;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var vehicle = _context.Vehicles.Find(id);
            if (vehicle == null)
            {
                throw new InvalidOperationException("The selected vehicle does not exist.");
            }

            if (_context.Appointments.Any(a => a.VehicleId == id))
            {
                throw new InvalidOperationException("This vehicle has appointments. Cancel the appointments first.");
            }

            _context.Vehicles.Remove(vehicle);
            _context.SaveChanges();
        }

        private void Validate(string plate, string brand, string model, int year, int customerId)
        {
            if (plate.Trim() == string.Empty || brand.Trim() == string.Empty || model.Trim() == string.Empty)
            {
                throw new ArgumentException("Plate, brand and model are required.");
            }
            if (year < 1950 || year > DateTime.Now.Year + 1)
            {
                throw new ArgumentException("The year is not valid.");
            }
            if (!_context.Customers.Any(c => c.Id == customerId))
            {
                throw new ArgumentException("You must select the owner of the vehicle.");
            }
        }

        private List<VehicleModel> ToModels(IQueryable<Vehicle> query)
        {
            return query.OrderBy(v => v.Plate)
                .Select(v => new VehicleModel
                {
                    Id = v.Id,
                    Plate = v.Plate,
                    Brand = v.Brand,
                    Model = v.Model,
                    Year = v.Year,
                    CustomerId = v.CustomerId,
                    Owner = v.Customer.Name
                })
                .ToList();
        }
    }
}
