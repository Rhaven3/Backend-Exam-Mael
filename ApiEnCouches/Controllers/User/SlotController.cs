using Microsoft.AspNetCore.Mvc;

namespace ApiEnCouches.Controllers.User;

public class SlotController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}