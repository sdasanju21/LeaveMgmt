using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using System.Net;
using LeaveMgmt.Filters;
using Newtonsoft.Json;

namespace LeaveMgmt.Controllers;

public class HomeController : RootController
{
    private readonly IDashboardServices _myService;
    public HomeController(IDashboardServices myService)
    {
        _myService = myService;
    }

    [HttpGet, CustomAuthenticate]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet, CustomAuthenticate]
    public IActionResult Dashboard()
    {
        return View();
    }

    [HttpGet, CustomAuthenticate]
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
            var dt = _myService.PopulateLeaveTable(SessionUser.LoginID);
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

    [HttpGet, CustomAuthenticate]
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
    public async Task<IActionResult> LeaveDataValidate([FromBody] HomeModel data)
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

    [HttpPost, CustomAuthenticate]
    public async Task<IActionResult> ApprovedLeave([FromBody] HomeModel param)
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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        string exText = HttpContext.Request.Query["exceptionText"];
        if (string.IsNullOrEmpty(exText))
        {
            var viewModel = new ErrorViewModel
            {
                StatusMessage = "No Error Found",
                StatusCode = HttpStatusCode.OK,
                RequestId = "1"
            };
            return View(viewModel);
        }
        else
        {
            var viewModel = JsonConvert.DeserializeObject<ErrorViewModel>(exText);
            viewModel.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View(viewModel);
        }
    }
}
