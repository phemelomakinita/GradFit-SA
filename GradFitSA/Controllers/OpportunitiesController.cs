
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using GradFitSA.Data;
using GradFitSA.Models;
using GradFitSA.ViewModels;

namespace GradFitSA.Controllers;

public class OpportunitiesController : Controller
{
    private readonly ApplicationDbContext _context;

    public OpportunitiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var graduateJson = HttpContext.Session.GetString("GraduateDetails");

        if (string.IsNullOrEmpty(graduateJson))
        {
            return RedirectToAction("Index", "Home");
        }

        var graduate = JsonSerializer.Deserialize<GraduateDetails>(graduateJson);

        if (graduate == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var opportunities = _context.Opportunities.ToList();

        var viewModel = new OpportunityListViewModel
        {
            Graduate = graduate,
            Opportunities = opportunities
        };

        return View(viewModel);
    }
}
