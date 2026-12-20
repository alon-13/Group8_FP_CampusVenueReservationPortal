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
    public class EquipmentRequestsController : Controller
    {
        private readonly AppDbContext _context;

        public EquipmentRequestsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: EquipmentRequests
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.EquipmentRequests.Include(e => e.EventBooking);
            return View(await appDbContext.ToListAsync());
        }

        // GET: EquipmentRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipmentRequest = await _context.EquipmentRequests
                .Include(e => e.EventBooking)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (equipmentRequest == null)
            {
                return NotFound();
            }

            return View(equipmentRequest);
        }

        // GET: EquipmentRequests/Create
        public IActionResult Create()
        {
            ViewData["EventBookingId"] = new SelectList(_context.EventBookings, "Id", "EventName");
            return View();
        }

        // POST: EquipmentRequests/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EquipmentName,Quantity,Status,EventBookingId")] EquipmentRequest equipmentRequest)
        {
            if (ModelState.IsValid)
            {
                _context.Add(equipmentRequest);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EventBookingId"] = new SelectList(_context.EventBookings, "Id", "EventName", equipmentRequest.EventBookingId);
            return View(equipmentRequest);
        }

        // GET: EquipmentRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipmentRequest = await _context.EquipmentRequests.FindAsync(id);
            if (equipmentRequest == null)
            {
                return NotFound();
            }
            ViewData["EventBookingId"] = new SelectList(_context.EventBookings, "Id", "EventName", equipmentRequest.EventBookingId);
            return View(equipmentRequest);
        }

        // POST: EquipmentRequests/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EquipmentName,Quantity,Status,EventBookingId")] EquipmentRequest equipmentRequest)
        {
            if (id != equipmentRequest.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(equipmentRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EquipmentRequestExists(equipmentRequest.Id))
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
            ViewData["EventBookingId"] = new SelectList(_context.EventBookings, "Id", "EventName", equipmentRequest.EventBookingId);
            return View(equipmentRequest);
        }

        // GET: EquipmentRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipmentRequest = await _context.EquipmentRequests
                .Include(e => e.EventBooking)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (equipmentRequest == null)
            {
                return NotFound();
            }

            return View(equipmentRequest);
        }

        // POST: EquipmentRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipmentRequest = await _context.EquipmentRequests.FindAsync(id);
            if (equipmentRequest != null)
            {
                _context.EquipmentRequests.Remove(equipmentRequest);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EquipmentRequestExists(int id)
        {
            return _context.EquipmentRequests.Any(e => e.Id == id);
        }
    }
}
