namespace Appointment_Booking_System.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Doctor, Salon, Tutor
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public string ProviderName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}

