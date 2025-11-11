using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELearningProject.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course Name is required")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Course Name must be between 2 and 20 characters")]
        [Remote(action: "IsCourseNameAvailable", controller: "Course",
                AdditionalFields = "DepartmentId,Id",
                ErrorMessage = "Course Name already exists in this Department")]
        public string Name { get; set; }

        public string Topic { get; set; }
        public string? Description { get; set; }

        [Required(ErrorMessage = "Degree is required")]
        [Range(100, 120, ErrorMessage = "Degree must be between 100 and 120")]
        public int Degree { get; set; }

        [Required(ErrorMessage = "Minimum Degree is required")]
        //[Range(50, 60, ErrorMessage = "Minimum Degree must be between 50 and 60")]
        [Remote(action: "IsMinDegreeLessThanDegree", controller: "Course",
                AdditionalFields = nameof(Degree),
                ErrorMessage = "Minimum Degree must be less than Total Degree")]
        public int MinDegree { get; set; }

        // Not mapped to database - used for form binding only
        [NotMapped]
        [Required(ErrorMessage = "Department is required")]
        public int DepartmentId { get; set; }

        public ICollection<Instructor>? Instructors { get; set; }
        public ICollection<CourseDepartment>? CourseDepartments { get; set; }
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}