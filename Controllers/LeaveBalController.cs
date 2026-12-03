
using System.Net;
using LeaveMgmt.Filters;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Controllers;

public class LeaveBalController : RootController
{
    private readonly ILeaveApprovedServices _myService;
    public LeaveBalController(ILeaveApprovedServices myService)
    {
        _myService = myService;
    }
    
    [HttpGet, CustomAuthenticate]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet, CustomAuthenticate]
    public IActionResult GetEmployeeDropdown()
    {
        if (SessionUser == null)
        {
            _cr.Message = "Session is closed.";
            _cr.Status = HttpStatusCode.InternalServerError;
            return Json(_cr);
        }
        try
        {
            var dt = _myService.PopulateEmployee();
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
        catch(Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }
        return Json(_cr);
    }

    [HttpPost, CustomAuthenticate]
    public async Task<IActionResult> LeaveBalPopulate([FromBody] LeaveBalanceModel param)
    {
        if (SessionUser == null)
        {
            _cr.Message = "Session is closed.";
            _cr.Status = HttpStatusCode.InternalServerError;
            return Json(_cr);
        }
        if(param == null)
        {
            _cr.Message = "Value not assing.";
            _cr.Status = HttpStatusCode.BadRequest;
            return Json(_cr);
        }
        try
        {
            var dt = _myService.PopulateLeaveBalanceByEmp(param.EmpId);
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