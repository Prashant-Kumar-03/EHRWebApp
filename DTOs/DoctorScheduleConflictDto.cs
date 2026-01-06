namespace EHRWebApp.DTOs
{
    public class DoctorScheduleConflictDto
    {
        public string DoctorName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string AvailabilityStatus { get; set; }
    }
}
