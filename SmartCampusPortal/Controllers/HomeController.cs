using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DAL;

namespace SmartCampusPortal.Controllers;

public class HomeController : Controller
{
    private readonly ServiceRequestDAL _dal;
    public HomeController(ServiceRequestDAL dal) => _dal = dal;

    public IActionResult Index()
    {
        ViewBag.Summary = _dal.GetSummary();
        return View();
    }

    public IActionResult Error() => View();
}
