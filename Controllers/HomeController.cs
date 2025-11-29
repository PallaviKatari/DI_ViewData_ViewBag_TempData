using DI_ViewData_ViewBag_TempData.Services;
using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    private readonly IGreetingService _greetingService;
    private readonly ICustomerService _customerService;
    // Inject GreetingService via constructor
    public HomeController(IGreetingService greetingService, ICustomerService customerService)
    {
        _greetingService = greetingService;
        _customerService = customerService;
    }
    /// <summary>
    /// ViewData/ViewBag: exist only for the current request.
    /// TempData: persists across a redirect or next request, but reading it consumes it. 
    /// Use TempData.Peek() if you need to read it without clearing.
    /// </summary>
    /// <returns></returns>
    public IActionResult Index()
    {
        string userName = "Alice";

        // 1️⃣ Using ViewData (dictionary)
        ViewData["Greeting1"] = _greetingService.GetGreeting(userName);

        // 2️⃣ Using ViewBag (dynamic)
        ViewBag.Greeting2 = _greetingService.GetGreeting(userName);

        // 3️⃣ Using TempData (persists across redirect)
        TempData["Greeting3"] = _greetingService.GetGreeting(userName);

        return View();
    }

    public IActionResult About()
    {
        // TempData persists here after redirect
        ViewBag.TempGreeting = TempData["Greeting3"];
        return View();
    }

    public IActionResult CustomersSummary()
    {
        var customers = _customerService.GetCustomers();
        return View(customers); // Another strongly-typed view
    }
}
