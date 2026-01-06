using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EHRWebApp.Models
{
    [Table("DoctorAvailability", Schema = "Healthcare")]
    public class DoctorAvailability
    {
        [Key] 
        public int AvailabilityID { get; set; }

        public int DoctorID { get; set; }
        public DateTime AvailableDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Status { get; set; }
    }
}
