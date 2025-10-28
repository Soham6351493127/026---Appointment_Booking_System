using Microsoft.AspNetCore.Mvc;
using Appointment_Booking_System.Data;
using Microsoft.EntityFrameworkCore;

namespace Appointment_Booking_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _context.Services
                .Where(s => s.IsActive)
                .ToListAsync();
            
            return View(services);
        }
    }
}

