using Microsoft.AspNetCore.Mvc;

namespace GymApp_web.Controllers;

public class MembersController : Controller 
{
    public IActionResult Index()
    {
        return View();
    }
}