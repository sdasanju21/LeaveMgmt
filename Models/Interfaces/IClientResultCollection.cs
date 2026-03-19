using System.Net;

namespace LeaveMgmt.Models.Interfaces;

public interface IClientResultCollection
{
    object Data { get; set; }
    HttpStatusCode Status { get; set; }
    string Message { get; set; }
}