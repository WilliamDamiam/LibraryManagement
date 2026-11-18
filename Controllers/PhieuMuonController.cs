using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

public class PhieuMuonController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
