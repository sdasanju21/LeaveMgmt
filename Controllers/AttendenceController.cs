

using System.Net;
using LeaveMgmt.Filters;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Controllers;

public class AttendenceController : RootController
{
    private readonly IAntiforgery _antiforgery;
    private readonly IAttendenceService _myService;
    public AttendenceController(IAttendenceService service, IAntiforgery antiforgery)
    {
        _myService = service;
        _antiforgery = antiforgery;
    }
    [HttpGet, CustomAuthenticate]
    public IActionResult Index()
    {
        ViewData["csrf-token"] = GetAntiForgeryToken(_antiforgery);
        return View();
    }

    [HttpGet, ValidateAntiForgeryToken, CustomAuthenticate]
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

    [HttpPost, ValidateAntiForgeryToken, CustomAuthenticate]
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

    [HttpPost, ValidateAntiForgeryToken, CustomAuthenticate]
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