using DI_ViewData_ViewBag_TempData.Models;

namespace DI_ViewData_ViewBag_TempData.Services
{
    public interface ICustomerService
    {
        List<Customer> GetCustomers();
    }
}
