using System.ComponentModel.DataAnnotations;

namespace MechanicShop.Domain
{
    public class Vehicle : BaseEntity
    {
        public Vehicle()
        {
        }

        public Vehicle(string plate, string brand, string model, int customerId)
        {
            Plate = plate;
            Brand = brand;
            Model = model;
            CustomerId = customerId;
        }

        public Vehicle(string plate, string brand, string model, int year, int customerId)
            : this(plate, brand, model, customerId)
        {
            Year = year;
        }

        [StringLength(20)]
        public string Plate { get; set; } = string.Empty;

        [StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [StringLength(50)]
        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        public override string GetSummary()
        {
            return $"{Brand} {Model} ({Plate})";
        }
    }
}
