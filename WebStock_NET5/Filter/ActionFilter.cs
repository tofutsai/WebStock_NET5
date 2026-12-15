using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;
using static WebStock_NET5.Common;

namespace WebStock_NET5.Filter
{
    public class ActionFilter : IActionFilter
    {
        public UserInfo UserInfo { get; set; }
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // 只要 Controller 或 Action 有標記 [AllowAnonymous]，就直接放行
            bool hasAllowAnonymous = context.ActionDescriptor.EndpointMetadata
                .Any(em => em is IAllowAnonymous);

            if (hasAllowAnonymous)
            {
                return;
            }

            var token = context.HttpContext.Request.Headers["Content-Language"].ToString();
            if (string.IsNullOrWhiteSpace(token))
            {
                // 直接短路回傳 401，比丟出一般 Exception 更符合 RESTful 規範
                context.Result = new UnauthorizedObjectResult(new { message = "Authorization Access denied" });
                return;
            }

            var userInfo = DecodeJWTToken(token);
            if (userInfo == null)
            {
                context.Result = new UnauthorizedObjectResult(new { message = "Invalid Token" });
                return;
            }

            context.HttpContext.Items["UserInfo"] = userInfo;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            //context.HttpContext.Response.WriteAsync($"{GetType().Name} out. \r\n");
        }
    }
}
