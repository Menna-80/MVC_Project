using ELearningProject.Context;
using ELearningProject.Models;
using ELearningProject.Repository;
using ELearningProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELearningProject.Controllers
{
    public class StudentController : Controller
    {
        private IGenericRepository<Student> studentRepository;
        private IGenericRepository<Department> departmentRepository;
        private IGenericRepository<Course> courseRepository;
        private IGenericRepository<Enrollment> enrollmentRepository;
        //  FacultyContext db;

        public StudentController(
            IGenericRepository<Student> studentRepository,
            IGenericRepository<Department> departmentRepository,
            IGenericRepository<Course> courseRepository,
            IGenericRepository<Enrollment> enrollmentRepository
            )
        {
            // db = new FacultyContext();
            this.studentRepository = studentRepository;
            this.departmentRepository = departmentRepository;
            this.courseRepository = courseRepository;
            this.enrollmentRepository = enrollmentRepository;
        }
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllStudents()
        {
            var students =studentRepository.GetAll();
            //  var students = db.Students.ToList();

            return View("student",students);
        }
        [Authorize(Roles = "Admin,Instructor,Student")]
        public IActionResult GetStudentDetailsVM(int id)
        {
            var students = studentRepository.GetQueryable()
                .Include(s => s.Department)
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .FirstOrDefault(s => s.Id == id);
            //  var students = db.Students.Include(s => s.Department)
            // .Include(s=>s.Enrollments)
            // .ThenInclude(e => e.Course)
            // .FirstOrDefault(s => s.Id == id);
            StudentDetailsViewModel studentDetailsViewModel = new StudentDetailsViewModel();
            studentDetailsViewModel.name = students.Name;
            studentDetailsViewModel.age = students.Age;
            studentDetailsViewModel.gender= students.Gender;

            studentDetailsViewModel.DeptName = students.Department.Name;
            studentDetailsViewModel.studentGradesVMs = students.Enrollments.Select(e => new StudentGradesVM
            {
                Courses = e.Course.Name,
                grades =e.Grade,
          
                Color = e.Grade <= 50 ? "red" : "green"

            }).ToList();
           
                return View(studentDetailsViewModel);

        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult AddStudent()
        {
            AddStudentVM addStudentVM = new AddStudentVM();
            addStudentVM.deptList = departmentRepository.GetAll();
            addStudentVM.crsList =courseRepository.GetAll();
            // addStudentVM.crsList = db.Courses.ToList();


            return View(addStudentVM);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult AddStudent(AddStudentVM std)
        {
            std.deptList = departmentRepository.GetAll();
            std.crsList = courseRepository.GetAll();
            if (!ModelState.IsValid)
            {
               
                return View(std);
            }
            bool ssnExists =studentRepository.GetQueryable().Any(s => s.SSN == std.SSN);
            //  bool ssnExists = db.Students.Any(s => s.SSN == std.SSN);
            if (ssnExists)
            {
                ModelState.AddModelError("SSN", "This SSN already exists for another student.");
                std.deptList = departmentRepository.GetAll();
                std.crsList = courseRepository.GetAll();
                return View(std);
            }

            var student = new Student
            {
                Name = std.Name,
                SSN = std.SSN,
                Age = std.Age,
                Gender = std.Gender,
                DepartmentId = std.DepartmentId,

            };
            studentRepository.Add(student);
           // db.Students.Add(student);
           studentRepository.SaveChanges();
          //  db.SaveChanges();
            if (std.SelectedCourses != null && std.SelectedCourses.Any())
            {
                foreach (var courseId in std.SelectedCourses)
                {
                    var enrollment = new Enrollment
                    {
                        StudentId = student.Id,
                        CourseId = courseId,
                        Grade = 0 
                    };
                    enrollmentRepository.Add(enrollment);
                   // db.Enrollments.Add(enrollment);
                }
                studentRepository.SaveChanges();


            }
            return RedirectToAction("GetAllStudents");
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Student")]
        public IActionResult Edit(int id)
        {
            var student = studentRepository.GetQueryable()
                .Include(s => s.Enrollments)
                .FirstOrDefault(s => s.Id == id);
          //  var student = db.Students.Include(s => s.Enrollments)
                                     //.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }
            List<Department> departments = departmentRepository.GetAll();
            List<Course> crs = courseRepository.GetAll();
            AddStudentVM addStudentVM = new AddStudentVM
            {
                Id = student.Id,
                Name = student.Name,
                SSN = student.SSN,
                Age = student.Age,
                Gender = student.Gender,
                DepartmentId = student.DepartmentId,
                deptList = departments,
                crsList = crs,
                enrollments = student.Enrollments.ToList(),
                SelectedCourses = student.Enrollments.Select(e => e.CourseId).ToList(),

            };

            

            return View(addStudentVM);
        }
        [HttpPost]
        [Authorize(Roles = "Admin, Student")]
        public IActionResult Edit(AddStudentVM model)
        {
            model.deptList = departmentRepository.GetAll();
            model.crsList = courseRepository.GetAll();
            if (!ModelState.IsValid)
            {
               
                return View(model);
            }
            bool ssnExists = studentRepository.GetQueryable()
                .Any(s => s.SSN == model.SSN && s.Id != model.Id);
            // bool ssnExists = db.Students.Any(s => s.SSN == model.SSN && s.Id != model.Id);
            if (ssnExists)
            {
                ModelState.AddModelError("SSN", "This SSN already exists for another student.");
                model.deptList = departmentRepository.GetAll();
                model.crsList = courseRepository.GetAll();
                return View(model);
            }
            var existingStudent = studentRepository.GetQueryable()
                .Include(s => s.Enrollments)
                .FirstOrDefault(s => s.Id == model.Id);
            //var existingStudent = db.Students
            //    .Include(s => s.Enrollments)
            //    .FirstOrDefault(s => s.Id == model.Id);

            if (existingStudent == null)
                return NotFound();

            
            existingStudent.Name = model.Name;
            existingStudent.SSN = model.SSN;
            existingStudent.Age = model.Age;
            existingStudent.Gender = model.Gender;
            existingStudent.DepartmentId = model.DepartmentId;

            var currentCourses = existingStudent.Enrollments.Select(e => e.CourseId).ToList();
            var newCourses = model.SelectedCourses ?? new List<int>();

         
            var coursesToAdd = newCourses.Except(currentCourses).ToList();
            
            var coursesToRemove = currentCourses.Except(newCourses).ToList();

            
            var enrollmentsToRemove = existingStudent.Enrollments
                .Where(e => coursesToRemove.Contains(e.CourseId))
                .ToList();
            enrollmentRepository.DeleteRange(enrollmentsToRemove);
           // db.Enrollments.RemoveRange(enrollmentsToRemove);

          
            foreach (var courseId in coursesToAdd)
            {
                enrollmentRepository.Add(new Enrollment
                {
                    StudentId = existingStudent.Id,
                    CourseId = courseId,
                    Grade = 0
                });
               
            }

            studentRepository.SaveChanges();
            return RedirectToAction("GetAllStudents");
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var student = studentRepository.GetQueryable()
                .Include(s => s.Enrollments)
                .FirstOrDefault(s => s.Id == id);
          

            if (student == null)
                return NotFound();

            if (student.Enrollments != null && student.Enrollments.Any())
                enrollmentRepository.DeleteRange(student.Enrollments);
            //db.Enrollments.RemoveRange(student.Enrollments);
            studentRepository.Delete(student);
            studentRepository.SaveChanges();

            return RedirectToAction("GetAllStudents");
        }



    }
}
