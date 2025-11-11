namespace ELearningProject.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? ManagerName { get; set; }

        public string Location { get; set; }

        public ICollection<Student>? Students { get; set; }
        public ICollection<CourseDepartment>? CourseDepartments { get; set; }
        public ICollection<Instructor>? Instructors { get; set; }

    }
}
