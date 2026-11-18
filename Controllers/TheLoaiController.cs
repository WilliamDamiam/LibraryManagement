using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

public class TheLoaiController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
