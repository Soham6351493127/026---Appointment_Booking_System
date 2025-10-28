using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Appointment_Booking_System.Data;
using Appointment_Booking_System.Models;
using Appointment_Booking_System.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Appointment_Booking_System.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public UserController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var appointments = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.UserId == user!.Id)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointments);
        }

        public async Task<IActionResult> BrowseServices()
        {
            var services = await _context.Services
                .Where(s => s.IsActive)
                .ToListAsync();
            
            return View(services);
        }

        [HttpGet]
        public async Task<IActionResult> Book(int serviceId, DateTime? selectedDate = null)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null)
            {
                return NotFound();
            }

            selectedDate ??= DateTime.Today;

            var bookedSlots = await _context.Appointments
                .Where(a => a.AppointmentDate.Date == selectedDate.Value.Date && a.Status != "Cancelled")
                .Select(a => a.StartTime)
                .ToListAsync();

            var timeSlots = GenerateTimeSlots(selectedDate.Value, service.DurationMinutes);

            ViewData["Service"] = service;
            ViewData["SelectedDate"] = selectedDate;
            ViewData["BookedSlots"] = bookedSlots;

            return View(timeSlots);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(int serviceId, DateTime startTime, string customerName, string customerPhone, string? notes)
        {
            var user = await _userManager.GetUserAsync(User);
            var service = await _context.Services.FindAsync(serviceId);

            if (service == null)
            {
                return NotFound();
            }

            var endTime = startTime.AddMinutes(service.DurationMinutes);

            // Check if slot is available
            var isSlotAvailable = !await _context.Appointments
                .AnyAsync(a => a.AppointmentDate.Date == startTime.Date &&
                              a.StartTime == startTime &&
                              a.Status != "Cancelled");

            if (!isSlotAvailable)
            {
                ModelState.AddModelError("", "This time slot is not available.");
                return RedirectToAction("Book", new { serviceId, selectedDate = startTime.Date });
            }

            var appointment = new Appointment
            {
                UserId = user!.Id,
                ServiceId = serviceId,
                AppointmentDate = startTime.Date,
                StartTime = startTime,
                EndTime = endTime,
                CustomerName = customerName,
                CustomerEmail = user.Email ?? "",
                CustomerPhone = customerPhone,
                Notes = notes,
                Status = "Confirmed"
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            appointment.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        private List<TimeSlotViewModel> GenerateTimeSlots(DateTime date, int duration)
        {
            var slots = new List<TimeSlotViewModel>();
            var start = date.Date.AddHours(9); // 9 AM
            var end = date.Date.AddHours(17); // 5 PM

            var current = start;
            while (current < end)
            {
                slots.Add(new TimeSlotViewModel
                {
                    StartTime = current,
                    EndTime = current.AddMinutes(duration),
                    IsAvailable = current > DateTime.Now
                });
                current = current.AddMinutes(duration);
            }

            return slots;
        }
    }
}

