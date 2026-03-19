
using System.Net;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using Newtonsoft.Json;

namespace LeaveMgmt.Services;
public class CustomErrorService : IErrorServiceCollections
{
    public string GetErrorMessage(HttpStatusCode _statusCode)
    {
        var errorMsg = new ErrorViewModel().GetErrorList().Where(t => t.StatusCode.Equals(_statusCode)).FirstOrDefault();
        return JsonConvert.SerializeObject(errorMsg);
    }

    public string GetResponseMessage(HttpStatusCode _statusCode)
    {
        var errorMsg = new ErrorViewModel().GetErrorList().Where(t => t.StatusCode.Equals(_statusCode)).FirstOrDefault();
        return errorMsg.StatusMessage;
    }
}