using ELearningProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ELearningProject.filters
{
    public class CustomAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments["department"] is not Department dept)
            {
                var controller = (Controller)context.Controller;
                controller.ModelState.AddModelError("", "Invalid department data.");
                context.Result = controller.View("Add");
                return;
            }

            var location = dept.Location?.ToLower();

            if (location is not ("smart" or "fayoum"))
            {
                var controller = (Controller)context.Controller;
                controller.ModelState.AddModelError("Location", "Department location must be either Smart or Fayoum.");
                context.Result = controller.View("Add", dept);
                return;
            }
            base.OnActionExecuting(context);
        }

    }



    public class AddHeaderResultFilter : Attribute, IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {

            context.HttpContext.Response.Headers.Add("Result-Filter", "this is a key from result filter");
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {

        }
    }
}