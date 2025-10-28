using Microsoft.AspNetCore.Identity;

namespace Appointment_Booking_System.Models
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
        public string UserType { get; set; } = "User"; // "User" or "Admin"
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

