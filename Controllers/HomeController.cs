using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProductInventory.Models;

namespace ProductInventory.Controllers;

public sealed class HomeController(ILogger<HomeController> logger) : Controller
{
    private readonly ILogger<HomeController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public IActionResult Index()
    {
        return RedirectToAction("Index", "Products");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        _logger.LogWarning("Rendering error page for request {RequestId}", HttpContext.TraceIdentifier);

        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
