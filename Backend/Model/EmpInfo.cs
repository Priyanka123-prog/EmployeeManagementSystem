using System.ComponentModel.DataAnnotations;

namespace EmployeeApplication.Model
{
   
    public class EmpInfo
    {
        [Key]
        public int EmpId { get; set; }
        public string EmpName { get; set; }=string.Empty;
        public string EmpEmail {  get; set; }=string.Empty;
    }
    public class EmployeeDetails
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; } = string.Empty;
        public string EmpEmail { get; set; } = string.Empty;
        public int PassportId { get; set; }
        public string PassportNo { get; set; }=string.Empty;
        public DateOnly ExpDate { get; set; }
    }
}
