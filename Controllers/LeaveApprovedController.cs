using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using System.Net;
using LeaveMgmt.Filters;
using Newtonsoft.Json;

namespace LeaveMgmt.Controllers;

public class LeaveApprovedController : RootController
{
    private readonly ILeaveApprovedServices _myService;
    public LeaveApprovedController(ILeaveApprovedServices myService)
    {
        _myService = myService;
    }

    [HttpGet, CustomAuthenticate]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet, CustomAuthenticate]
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
            var dt = _myService.PopulateLeaveTable(SessionUser.LoginID, "V");
            if (dt.Rows.Count > 0)
            {
                _cr.Data = dt.DatatableToJson();
            }
            else
            {
                _cr.Message = "Data not found";
            }
            _cr.Status = HttpStatusCode.OK;
        }
        catch (Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }
        return Json(_cr);
    }

    [HttpPost, CustomAuthenticate]
    public async Task<IActionResult> ApprovedLeave([FromBody] LeaveApprovedModel param)
    {
        try
        {
            var result = _myService.ApprovedLeaveUpdate(param.DetailId, SessionUser.LoginID).Rows[0];
            if (result["StatusCode"].ToBool())
            {
                _cr.Status = HttpStatusCode.OK;
            }
            else
            {
                _cr.Status = HttpStatusCode.Forbidden;
            }
            _cr.Message = result["Message"].ToString();
            Console.WriteLine(param.DetailId.ToString());
        }
        catch (Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }
        return Json(_cr);
    }
}
