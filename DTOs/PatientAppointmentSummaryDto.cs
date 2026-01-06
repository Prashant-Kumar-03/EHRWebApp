using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace EHRWebApp.DTOs
{
    public class PatientAppointmentSummaryDto
    {
        public int PatientId { get; set; }
        public string PatientFullName { get; set; }
        public int TotalAppointments { get; set; }
        public DateTime MostRecentAppointmentDate { get; set; }
        public string DoctorName { get; set; }
    }



}
