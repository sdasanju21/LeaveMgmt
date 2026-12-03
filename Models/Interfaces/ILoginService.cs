
using System.Data;

namespace LeaveMgmt.Models.Interfaces;

public interface ILoginService
{
    DataTable GetUserAuthenticate(string userName,string password);
    
    public DataTable GetUserPrivilege(long id);
}