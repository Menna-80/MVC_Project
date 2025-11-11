using ELearningProject.filters;
using ELearningProject.Models;
using ELearningProject.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ELearningProject.Controllers
{
    [HandleError]
    public class FilterController : Controller
    {
        private readonly IGenericRepository<Department> departmentRepository;

        public FilterController(IGenericRepository<Department> departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }

        public IActionResult Index()
        {
            throw new Exception("This is a test exception from FilterController Index action.");
        }

        [AuthorizeFilter]
        public IActionResult Dashboard()
        {
            return Content("Welcome Admin!");
        }

        [HttpGet]
        [AddHeaderResultFilter]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [Custom]
        public IActionResult Add(Department department)
        {
            if (ModelState.IsValid)
            {
                departmentRepository.Add(department);
                departmentRepository.SaveChanges();
                return RedirectToAction("Index", "Department");
            }
            return View(department);
        }
    }
}