using System.ComponentModel.DataAnnotations.Schema;

[Table("Appointment", Schema = "Healthcare")]
public class Appointment
{
    public int AppointmentID { get; set; }
    public int PatientID { get; set; }
    public int DoctorID { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = "";
}
