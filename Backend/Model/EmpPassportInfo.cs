using System.ComponentModel.DataAnnotations;

namespace EmployeeApplication.Model
{
    public class EmpPassportInfo
    {
        [Key]
        public int PassportId { get; set; }
        public string PassportNo { get; set; } = string.Empty;
        public DateOnly ExpDate { get; set; }
        public int EmpId { get; set; }
    }
}
