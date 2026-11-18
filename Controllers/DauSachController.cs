using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

public class DauSachController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
