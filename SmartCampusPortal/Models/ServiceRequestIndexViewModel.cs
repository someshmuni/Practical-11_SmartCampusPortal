namespace SmartCampusPortal.Models;

public class ServiceRequestIndexViewModel
{
    public ServiceRequestFilter Filter { get; set; } = new();
    public List<ServiceRequest> Requests { get; set; } = new();
    public DashboardSummary Summary { get; set; } = new();
}
