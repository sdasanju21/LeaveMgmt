

using System.Net;
using LeaveMgmt.Filters;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Controllers;

public class AttendenceController : RootController
{
    private readonly IAttendenceService _myService;
    public AttendenceController(IAttendenceService service)
    {
        _myService = service;
    }
    [HttpGet, CustomAuthenticate]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet, CustomAuthenticate]
    public IActionResult InitializeForm()
    {
        try
        {
            var uId = SessionUser.LoginID;
            var dt = _myService.GetAttendence(uId);
            if (dt.Rows.Count > 0)
            {
                _cr.Data = dt.DatatableToJson();
                _cr.Status = HttpStatusCode.OK;
            }
            else
            {
                _cr.Status = HttpStatusCode.NotFound;
                _cr.Message = "Data not found";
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
    public IActionResult SaveInAttendence([FromBody] AttendenceModel data)
    {
        if (data == null)
        {
            _cr.Message = "Value not set";
            _cr.Status = HttpStatusCode.BadRequest;
            return Json(_cr);
        }
        try
        {
            var dr = _myService.InsertAttendence(data).Rows[0];
            _cr.Message = dr["Message"].ToString();
            if (dr["IsSuccess"].ToBool())
                _cr.Status = HttpStatusCode.OK;
            else
                _cr.Status = HttpStatusCode.Forbidden;
        }
        catch(Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }
        return Json(_cr);
    }

    [HttpPost, CustomAuthenticate]
    public IActionResult SaveOutAttendence([FromBody] AttendenceModel data)
    {
        if (data == null)
        {
            _cr.Message = "Value not set";
            _cr.Status = HttpStatusCode.BadRequest;
            return Json(_cr);
        }
        try
        {
            var dr = _myService.UpdateAttendence(data).Rows[0];
            _cr.Message = dr["Message"].ToString();
            if (dr["IsSuccess"].ToBool())
                _cr.Status = HttpStatusCode.OK;
            else
                _cr.Status = HttpStatusCode.Forbidden;
        }
        catch(Exception ex)
        {
            _cr.Message = ex.Message;
            _cr.Status = HttpStatusCode.InternalServerError;
        }
        return Json(_cr);
    }
}