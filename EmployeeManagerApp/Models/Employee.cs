using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required]
        public string FullName { get; set; }

        [Range(1, 1000000)]
        public decimal Salary { get; set; }
    }
}
