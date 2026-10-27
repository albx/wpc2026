using System.Diagnostics;
using Conference.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Conference.Web.Controllers;

// Home e pagina 404 sono diventate componenti (Components/Pages): qui resta solo l'error handler.
public class HomeController : Controller
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
