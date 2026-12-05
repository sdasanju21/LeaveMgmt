using System.Net;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Controllers;

public class RootController : Controller
{
    protected IClientResultCollection _cr = new ClientJsonResult() { Status = HttpStatusCode.OK };

    protected string GetStatusMessage(HttpStatusCode statusCode)
    {
        var msgServ = Request.HttpContext.RequestServices.GetRequiredService<IErrorServiceCollections>();
        var msg = msgServ.GetResponseMessage(statusCode);
        return msg;
    }

    protected UserCookiesContext SessionUser
    {
        get
        {
            if (Request.HttpContext.User.Identity.IsAuthenticated)
                return Request.HttpContext.GetCookiesValues();

            return null;
        }
    }

    protected string GetAntiForgeryToken(IAntiforgery antiforgery)
    {
        return antiforgery.GetAndStoreTokens(Request.HttpContext).RequestToken;
    }
}