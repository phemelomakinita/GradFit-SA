using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GradFitSA.Models;

namespace GradFitSA.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["AppName"] = "GradFit SA";
        ViewData["Description"] = "Check your eligibility for IT opportunities.";

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
