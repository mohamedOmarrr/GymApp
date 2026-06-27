using Microsoft.AspNetCore.Mvc;

namespace GymApp_web.Controllers;

public class SessionsController : Controller
{
    
    public IActionResult Index()
    {
        return View();
    }
}