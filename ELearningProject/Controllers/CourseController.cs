using ELearningProject.Context;
using ELearningProject.Models;
using ELearningProject.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NLog;

namespace ELearningProject.Controllers
{
    [Authorize(Roles = "Admin,Instructor,Student")]
    public class CourseController : Controller
    {
        private IGenericRepository<Course> courseRepository;
        private IGenericRepository<Department> departmentRepository;
        private IGenericRepository<CourseDepartment> courseDepartmentRepository;
       // FacultyContext db;
        public CourseController(
            IGenericRepository<Course> courseRepository,
            IGenericRepository<Department> departmentRepository,
            IGenericRepository<CourseDepartment> courseDepartmentRepository) 
        { 
            this.courseRepository = courseRepository;
            this.departmentRepository = departmentRepository;
            this.courseDepartmentRepository = courseDepartmentRepository;
        }
        //private readonly NLog.ILogger _logger = NLog.LogManager.GetCurrentClassLogger();

        public IActionResult Index()
        {
           // _logger.Info("course page visited");
            var courses = courseRepository.GetAll();
            return View(courses);
        }

        public IActionResult IsCourseNameAvailable(string name, int departmentId, int id = 0)
        {
            var exists = courseDepartmentRepository.GetQueryable()
                .Include(cd => cd.Course)
                .Any(cd => cd.DepartmentId == departmentId &&
                           cd.Course.Name.ToLower() == name.ToLower() &&
                           cd.Course.Id != id);
            return Json(!exists);
        }

        public IActionResult IsMinDegreeLessThanDegree(int minDegree, int degree)
        {
            if (minDegree >= degree)
            {
                return Json(false);
            }
            return Json(true);
        }
        [Authorize(Roles = "Admin,Instructor,Student")]
        public IActionResult Details(int id)
        {
            var crsDetails = courseRepository.GetQueryable()
                .Include(c => c.CourseDepartments)
                .ThenInclude(cd => cd.Department)
                .FirstOrDefault(crs => crs.Id == id);
            return View(crsDetails);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult AddCourse()
        {
            ViewBag.Departments = departmentRepository.GetAll();

            return View();
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult AddCourse(Course crs)
        {
            ViewBag.Departments = departmentRepository.GetAll();
            if (ModelState.IsValid)
            {
                courseRepository.Add(crs);
                courseRepository.SaveChanges();
                courseDepartmentRepository.Add(new CourseDepartment
                {
                    CourseId = crs.Id,
                    DepartmentId = crs.DepartmentId
                });
               
               courseRepository.SaveChanges();
                return RedirectToAction("Index");
            }
           
            return View(crs);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var crs = courseRepository.GetQueryable()
                .Include(c => c.CourseDepartments)
                .FirstOrDefault(c => c.Id == id);
          

            if (crs != null && crs.CourseDepartments?.Any() == true)
            {
                // Set DepartmentId for the form
                crs.DepartmentId = crs.CourseDepartments.First().DepartmentId;
            }
            ViewBag.Departments = departmentRepository.GetAll();

            return View(crs);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(Course crs)
        {
            ViewBag.Departments = departmentRepository.GetAll();

            if (ModelState.IsValid)
            {
                 courseRepository.Update(crs);
                 courseRepository.SaveChanges();
               
                return RedirectToAction("Index");
            }
            return View(crs);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id) 
        {
          
            var course = courseRepository.GetQueryable()
                .FirstOrDefault(crs => crs.Id == id);
            // var course = db.Courses.FirstOrDefault(crs=>crs.Id==id);

            if (course == null)
                return NotFound();
           courseRepository.Delete(course);
            courseRepository.SaveChanges();
           
            return RedirectToAction("Index");
        }


    }
}
