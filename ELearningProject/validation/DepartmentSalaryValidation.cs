using ELearningProject.Context;
using ELearningProject.Models;
using ELearningProject.Repository;
using System.ComponentModel.DataAnnotations;

namespace ELearningProject.validation
{
    public class DepartmentSalaryValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var instructor = (Instructor)validationContext.ObjectInstance;
            var departmentRepository = validationContext.GetService<IGenericRepository<Department>>();


            if (instructor.DepartmentId == 0 || instructor.Salary == 0)
                return ValidationResult.Success;
            var department = departmentRepository.GetQueryable()
                .FirstOrDefault(d => d.Id == instructor.DepartmentId);
         //   var department = db.Departments.FirstOrDefault(d => d.Id == instructor.DepartmentId);

            if (department == null)
                return ValidationResult.Success;

            if (department.Name.Equals("Computer Science", StringComparison.OrdinalIgnoreCase))
            {
                if (instructor.Salary <= 10000)
                {
                    return new ValidationResult("Salary for Computer Science department must be greater than 10,000");
                }
            }
            else if (department.Name.Equals("Artificial Intelligence", StringComparison.OrdinalIgnoreCase))
            {
                if (instructor.Salary <= 15000 || instructor.Salary >= 50000)
                {
                    return new ValidationResult("Salary for Artificial Intelligence department must be between 15,000 and 50,000");
                }
            }

            return ValidationResult.Success;
        }
    }
}
