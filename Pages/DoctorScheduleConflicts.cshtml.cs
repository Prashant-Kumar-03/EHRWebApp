using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EHRWebApp.Data;
using EHRWebApp.DTOs;

namespace EHRWebApp.Pages
{
    public class DoctorScheduleConflictsModel : PageModel
    {
        private readonly EHRDbContext _context;

        public DoctorScheduleConflictsModel(EHRDbContext context)
        {
            _context = context;
        }

        public List<DoctorScheduleConflictDto> Conflicts { get; set; }

        public void OnGet()
        {
            // STEP 1: Load required data into memory
            var appointments = _context.Appointments
                .AsNoTracking()
                .ToList();

            var availabilities = _context.DoctorAvailabilities
                .AsNoTracking()
                .ToList();

            var doctors = _context.Doctors
                .AsNoTracking()
                .ToList();

            // STEP 2: Rule 1 – Double Booking
            var doubleBookings =
                appointments
                    .GroupBy(a => new { a.DoctorID, a.AppointmentDate })
                    .Where(g => g.Count() > 1)
                    .SelectMany(g => g)
                    .Select(a => new
                    {
                        a.DoctorID,
                        a.AppointmentDate,
                        AppointmentTime = a.AppointmentDate.TimeOfDay,
                        Reason = "Conflict – Double Booking"
                    });

            // STEP 3: Rule 2 – Outside Availability
            var outsideAvailability =
                from a in appointments
                join av in availabilities
                    on new { a.DoctorID, Date = a.AppointmentDate.Date }
                    equals new { av.DoctorID, Date = av.AvailableDate }
                where a.AppointmentDate.TimeOfDay < av.StartTime
                   || a.AppointmentDate.TimeOfDay > av.EndTime
                select new
                {
                    a.DoctorID,
                    a.AppointmentDate,
                    AppointmentTime = a.AppointmentDate.TimeOfDay,
                    Reason = "Conflict – Outside Availability"
                };

            // STEP 4: Combine conflicts
            var conflicts =
                doubleBookings
                    .Union(outsideAvailability)
                    .ToList();

            // STEP 5: Join doctor names and project DTO
            Conflicts =
                (from c in conflicts
                 join d in doctors
                     on c.DoctorID equals d.DoctorID
                 select new DoctorScheduleConflictDto
                 {
                     DoctorName = d.FirstName + " " + d.LastName,
                     AppointmentDate = c.AppointmentDate.Date,
                     AppointmentTime = c.AppointmentTime,
                     AvailabilityStatus = c.Reason
                 })
                .OrderBy(x => x.DoctorName)
                .ThenBy(x => x.AppointmentDate)
                .ThenBy(x => x.AppointmentTime)
                .ToList();
        }
    }
}
