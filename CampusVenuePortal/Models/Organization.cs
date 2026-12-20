using System.ComponentModel.DataAnnotations;
namespace CampusVenuePortal.Models;
public class Organization
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [StringLength(50)] public string? Type { get; set; }
    [Required, EmailAddress] public string ContactEmail { get; set; } = "";
    public ICollection<EventBooking> EventBookings { get; set; } = new List<EventBooking>();
}
