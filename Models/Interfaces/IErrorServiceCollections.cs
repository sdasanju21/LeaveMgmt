
using System.Net;

namespace LeaveMgmt.Models.Interfaces;
public interface IErrorServiceCollections
{
    string GetErrorMessage(HttpStatusCode _statusCode);
    string GetResponseMessage(HttpStatusCode _statusCode);
}