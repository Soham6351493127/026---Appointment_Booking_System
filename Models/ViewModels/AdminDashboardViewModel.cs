using Appointment_Booking_System.Models;

namespace Appointment_Booking_System.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalAppointments { get; set; }
        public int PendingAppointments { get; set; }
        public int TotalServices { get; set; }
        public List<Appointment> RecentAppointments { get; set; } = new();
    }
}

