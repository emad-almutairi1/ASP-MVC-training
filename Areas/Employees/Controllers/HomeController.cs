using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2mvc.Areas.Employees.Controllers
{

    [Area("Employees"), AllowAnonymous]
    public class HomeController : Controller
    {
        //[AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }
    }
}
