using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models;

namespace LibraryManagement.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index() => View();

    public IActionResult Privacy() => View();

    [ApiExplorerSettings(IgnoreApi = true)]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [Route("Home/Error")]
    public IActionResult Error()
    {
        return View("~/Views/Shared/Error.cshtml",
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // Status code handler used by UseStatusCodePagesWithReExecute("/Error/{0}")
    [ApiExplorerSettings(IgnoreApi = true)]
    [Route("Error/{statusCode:int}")]
    public IActionResult ErrorStatus(int statusCode)
    {
        var viewPath = $"~/Views/StatusCode/{statusCode}.cshtml";

        return View(viewPath);
    }

    [Authorize] // requires authentication
    public IActionResult Secret()
    {
        return Unauthorized();
    }
}
