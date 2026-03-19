using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using System.Net;

namespace LeaveMgmt.Controllers;

public class HomeController : RootController
{
    private readonly IDashboardServices _myService;
    public HomeController(IDashboardServices myService)
    {
        _myService = myService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Dashboard()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> LeavePopulate()
    {
        if (SessionUser == null)
        {
            _cr.Message = "Session is closed.";
            _cr.Status = HttpStatusCode.InternalServerError;
            return Json(_cr);
        }
        try
        {
            var dt = _myService.PopulateLeave(SessionUser.LoginID);
            _cr.Data = dt.DatatableToJson();
            _cr.Status = HttpStatusCode.OK;
        }
        catch (Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }
        return Json(_cr);
    }

    [HttpPost]
    public async Task<IActionResult> SaveLeaveApplication([FromBody] HomeModel leave)
    {
        if (leave == null)
        {
            _cr.Message = "Value not set";
            _cr.Status = HttpStatusCode.BadRequest;
            return Json(_cr);
        }
        try
        {
            leave.EmpId = SessionUser.LoginID.ToString();
            _myService.SaveLeave(leave);
            _cr.Message = "";
            _cr.Status = HttpStatusCode.OK;
        }
        catch (Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }
        return Json(_cr);
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
