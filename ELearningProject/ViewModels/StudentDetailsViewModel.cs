namespace ELearningProject.ViewModels
{
    public class StudentDetailsViewModel
    {
        public string name { get; set; }
        public int age { get; set; }

        public string DeptName { get; set; }

        public string gender { get; set; }

       
        public List<StudentGradesVM> studentGradesVMs { get; set; }
       
    }
    public class StudentGradesVM
    {
        public string Courses { get; set; }

        public int grades { get; set; }

        public string Color { get; set; }
    }
}
