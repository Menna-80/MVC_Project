using Microsoft.AspNetCore.Identity;

namespace ELearningProject.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string? StudentName { get; set; }  
        public string? InstructorName { get; set; }
        public string? address { get; set; }
    }
}
