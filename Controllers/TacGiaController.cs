using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

public class TacGiaController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
