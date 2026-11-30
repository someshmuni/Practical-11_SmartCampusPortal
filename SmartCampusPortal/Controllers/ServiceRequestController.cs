using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DAL;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Controllers;

public class ServiceRequestController : Controller
{
    private readonly ServiceRequestDAL _dal;
    public ServiceRequestController(ServiceRequestDAL dal) => _dal = dal;

    public IActionResult Index(ServiceRequestFilter filter)
    {
        return View(new ServiceRequestIndexViewModel
        {
            Filter = filter,
            Requests = _dal.GetAll(filter),
            Summary = _dal.GetSummary()
        });
    }

    [HttpGet]
    public IActionResult Create() => View(new ServiceRequest { Priority = "Medium" });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(ServiceRequest request)
    {
        request.ServiceType = Lookups.Match(Lookups.ServiceTypes, request.ServiceType) ?? "";
        request.Priority = Lookups.Match(Lookups.Priorities, request.Priority) ?? "";
        if (!ModelState.IsValid) return View(request);
        _dal.Insert(request);
        TempData["Message"] = "Service request created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var request = _dal.GetById(id);
        return request == null ? NotFound() : View(request);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(ServiceRequest request)
    {
        request.ServiceType = Lookups.Match(Lookups.ServiceTypes, request.ServiceType) ?? "";
        request.Priority = Lookups.Match(Lookups.Priorities, request.Priority) ?? "";
        if (!ModelState.IsValid) return View(request);
        if (!_dal.Update(request)) return NotFound();
        TempData["Message"] = "Service request updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var request = _dal.GetById(id);
        return request == null ? NotFound() : View(request);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (!_dal.Delete(id)) return NotFound();
        TempData["Message"] = "Service request deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult UpdateStatus(int id, string status)
    {
        var valid = Lookups.Match(Lookups.Statuses, status);
        if (valid == null) return BadRequest("Invalid status.");
        if (!_dal.UpdateStatus(id, valid)) return NotFound();
        TempData["Message"] = "Status updated to " + valid + ".";
        return RedirectToAction(nameof(Index));
    }
}
