using System.ComponentModel.DataAnnotations;

namespace ELearningProject.ViewModels
{
    public class RegisterUserViewModel
    {
       
        [Display(Name = "User Name")]
        public string UserName { get; set; }

       
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
        [Required]
        public string Role { get; set; }

        // حقل جديد لاختيار الطالب أو المدرس
        public int? StudentId { get; set; }  // لو طالب
        public int? InstructorId { get; set; }

    }
}
