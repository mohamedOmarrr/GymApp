using Microsoft.AspNetCore.Mvc;

namespace GymApp_web.Controllers;

public class PlansController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
