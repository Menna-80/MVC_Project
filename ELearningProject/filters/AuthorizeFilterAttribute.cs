using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ELearningProject.filters
{
    public class AuthorizeFilterAttribute: Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var hasRole = context.HttpContext.Request.Headers.TryGetValue("Role", out var role);

           
            if (!hasRole)
            {
                context.Result = new UnauthorizedResult(); 
                return;
            }

           
            if (role.ToString().ToLower() != "admin")
            {
                context.Result = new ForbidResult();
                return;
            }

           
        }
    }
    
   
}
