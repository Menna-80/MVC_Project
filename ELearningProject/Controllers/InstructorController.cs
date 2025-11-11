using ELearningProject.Context;
using ELearningProject.Models;
using ELearningProject.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELearningProject.Controllers
{
    [Authorize(Roles = "Admin,Instructor")]
    public class InstructorController : Controller
    {
        IGenericRepository<Instructor> instructorRepository;
        IGenericRepository<Department> departmentRepository;
        //FacultyContext db;
        public InstructorController(IGenericRepository<Instructor> instructorRepository, IGenericRepository<Department> departmentRepository)
        {
            this.instructorRepository = instructorRepository;
            this.departmentRepository = departmentRepository;
        }
        public IActionResult Index()
        {
            var instructors= instructorRepository.GetQueryable()
                .Include(ins => ins.Department)
                .ToList();

            //var instructors = db.Instructors.Include(ins => ins.Department).ToList();
            return View(instructors);
        }
        public IActionResult Details(int id)
        {
            var instructorDetails =instructorRepository.GetQueryable()
                .Include(ins => ins.Department)
                .FirstOrDefault(ins => ins.Id == id);

            // var instructorDetails = db.Instructors.Include(ins => ins.Department)
            //  .FirstOrDefault(ins => ins.Id == id);
            return View(instructorDetails);
        }
      
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult AddInstructor()
        {
            ViewBag.Departments = departmentRepository.GetAll();
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult AddInstructor(Instructor ins)
        {
            ViewBag.Departments = departmentRepository.GetAll();
            if (ModelState.IsValid)
            {
                instructorRepository.Add(ins);
                // db.Instructors.Add(ins);
                instructorRepository.SaveChanges();
                return RedirectToAction("Index");
            }

            
            return View(ins);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var instructor = instructorRepository.GetQueryable().FirstOrDefault(ins => ins.Id == id);
            // var instructor = db.Instructors.FirstOrDefault(ins => ins.Id == id);
            if (instructor == null)
            {
                return NotFound();
            }

            ViewBag.Departments = departmentRepository.GetAll();
            return View(instructor);
        }

        [HttpPost]
        public IActionResult Edit(Instructor ins)
        {
            if (ModelState.IsValid)
            {
                instructorRepository.Update(ins);
               // db.Instructors.Update(ins);
               instructorRepository.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Departments = departmentRepository.GetAll();
            return View(ins);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var instructor =instructorRepository.GetQueryable()
                .Include(i=>i.Department)
                .FirstOrDefault(ins => ins.Id == id);
            //  var instructor = db.Instructors.Include(i=>i.Department).FirstOrDefault(ins => ins.Id == id);

            if (instructor == null)
                return NotFound();
            instructorRepository.Delete(instructor);
            //db.Instructors.Remove(instructor);
            instructorRepository.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
