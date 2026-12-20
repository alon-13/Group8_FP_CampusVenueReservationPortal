using System.ComponentModel.DataAnnotations;
namespace CampusVenuePortal.Models;
public class Venue
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(150)] public string Location { get; set; } = "";
    [Range(1, 10000)] public int Capacity { get; set; }
    public ICollection<EventBooking> EventBookings { get; set; } = new List<EventBooking>();
}
