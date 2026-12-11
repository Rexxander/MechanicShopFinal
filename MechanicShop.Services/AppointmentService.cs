using MechanicShop.Domain;
using MechanicShop.Persistence;
using MechanicShop.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Services
{
    public class AppointmentService
    {
        private const int OPENING_HOUR = 8;
        private const int CLOSING_HOUR = 18;

        private readonly DataContext _context;

        public AppointmentService()
        {
            _context = new DataContext();
        }

        public List<AppointmentModel> GetAll()
        {
            return ToModels(_context.Appointments.AsNoTracking());
        }

        public List<AppointmentModel> Search(string text)
        {
            return ToModels(_context.Appointments.AsNoTracking()
                .Where(a => a.Customer.Name.Contains(text) || a.Vehicle.Plate.Contains(text) || a.Service.Contains(text)));
        }

        public List<AppointmentModel> Search(DateTime date)
        {
            DateTime start = date.Date;
            DateTime end = start.AddDays(1);

            return ToModels(_context.Appointments.AsNoTracking()
                .Where(a => a.AppointmentDate >= start && a.AppointmentDate < end));
        }

        public void Create(int customerId, int vehicleId, DateTime date, string service)
        {
            date = RemoveSeconds(date);

            if (service.Trim() == string.Empty)
            {
                throw new ArgumentException("The service is required.");
            }

            var vehicle = _context.Vehicles.Find(vehicleId);
            if (vehicle == null || !_context.Customers.Any(c => c.Id == customerId))
            {
                throw new ArgumentException("You must select a customer and a vehicle.");
            }

            if (vehicle.CustomerId != customerId)
            {
                throw new InvalidOperationException("That vehicle does not belong to this customer.");
            }

            ValidateSchedule(date, 0);

            var appointment = new Appointment(customerId, vehicleId, date, service.Trim());
            _context.Appointments.Add(appointment);
            _context.SaveChanges();
        }

        public void ChangeSchedule(int id, DateTime newDate)
        {
            newDate = RemoveSeconds(newDate);

            var appointment = _context.Appointments.Find(id);
            if (appointment == null)
            {
                throw new InvalidOperationException("The selected appointment does not exist.");
            }

            ValidateSchedule(newDate, id);

            appointment.ChangeSchedule(newDate);
            _context.SaveChanges();
        }

        public void Cancel(int id)
        {
            var appointment = _context.Appointments.Find(id);
            if (appointment == null)
            {
                throw new InvalidOperationException("The selected appointment does not exist.");
            }

            _context.Appointments.Remove(appointment);
            _context.SaveChanges();
        }

        private void ValidateSchedule(DateTime date, int idToIgnore)
        {
            if (date < DateTime.Now)
            {
                throw new ArgumentException("The appointment cannot be in the past.");
            }

            if (date.Hour < OPENING_HOUR || date.Hour >= CLOSING_HOUR)
            {
                throw new ArgumentException($"The shop works from {OPENING_HOUR}:00 to {CLOSING_HOUR}:00.");
            }

            if (_context.Appointments.Any(a => a.AppointmentDate == date && a.Id != idToIgnore))
            {
                throw new InvalidOperationException("There is already an appointment on that date and time.");
            }
        }

        private DateTime RemoveSeconds(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, 0);
        }

        private List<AppointmentModel> ToModels(IQueryable<Appointment> query)
        {
            return query.OrderBy(a => a.AppointmentDate)
                .Select(a => new AppointmentModel
                {
                    Id = a.Id,
                    CustomerId = a.CustomerId,
                    VehicleId = a.VehicleId,
                    Customer = a.Customer.Name,
                    Vehicle = a.Vehicle.Brand + " " + a.Vehicle.Model + " (" + a.Vehicle.Plate + ")",
                    Date = a.AppointmentDate,
                    Service = a.Service
                })
                .ToList();
        }
    }
}
