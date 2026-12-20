using System.ComponentModel.DataAnnotations;
namespace CampusVenuePortal.Models;
public class EventBooking
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string EventName { get; set; } = "";
    [DataType(DataType.Date)] public DateTime EventDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    [Range(1, 10000)] public int ExpectedAttendees { get; set; }
    [StringLength(20)] public string Status { get; set; } = "Pending";
    public int OrganizationId { get; set; }
    public Organization? Organization { get; set; }
    public int VenueId { get; set; }
    public Venue? Venue { get; set; }
    public ICollection<EquipmentRequest> EquipmentRequests { get; set; } = new List<EquipmentRequest>();
}
