namespace EHRWebApp.DTOs
{
    public class CriticalLabAlertDto
    {
        public int Priority { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public string TestType { get; set; }
        public decimal ResultValue { get; set; }
        public string RuleDescription { get; set; }
        public decimal Deviation { get; set; } // how far from normal
    }
}
