using System.ComponentModel.DataAnnotations;

namespace MechanicShop.Domain
{
    public abstract class Person : BaseEntity
    {
        protected Person()
        {
        }

        protected Person(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }

        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        public abstract string GetContactInfo();
    }
}
