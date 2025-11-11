using ELearningProject.Context;
using ELearningProject.Models;
using ELearningProject.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELearningProject.Controllers
{
    [Authorize(Roles = "Admin,Instructor,Student")]
    public class DepartmentController : Controller
    {
        private IGenericRepository<Department> departmentRepository;
       
        public DepartmentController(IGenericRepository<Department> departmentRepository) {
           this.departmentRepository = departmentRepository;
        }
        public IActionResult Index()
        {
            var dept = departmentRepository.GetAll();
            return View(dept);
        }
    }
}
