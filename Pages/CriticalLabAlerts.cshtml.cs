using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EHRWebApp.Data;
using EHRWebApp.DTOs;

namespace EHRWebApp.Pages
{
    public class CriticalLabAlertsModel : PageModel
    {
        private readonly EHRDbContext _context;

        public CriticalLabAlertsModel(EHRDbContext context)
        {
            _context = context;
        }

        public List<CriticalLabAlertDto> Alerts { get; set; }

        public void OnGet()
        {
            Alerts =
                (from lab in _context.LabTests.AsNoTracking()
                 join rule in _context.CriticalLabRules.AsNoTracking()
                     on lab.TestType equals rule.TestType
                 join patient in _context.Patients.AsNoTracking()
                     on lab.PatientID equals patient.PatientID
                 select new CriticalLabAlertDto
                 {
                     PatientId = patient.PatientID,
                     PatientName = patient.FirstName + " " + patient.LastName,
                     TestType = lab.TestType,
                     ResultValue = lab.Result,
                     RuleDescription = rule.Description,

                     Priority =
                        lab.Result < rule.MinValue * 0.5m || lab.Result > rule.MaxValue * 1.5m ? 1 :
                        lab.Result < rule.MinValue * 0.75m || lab.Result > rule.MaxValue * 1.25m ? 2 :
                        lab.Result < rule.MinValue || lab.Result > rule.MaxValue ? 3 :
                        4
                 })
                .Where(x => x.Priority < 4)              // only abnormal results
                .OrderBy(x => x.Priority)                // MOST DANGEROUS FIRST
                .ToList();
        }


    }
}
