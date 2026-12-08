using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace VeterinaryClinic.Controllers;

[Authorize(Roles = "Admin")]
public class ReportsController : Controller
{
    public IActionResult Index() => View();
}
