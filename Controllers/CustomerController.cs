using DI_ViewData_ViewBag_TempData.Models;
using DI_ViewData_ViewBag_TempData.Services;
using Microsoft.AspNetCore.Mvc;

namespace DI_ViewData_ViewBag_TempData.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        // Inject the service
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public IActionResult Index()
        {
            // Get the list of customers from service
            List<Customer> customers = _customerService.GetCustomers();

            // Pass the list to a strongly-typed view
            return View(customers);
        }
    }
}
