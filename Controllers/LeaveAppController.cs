
using System.Net;
using LeaveMgmt.Filters;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Controllers;
public class LeaveAppController : RootController
{
    private readonly IAntiforgery _antiforgery;
    private readonly ILeaveApprovedServices _myService;
    public LeaveAppController(ILeaveApprovedServices myService, IAntiforgery antiforgery)
    {
        _myService = myService;
        _antiforgery = antiforgery;
    }

    [HttpGet, CustomAuthenticate]
    public IActionResult Index()
    {
        ViewData["csrf-token"] = GetAntiForgeryToken(_antiforgery);
        return View();
    }

    [HttpGet, ValidateAntiForgeryToken, CustomAuthenticate]
    public async Task<IActionResult> LeaveBalPopulate()
    {
        if (SessionUser == null)
        {
            _cr.Message = "Session is closed.";
            _cr.Status = HttpStatusCode.InternalServerError;
            return Json(_cr);
        }
        try
        {
            var dt = _myService.PopulateLeaveBalance(SessionUser.LoginID);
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

    [HttpGet, ValidateAntiForgeryToken, CustomAuthenticate]
    public async Task<IActionResult> LeaveTablePopulate()
    {
        if (SessionUser == null)
        {
            _cr.Message = "Session is closed.";
            _cr.Status = HttpStatusCode.InternalServerError;
            return Json(_cr);
        }
        try
        {
            var dt = _myService.PopulateLeaveTable(SessionUser.LoginID, "A");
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

    [HttpPost, ValidateAntiForgeryToken, CustomAuthenticate]
    public async Task<IActionResult> SaveLeaveApplication([FromBody] LeaveApprovedModel leave)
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
            var dr = _myService.SaveLeave(leave).Rows[0];
            _cr.Message = dr["Message"].ToString();
            if (dr["StatusCode"].ToBool())
                _cr.Status = HttpStatusCode.OK;
            else
                _cr.Status = HttpStatusCode.Forbidden;
        }
        catch (Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }
        return Json(_cr);
    }

    [HttpPost, ValidateAntiForgeryToken, CustomAuthenticate]
    public async Task<IActionResult> LeaveDataValidate([FromBody] LeaveApprovedModel data)
    {
        if (data == null)
        {
            _cr.Message = "Value not set";
            _cr.Status = HttpStatusCode.BadRequest;
            return Json(_cr);
        }
        try
        {
            data.EmpId = SessionUser.LoginID.ToString();
            var dr = _myService.LeaveValidate(data).Rows[0];
            _cr.Message = dr["Message"].ToString();
            if (!dr["StatusCode"].ToBool())
            {
                _cr.Data = dr["StatusCode"].ToBool();
                _cr.Status = HttpStatusCode.OK;
            }
            else
                _cr.Status = HttpStatusCode.Forbidden;
        }
        catch (Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }
        return Json(_cr);
    }

    [HttpGet, ValidateAntiForgeryToken, CustomAuthenticate]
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
}
