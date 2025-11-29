using DI_ViewData_ViewBag_TempData.Models;

namespace DI_ViewData_ViewBag_TempData.Services
{
    public class CustomerService : ICustomerService
    {
        public List<Customer> GetCustomers()
        {
            return new List<Customer>
            {
                new Customer { Id = 1, Name = "Alice", Email = "alice@example.com" },
                new Customer { Id = 2, Name = "Bob", Email = "bob@example.com" },
                new Customer { Id = 3, Name = "Charlie", Email = "charlie@example.com" }
            };
        }
    }
}
