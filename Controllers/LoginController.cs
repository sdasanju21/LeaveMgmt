
using System.Net;
using System.Security.Claims;
using LeaveMgmt.Filters;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Controllers;

public class LoginController : RootController
{
    private readonly IAntiforgery _antiforgery;
    private readonly ILoginService _myService;
    public LoginController(ILoginService myService, IAntiforgery antiforgery)
    {
        _myService = myService;
        _antiforgery = antiforgery;
    }

    public IActionResult Index()
    {
        ViewData["csrf-token"] = GetAntiForgeryToken(_antiforgery);
        return View();
    }

    [HttpGet, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        _cr.Status = HttpStatusCode.OK;
        _cr.Message = "Successfully you are logout.";

        return Json(_cr);
    }

    [HttpGet, ValidateAntiForgeryToken, CustomAuthenticate]
    public IActionResult GetRolePrivilege()
    {
        if (SessionUser == null)
        {
            _cr.Message = "Session is closed.";
            _cr.Status = HttpStatusCode.InternalServerError;
            return Json(_cr);
        }
        try
        {
            var dt = _myService.GetUserPrivilege(SessionUser.LoginID);
            if (dt.Rows.Count > 0)
            {
                _cr.Data = dt.DatatableToJson();
                _cr.Status = HttpStatusCode.OK;
            }
            else
            {
                _cr.Message = "Data not found";
                _cr.Status = HttpStatusCode.NotFound;
            }

        }
        catch (Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }

        return Json(_cr);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> GetAuthenticate([FromBody] LoginModel userLogin)
    {
        try
        {
            if (string.IsNullOrEmpty(userLogin.UserId) && string.IsNullOrEmpty(userLogin.Password))
            {
                throw new Exception("User Id and Password are not empty.");
            }
            var user = _myService.GetUserAuthenticate(userLogin.UserId, userLogin.Password).Rows[0];
            if (user["IsSuccess"].ToBool())
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Email, userLogin.UserId),
                    new Claim(ClaimTypes.Sid, user["ID"].ToString()),
                    new Claim(ClaimTypes.Role, user["USER_TYPE"].ToString()),
                    new Claim(ClaimTypes.NameIdentifier, user["USER_NAME"].ToString())
                };

                var claimsIdentity = new ClaimsIdentity(
                    claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var authProperties = new AuthenticationProperties
                {
                    ExpiresUtc = DateTime.Now.AddMinutes(30),
                };

                await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

                _cr.Data = user["USER_TYPE"];
            }

            _cr.Message = user["IsSuccess"].ToBool() ? user["Msg"].ToString() : user["ErrorMessage"].ToString();
            _cr.Status = user["IsSuccess"].ToBool() ? HttpStatusCode.OK : HttpStatusCode.NotAcceptable;
            return Json(_cr);
        }
        catch (Exception ex)
        {
            return Json(
                _cr.Message = ex.Message,
                _cr.Status = HttpStatusCode.BadRequest
            );
        }
    }
}