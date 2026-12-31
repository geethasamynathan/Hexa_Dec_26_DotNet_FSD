using System.ComponentModel.DataAnnotations;

namespace EFCore_Code_First_Demo1.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Employee Name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must contain 3 to 50 characters.")]
        [Display(Name = "Employee Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [StringLength(150)]
        [EmailAddress(ErrorMessage ="Enter a valid email address.")]
        public string Email { get; set; }=string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        [StringLength(50)]
        public string Department { get; set; } = string.Empty;

        [Range(10000,1000000,ErrorMessage ="Salary must be between 10,000 to 10,00,000.")]
        public decimal Salary { get; set; }
    }
}
