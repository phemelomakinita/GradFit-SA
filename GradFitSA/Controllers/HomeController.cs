using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GradFitSA.Models;
using System.Text.Json;

namespace GradFitSA.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["AppName"] = "GradFit SA";
        ViewData["Description"] = "Check your eligibility for IT opportunities.";

        var graduateJson = HttpContext.Session.GetString("GraduateDetails");

        if (!string.IsNullOrEmpty(graduateJson))
        {
            var graduate = JsonSerializer.Deserialize<GraduateDetails>(graduateJson);

            if (graduate != null)
            {
                return View(graduate);
            }
        }

        return View();
    }

    [HttpPost]
    public IActionResult Index(GraduateDetails graduateDetails)
    {
        HttpContext.Session.SetString("GraduateDetails", JsonSerializer.Serialize(graduateDetails));

        return RedirectToAction("Index", "Opportunities");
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
