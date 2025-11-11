using System.ComponentModel.DataAnnotations;

namespace ELearningProject.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string SSN { get; set; }
        public int Age { get; set; }
        public string Name { get; set; }

        public string Gender { get; set; }

        public string? Address { get; set; }
        public string ApplicationUserId { get; set; }

        public string? Image { get; set; }
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }


    }
}
