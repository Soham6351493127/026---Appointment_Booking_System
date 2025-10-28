namespace Appointment_Booking_System.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;
        public DateTime AppointmentDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; } = "Confirmed"; // Confirmed, Cancelled, Completed
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

