using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CampusVenuePortal.Data;
using CampusVenuePortal.Models;

namespace CampusVenuePortal.Controllers
{
    public class EventBookingsController : Controller
    {
        private readonly AppDbContext _context;

        public EventBookingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: EventBookings
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.EventBookings.Include(e => e.Organization).Include(e => e.Venue);
            return View(await appDbContext.ToListAsync());
        }

        // GET: EventBookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventBooking = await _context.EventBookings
                .Include(e => e.Organization)
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (eventBooking == null)
            {
                return NotFound();
            }

            return View(eventBooking);
        }

        // GET: EventBookings/Create
        public IActionResult Create()
        {
            ViewData["OrganizationId"] = new SelectList(_context.Organizations, "Id", "Name");
            ViewData["VenueId"] = new SelectList(_context.Venues, "Id", "Name");
            return View();
        }

        // POST: EventBookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EventName,EventDate,StartTime,EndTime,ExpectedAttendees,Status,OrganizationId,VenueId")] EventBooking eventBooking)
        {
            await ValidateBooking(eventBooking);
            if (ModelState.IsValid)
            {
                _context.Add(eventBooking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["OrganizationId"] = new SelectList(_context.Organizations, "Id", "Name", eventBooking.OrganizationId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "Id", "Name", eventBooking.VenueId);
            return View(eventBooking);
        }

        // GET: EventBookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventBooking = await _context.EventBookings.FindAsync(id);
            if (eventBooking == null)
            {
                return NotFound();
            }
            ViewData["OrganizationId"] = new SelectList(_context.Organizations, "Id", "Name", eventBooking.OrganizationId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "Id", "Name", eventBooking.VenueId);
            return View(eventBooking);
        }

        // POST: EventBookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EventName,EventDate,StartTime,EndTime,ExpectedAttendees,Status,OrganizationId,VenueId")] EventBooking eventBooking)
        {
            if (id != eventBooking.Id)
            {
                return NotFound();
            }

            await ValidateBooking(eventBooking);
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(eventBooking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventBookingExists(eventBooking.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["OrganizationId"] = new SelectList(_context.Organizations, "Id", "Name", eventBooking.OrganizationId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "Id", "Name", eventBooking.VenueId);
            return View(eventBooking);
        }

        // GET: EventBookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventBooking = await _context.EventBookings
                .Include(e => e.Organization)
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (eventBooking == null)
            {
                return NotFound();
            }

            return View(eventBooking);
        }

        // POST: EventBookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventBooking = await _context.EventBookings.FindAsync(id);
            if (eventBooking != null)
            {
                _context.EventBookings.Remove(eventBooking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateBooking(EventBooking b)
        {
            if (b.EndTime <= b.StartTime)
                ModelState.AddModelError(nameof(b.EndTime), "End time must be after start time.");

            var venue = await _context.Venues.FindAsync(b.VenueId);
            if (venue != null && b.ExpectedAttendees > venue.Capacity)
                ModelState.AddModelError(nameof(b.ExpectedAttendees), $"Expected attendees exceed the venue capacity ({venue.Capacity}).");

            var others = await _context.EventBookings
                .Where(e => e.Id != b.Id && e.VenueId == b.VenueId)
                .ToListAsync();
            bool conflict = others.Any(e => e.EventDate.Date == b.EventDate.Date
                                            && b.StartTime < e.EndTime && b.EndTime > e.StartTime);
            if (conflict)
                ModelState.AddModelError(string.Empty, "This venue is already booked for that date and time.");
        }

        private bool EventBookingExists(int id)
        {
            return _context.EventBookings.Any(e => e.Id == id);
        }
    }
}
