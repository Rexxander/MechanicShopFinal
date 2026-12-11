using MechanicShop.Domain;
using MechanicShop.Persistence;
using MechanicShop.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Services
{
    public class CustomerService
    {
        private readonly DataContext _context;

        public CustomerService()
        {
            _context = new DataContext();
        }

        public List<CustomerModel> GetAll()
        {
            return ToModels(_context.Customers.AsNoTracking());
        }

        public List<CustomerModel> Search(string text)
        {
            return ToModels(_context.Customers.AsNoTracking()
                .Where(c => c.Name.Contains(text) || c.Phone.Contains(text) || c.Email.Contains(text)));
        }

        public List<CustomerModel> Search(string text, string field)
        {
            if (field == "Name")
            {
                return ToModels(_context.Customers.AsNoTracking().Where(c => c.Name.Contains(text)));
            }
            if (field == "Phone")
            {
                return ToModels(_context.Customers.AsNoTracking().Where(c => c.Phone.Contains(text)));
            }
            if (field == "Email")
            {
                return ToModels(_context.Customers.AsNoTracking().Where(c => c.Email.Contains(text)));
            }
            return Search(text);
        }

        public void Add(string name, string phone, string email)
        {
            Validate(name, phone, email);

            var customer = new Customer(name.Trim(), phone.Trim(), email.Trim());
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }

        public void Update(int id, string name, string phone, string email)
        {
            Validate(name, phone, email);

            var customer = _context.Customers.Find(id);
            if (customer == null)
            {
                throw new InvalidOperationException("The selected customer does not exist.");
            }

            customer.Name = name.Trim();
            customer.Phone = phone.Trim();
            customer.Email = email.Trim();
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null)
            {
                throw new InvalidOperationException("The selected customer does not exist.");
            }

            if (_context.Vehicles.Any(v => v.CustomerId == id))
            {
                throw new InvalidOperationException("This customer has registered vehicles. Delete the vehicles first.");
            }

            _context.Customers.Remove(customer);
            _context.SaveChanges();
        }

        private void Validate(string name, string phone, string email)
        {
            if (name.Trim() == string.Empty)
            {
                throw new ArgumentException("The name is required.");
            }
            if (phone.Trim() == string.Empty)
            {
                throw new ArgumentException("The phone number is required.");
            }
            if (email.Trim() != string.Empty && !email.Contains('@'))
            {
                throw new ArgumentException("The email is not valid.");
            }
        }

        private List<CustomerModel> ToModels(IQueryable<Customer> query)
        {
            return query.OrderBy(c => c.Name)
                .Select(c => new CustomerModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Phone = c.Phone,
                    Email = c.Email
                })
                .ToList();
        }
    }
}
