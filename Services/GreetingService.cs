namespace DI_ViewData_ViewBag_TempData.Services
{
    public class GreetingService : IGreetingService
    {
        public string GetGreeting(string name)
        {
            return $"Hello, {name}! Welcome to our site.";
        }
    }

}
