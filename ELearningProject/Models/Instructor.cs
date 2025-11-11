using ELearningProject.validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELearningProject.Models
{
    public class Instructor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150)]
        [UniqueEmail]
        public string Email { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 200 characters")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(22, 70, ErrorMessage = "Age must be between 22 and 70")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Salary is required")]
        [Range(1, 1000000, ErrorMessage = "Please enter a valid salary")]
        [DepartmentSalaryValidation]
        public int Salary { get; set; }

        [Required(ErrorMessage = "Degree is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Degree must be between 2 and 50 characters")]
        public string Degree { get; set; }
        public string ApplicationUserId { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department? Department { get; set; }
        public ICollection<Course>? Courses { get; set; }
    }
}
