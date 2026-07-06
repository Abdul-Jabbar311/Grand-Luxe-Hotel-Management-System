// ============================================================
//  AdminAuthFilter.cs
//  Action filter that protects admin routes.
//  Any controller or action decorated with [AdminAuth] will
//  redirect unauthenticated users to Admin/Login.
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GrandLuxeHotel.Filters
{
    public class AdminAuthAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var adminId = context.HttpContext.Session.GetInt32("AdminId");

            if (adminId == null)
            {
                context.Result = new RedirectToActionResult("Login", "Admin", null);
            }

            base.OnActionExecuting(context);
        }
    }
}