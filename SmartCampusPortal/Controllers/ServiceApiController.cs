using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DAL;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceApiController : ControllerBase
{
    private readonly ServiceRequestDAL _dal;
    public ServiceApiController(ServiceRequestDAL dal) => _dal = dal;

    // GET: api/ServiceApi
    [HttpGet]
    public IActionResult GetRequests([FromQuery] ServiceRequestFilter filter)
        => Ok(_dal.GetAll(filter));

    // GET: api/ServiceApi/5
    [HttpGet("{id:int}", Name = "GetServiceRequestById")]
    public IActionResult GetRequest(int id)
    {
        var request = _dal.GetById(id);
        return request == null ? NotFound() : Ok(request);
    }

    // GET: api/ServiceApi/Summary
    [HttpGet("Summary")]
    public IActionResult GetSummary() => Ok(_dal.GetSummary());

    // POST: api/ServiceApi
    [HttpPost]
    public IActionResult CreateRequest([FromBody] ServiceRequest request)
    {
        request.ServiceType = Lookups.Match(Lookups.ServiceTypes, request.ServiceType) ?? "";
        request.Priority = string.IsNullOrWhiteSpace(request.Priority)
            ? "Medium" : Lookups.Match(Lookups.Priorities, request.Priority) ?? "";
        if (request.ServiceType == "") return BadRequest("Invalid ServiceType.");
        if (request.Priority == "") return BadRequest("Invalid Priority.");
        var id = _dal.Insert(request);
        var saved = _dal.GetById(id)!;
        return CreatedAtRoute("GetServiceRequestById", new { id }, saved);
    }

    // PUT: api/ServiceApi/5
    [HttpPut("{id:int}")]
    public IActionResult UpdateRequest(int id, [FromBody] ServiceRequest request)
    {
        request.RequestId = id;
        request.ServiceType = Lookups.Match(Lookups.ServiceTypes, request.ServiceType) ?? "";
        request.Priority = Lookups.Match(Lookups.Priorities, request.Priority) ?? "";
        if (!ModelState.IsValid || request.ServiceType == "" || request.Priority == "")
            return BadRequest(ModelState);
        if (!_dal.Update(request)) return NotFound();
        return Ok(_dal.GetById(id));
    }

    // PUT: api/ServiceApi/UpdateStatus/5
    [HttpPut("UpdateStatus/{id:int}")]
    public IActionResult UpdateStatus(int id, [FromBody] string status)
    {
        var valid = Lookups.Match(Lookups.Statuses, status);
        if (valid == null) return BadRequest("Status must be Pending, In Progress or Completed.");
        if (!_dal.UpdateStatus(id, valid)) return NotFound();
        return Ok(new { message = "Status updated successfully." });
    }

    // DELETE: api/ServiceApi/5
    [HttpDelete("{id:int}")]
    public IActionResult DeleteRequest(int id)
    {
        if (!_dal.Delete(id)) return NotFound();
        return Ok(new { message = "Service request deleted successfully." });
    }
}
