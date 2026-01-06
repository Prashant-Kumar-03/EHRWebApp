using System.ComponentModel.DataAnnotations.Schema;

namespace EHRWebApp.Models
{
    [Table("CriticalLabRule", Schema = "Healthcare")]
    public class CriticalLabRule
    {
        public int CriticalLabRuleID { get; set; }
        public string TestType { get; set; }
        public decimal MinValue { get; set; }
        public decimal MaxValue { get; set; }
        public string Description { get; set; }
    }
}
