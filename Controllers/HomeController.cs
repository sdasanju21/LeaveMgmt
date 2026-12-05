using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Utilities;
using System.Net;
using LeaveMgmt.Filters;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Antiforgery;

namespace LeaveMgmt.Controllers;

public class HomeController : RootController
{
    private readonly IAntiforgery _antiforgery;
    private readonly IDashboardServices _myService;
    public HomeController(IDashboardServices myService, IAntiforgery antiforgery)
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
    public async Task<IActionResult> GetLeaveDashboard()
    {
        if (SessionUser == null)
        {
            _cr.Message = "Session is closed.";
            _cr.Status = HttpStatusCode.InternalServerError;
            return Json(_cr);
        }
        try
        {
            var dt = _myService.GetDashboard();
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
