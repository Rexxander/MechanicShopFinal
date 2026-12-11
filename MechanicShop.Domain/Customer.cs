using System.ComponentModel.DataAnnotations;

namespace MechanicShop.Domain
{
    public class Customer : Person
    {
        public Customer()
        {
        }

        public Customer(string name, string phone) : base(name, phone)
        {
        }

        public Customer(string name, string phone, string email) : base(name, phone)
        {
            Email = email;
        }

        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        public override string GetContactInfo()
        {
            return Email == string.Empty ? Phone : $"{Phone} / {Email}";
        }

        public override string GetSummary()
        {
            return $"{Name} ({GetContactInfo()})";
        }
    }
}
