namespace MechanicShop.Services.Models
{
    public class VehicleModel
    {
        public int Id { get; set; }
        public string Plate { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public int CustomerId { get; set; }
        public string Owner { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Brand} {Model} ({Plate})";
        }
    }
}
