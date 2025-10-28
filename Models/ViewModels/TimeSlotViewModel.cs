namespace Appointment_Booking_System.Models.ViewModels
{
    public class TimeSlotViewModel
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsAvailable { get; set; }
    }
}

