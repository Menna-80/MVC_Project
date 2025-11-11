using ELearningProject.Context;
using ELearningProject.Models;
using ELearningProject.Repository;
using System.ComponentModel.DataAnnotations;

namespace ELearningProject.validation
{
    public class UniqueEmail:ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string email = value as string;
            var instructorRepository = validationContext.GetService<IGenericRepository<Instructor>>();
            var instructor = (Instructor)validationContext.ObjectInstance;
            var emailDB = instructorRepository.GetQueryable()
                .Any(e => e.Email.ToLower() == email.ToLower() && e.Id != instructor.Id);
            if (emailDB)
            {
                return new ValidationResult("Email already exists. Please use a different email.");
            }
            return ValidationResult.Success;
        }
    }
}
