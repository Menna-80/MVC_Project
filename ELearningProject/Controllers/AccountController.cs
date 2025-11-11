using ELearningProject.Models;
using ELearningProject.Repository;
using ELearningProject.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ELearningProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IGenericRepository<Student> studentRepository;
        private readonly IGenericRepository<Instructor> instructorRepository;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signIn,
            RoleManager<IdentityRole> roleManager,
            IGenericRepository<Student> studentRepository,
            IGenericRepository<Instructor> instructorRepository
        )
        {
            this.userManager = userManager;
            this.signInManager = signIn;
            this.roleManager = roleManager;
            this.studentRepository = studentRepository;
            this.instructorRepository = instructorRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            await EnsureRolesCreated();
            ViewBag.Roles = new SelectList(roleManager.Roles.ToList(), "Name", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new SelectList(roleManager.Roles.ToList(), "Name", "Name");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email
            };

            var result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.Role))
                {
                    await userManager.AddToRoleAsync(user, model.Role);
                }

                // إضافة سجل Student أو Instructor وربطه بـ ApplicationUserId
                if (model.Role == "Student")
                {
                    var student = new Student
                    {
                        Name = model.UserName,
                        ApplicationUserId = user.Id,
                        Age = 0,
                        Gender = "",
                        DepartmentId = 1 // قسم افتراضي
                    };
                    studentRepository.Add(student);
                    studentRepository.SaveChanges();
                }
                else if (model.Role == "Instructor")
                {
                    var instructor = new Instructor
                    {
                        Name = model.UserName,
                        ApplicationUserId = user.Id,
                        DepartmentId = 1 // قسم افتراضي
                    };
                    instructorRepository.Add(instructor);
                    instructorRepository.SaveChanges();
                }

                return RedirectToAction("Login", "Account");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            ViewBag.Roles = new SelectList(roleManager.Roles.ToList(), "Name", "Name");
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await userManager.FindByNameAsync(model.Username);
            if (user == null)
            {
                ModelState.AddModelError("", "User not found");
                return View(model);
            }

            if (!await userManager.CheckPasswordAsync(user, model.Password))
            {
                ModelState.AddModelError("", "Invalid Login Attempt");
                return View(model);
            }

            await signInManager.SignInAsync(user, isPersistent: model.RememberMe);

            var roles = await userManager.GetRolesAsync(user);

            if (roles.Contains("Admin"))
            {
                return RedirectToAction("GetAllStudents", "Student");
            }
            else if (roles.Contains("Instructor"))
            {
                var instructor = instructorRepository.GetQueryable()
                    .FirstOrDefault(i => i.ApplicationUserId == user.Id);
                if (instructor != null)
                    return RedirectToAction("Details", "Instructor", new { id = instructor.Id });
            }
            else if (roles.Contains("student"))
            {
                var student = studentRepository.GetQueryable()
                    .FirstOrDefault(s => s.ApplicationUserId == user.Id);
                if (student != null)
                    return RedirectToAction("GetStudentDetailsVM", "Student", new { id = student.Id });
            }

            // fallback
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> SignOut()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private async Task EnsureRolesCreated()
        {
            string[] roles = { "Admin", "Student", "Instructor" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}
