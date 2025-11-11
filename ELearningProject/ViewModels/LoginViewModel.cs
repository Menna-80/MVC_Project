using System.ComponentModel.DataAnnotations;

namespace ELearningProject.ViewModels
{
    public class LoginViewModel
    {
        [Required (ErrorMessage ="*")]
        [Display (Name = "User name")]
   
        public string Username { get; set; }
        [DataType(DataType.Password)]
        [Required (ErrorMessage ="*")]
        public string Password { get; set; }

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}
