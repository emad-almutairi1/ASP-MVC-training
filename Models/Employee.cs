using System.ComponentModel.DataAnnotations;

namespace WebApplication2mvc.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public String? EmployeeName { get; set; }
        [Required]
        public String? EmployeePhone { get; set; }
        public String? EmployeeEmail { get; set; }
        public int? EmployeeAge { get; set; }
        public decimal? EmployeeSalary { get; set; }
    }
}
