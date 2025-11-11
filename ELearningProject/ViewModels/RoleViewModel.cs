using System.ComponentModel.DataAnnotations;

namespace ELearningProject.ViewModels
{
    public class RoleViewModel
    {
     
        [Display(Name = "Role Name")]
        public string Type { get; set; }
    }
}
