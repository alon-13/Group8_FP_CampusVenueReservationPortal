using Microsoft.EntityFrameworkCore;
using CampusVenuePortal.Models;
namespace CampusVenuePortal.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<EventBooking> EventBookings => Set<EventBooking>();
    public DbSet<EquipmentRequest> EquipmentRequests => Set<EquipmentRequest>();
}
