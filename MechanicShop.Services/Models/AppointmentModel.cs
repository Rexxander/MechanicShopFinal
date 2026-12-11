namespace MechanicShop.Services.Models
{
    public class AppointmentModel
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int VehicleId { get; set; }
        public string Customer { get; set; } = string.Empty;
        public string Vehicle { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Service { get; set; } = string.Empty;
    }
}
