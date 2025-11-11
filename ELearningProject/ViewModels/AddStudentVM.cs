using ELearningProject.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ELearningProject.ViewModels
{
    public class AddStudentVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "SSN is required")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "SSN must be 14 digits")]
        public string SSN { get; set; }
        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }
        [Display(Name = "Department")]
        [Required(ErrorMessage = "Department is required")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        public List<Department>? deptList { get; set; }
        [ValidateNever]
        public List<Course>? crsList { get; set; }
        [ValidateNever]
        public List<Enrollment>? enrollments { get; set; }
        public List<int> SelectedCourses { get; set; } = new List<int>();
    }
}
