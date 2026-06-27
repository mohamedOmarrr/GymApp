using Microsoft.AspNetCore.Mvc;

namespace GymApp_web.Controllers;

public class TrainersController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
