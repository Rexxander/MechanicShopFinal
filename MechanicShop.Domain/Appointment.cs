using System.ComponentModel.DataAnnotations;

namespace MechanicShop.Domain
{
    public class Appointment : BaseEntity
    {
        public Appointment()
        {
        }

        public Appointment(int customerId, int vehicleId, DateTime appointmentDate, string service)
        {
            CustomerId = customerId;
            VehicleId = vehicleId;
            AppointmentDate = appointmentDate;
            Service = service;
        }

        public int CustomerId { get; set; }

        public int VehicleId { get; set; }

        public DateTime AppointmentDate { get; set; }

        [StringLength(100)]
        public string Service { get; set; } = string.Empty;

        public Customer Customer { get; set; } = null!;

        public Vehicle Vehicle { get; set; } = null!;

        public void ChangeSchedule(DateTime newDate)
        {
            AppointmentDate = newDate;
        }

        public override string GetSummary()
        {
            return $"{AppointmentDate:dd/MM/yyyy HH:mm} - {Service}";
        }
    }
}
