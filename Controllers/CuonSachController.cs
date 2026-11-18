using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

public class CuonSachController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
