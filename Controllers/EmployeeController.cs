
using System.Net;
using LeaveMgmt.Filters;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Controllers;

public class EmployeeController : RootController
{
    private readonly IAntiforgery _antiforgery;
    private readonly IEmployeeService _myService;
    public EmployeeController(IEmployeeService myService, IAntiforgery antiforgery)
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
    public IActionResult GetManager()
    {
        try
        {
            if (SessionUser == null)
            {
                _cr.Message = "Session is closed.";
                _cr.Status = HttpStatusCode.InternalServerError;
                return Json(_cr);
            }
            var dt = _myService.GetManagers();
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
    public IActionResult SaveEmp([FromBody] EmployeeModel data)
    {
        try
        {
            if (data == null)
            {
                _cr.Message = "Value not set";
                _cr.Status = HttpStatusCode.BadRequest;
                return Json(_cr);
            }

            var dr = _myService.InsertEmployee(data).Rows[0];
            _cr.Message = dr["Message"].ToString();
            if (dr["IsSuccess"].ToBool())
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
    public IActionResult ModifyEmp([FromBody] EmployeeModel data)
    {
        try
        {
            if (data == null)
            {
                _cr.Message = "Value not set";
                _cr.Status = HttpStatusCode.BadRequest;
                return Json(_cr);
            }

            var dr = _myService.UpdateEmployee(data).Rows[0];
            _cr.Message = dr["Message"].ToString();
            if (dr["IsSuccess"].ToBool())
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
    public IActionResult ReadEmp([FromBody] EmployeeModel data)
    {
        try
        {
            if (SessionUser == null)
            {
                _cr.Message = "Session is closed.";
                _cr.Status = HttpStatusCode.InternalServerError;
                return Json(_cr);
            }

            if(data == null)
            {
                _cr.Message = "Value not set";
                _cr.Status = HttpStatusCode.BadRequest;
                return Json(_cr);
            }

            var dt = _myService.GetEmployee(data.EmpId);
            if(dt.Rows.Count > 0)
                _cr.Data = dt.DatatableToJson();
            else
                _cr.Message = "Data not found";
            _cr.Status = HttpStatusCode.OK;
        }
        catch (Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }
        return Json(_cr);
    }
    [HttpPost, ValidateAntiForgeryToken, CustomAuthenticate]
    public IActionResult RemoveEmp([FromBody] EmployeeModel data)
    {
        try
        {
            if (SessionUser == null)
            {
                _cr.Message = "Session is closed.";
                _cr.Status = HttpStatusCode.InternalServerError;
                return Json(_cr);
            }

            if (data == null)
            {
                _cr.Message = "Value not set";
                _cr.Status = HttpStatusCode.BadRequest;
                return Json(_cr);
            }

             var dr = _myService.DeleteEmployee(data.EmpId).Rows[0];
            _cr.Message = dr["Message"].ToString();
            if (dr["IsSuccess"].ToBool())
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
}
