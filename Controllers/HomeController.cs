using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Dashboard.Models;

namespace Dashboard.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }


public IActionResult Index() => View();
public IActionResult AGC() => View();
public IActionResult Scheduling() => View();
public IActionResult network() => View();
public IActionResult DTS() => View();
public IActionResult Architecture() => View();
public IActionResult CaseStudies() => View();
    public IActionResult Privacy()=> View();
   
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
