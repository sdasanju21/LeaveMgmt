
using System.Net;
using LeaveMgmt.Models.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LeaveMgmt.Filters
{
    public class CustomAuthenticateAttribute : Attribute, IAuthorizationFilter
    {
        public CustomAuthenticateAttribute() { }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var isAuthenticated = context.HttpContext.User.Identity.IsAuthenticated;
            var reqErrorServices = context.HttpContext.RequestServices.GetRequiredService<IErrorServiceCollections>();
            if (!isAuthenticated)
            {
                var result = reqErrorServices.GetErrorMessage(HttpStatusCode.ProxyAuthenticationRequired);
                var values = new RouteValueDictionary(new
                {
                    action = "Error",
                    controller = "Home",
                    exceptionText = result
                });
                context.Result = new RedirectToRouteResult(values);
            }
        }


    }

}