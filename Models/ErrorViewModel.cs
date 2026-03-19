using System.Net;

namespace LeaveMgmt.Models;

public class ErrorViewModel
{
    public string RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    public HttpStatusCode StatusCode { get; set; }
    public string StatusMessage { get; set; }

    public IList<ErrorViewModel> GetErrorList()
    {
        IList<ErrorViewModel> lst = new List<ErrorViewModel>();
        
        lst.Add(new ErrorViewModel
        {
            StatusCode = HttpStatusCode.InternalServerError,
            StatusMessage = "Internal Server Error."
        });
        lst.Add(new ErrorViewModel
        {
            StatusCode = HttpStatusCode.Unauthorized,
            StatusMessage = "Unauthorized access."
        });
        lst.Add(new ErrorViewModel
        {
            StatusCode = HttpStatusCode.Forbidden,
            StatusMessage = "Access denied."
        });
        lst.Add(new ErrorViewModel
        {
            StatusCode = HttpStatusCode.NotFound,
            StatusMessage = "Data Not Found..!"
        });
        lst.Add(new ErrorViewModel
        {
            StatusCode = HttpStatusCode.RequestTimeout,
            StatusMessage = "Request Timeout."
        });
        lst.Add(new ErrorViewModel
        {
            StatusCode = HttpStatusCode.TooManyRequests,
            StatusMessage = "Too Many Requests."
        });
        lst.Add(new ErrorViewModel
        {
            StatusCode = HttpStatusCode.ServiceUnavailable,
            StatusMessage = "Service Unavailable."
        });
        lst.Add(new ErrorViewModel
        {
            StatusCode = HttpStatusCode.InsufficientStorage,
            StatusMessage = "Insufficient Storage."
        });
        lst.Add(new ErrorViewModel
        {
            StatusCode = HttpStatusCode.ProxyAuthenticationRequired,
            StatusMessage = "Session Expired."
        });
        lst.Add(new ErrorViewModel
        {
            StatusCode = HttpStatusCode.BadRequest,
            StatusMessage = "Request Could Not Be Understood"
        });
        return lst;
    }
}
