namespace Appointment_Booking_System.Models
{
    public class TimeSlot
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string? BookedByUserId { get; set; }
    }
}

