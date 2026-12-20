using System.ComponentModel.DataAnnotations;
namespace CampusVenuePortal.Models;
public class EquipmentRequest
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string EquipmentName { get; set; } = "";
    [Range(1, 100)] public int Quantity { get; set; }
    [StringLength(20)] public string Status { get; set; } = "Pending";
    public int EventBookingId { get; set; }
    public EventBooking? EventBooking { get; set; }
}
