
using System.Net;
using LeaveMgmt.Models.Interfaces;

namespace LeaveMgmt.Models;

public class ClientJsonResult : IClientResultCollection
{
    public object Data { get; set; }
    public HttpStatusCode Status { get; set; }
    public string Message { get; set; }

}

public class ErrorClientResult : ClientJsonResult
{
    public string StackTrace { get; set; }
    public string RequestUrl { get; set; }
}

public class UserCookiesContext : ICookiesContextable
{
    public long LoginID { get; set; }
    public string Email { get; set; }
    public string RoleID { get; set; }
    public string UserID { get; set; }
}