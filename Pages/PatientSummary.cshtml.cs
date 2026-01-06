using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EHRWebApp.Data;
using EHRWebApp.DTOs;

namespace EHRWebApp.Pages
{
    public class PatientSummaryModel : PageModel
    {
        private readonly EHRDbContext _context;

        public PatientSummaryModel(EHRDbContext context)
        {
            _context = context;
        }

        public List<PatientAppointmentSummaryDto> PatientSummaries { get; set; }

        public void OnGet()
        {
            // STEP 1: Get appointment aggregates per patient (SQL-safe)
            var appointmentStats =
                _context.Appointments
                .AsNoTracking()
                .Where(a => a.AppointmentDate < DateTime.UtcNow)
                .GroupBy(a => a.PatientID)
                .Select(g => new
                {
                    PatientID = g.Key,
                    TotalAppointments = g.Count(),
                    MostRecentDate = g.Max(x => x.AppointmentDate)
                })
                .ToList(); // ? force SQL execution here

            // STEP 2: Join back to get doctor + patient details
            PatientSummaries =
                (from stats in appointmentStats
                 join a in _context.Appointments.AsNoTracking()
                     on new { stats.PatientID, stats.MostRecentDate }
                     equals new { a.PatientID, MostRecentDate = a.AppointmentDate }
                 join p in _context.Patients.AsNoTracking()
                     on stats.PatientID equals p.PatientID
                 join d in _context.Doctors.AsNoTracking()
                     on a.DoctorID equals d.DoctorID
                 orderby stats.MostRecentDate descending
                 select new PatientAppointmentSummaryDto
                 {
                     PatientId = p.PatientID,
                     PatientFullName = p.FirstName + " " + p.LastName,
                     TotalAppointments = stats.TotalAppointments,
                     MostRecentAppointmentDate = stats.MostRecentDate,
                     DoctorName = d.FirstName + " " + d.LastName
                 })
                .ToList();
        }
    }
}
