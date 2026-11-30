using System.ComponentModel.DataAnnotations;

namespace SmartCampusPortal.Models;

public class ServiceRequest
{
    public int RequestId { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Student Name")]
    public string StudentName { get; set; } = "";

    [Required, StringLength(100)]
    public string Department { get; set; } = "";

    [Required, StringLength(50)]
    [Display(Name = "Service Type")]
    public string ServiceType { get; set; } = "";

    [Required, StringLength(500)]
    public string Description { get; set; } = "";

    [Required]
    public string Priority { get; set; } = "Medium";

    public string Status { get; set; } = "Pending";

    [Display(Name = "Request Date")]
    public DateTime RequestDate { get; set; } = DateTime.Now;
}
