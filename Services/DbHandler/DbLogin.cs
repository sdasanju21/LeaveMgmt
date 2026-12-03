
using System.Data;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Services.DbHandler.DbRegister;
using Microsoft.Data.SqlClient;

namespace LeaveMgmt.Services.DbHandler;

public class DbLogin : ILoginService
{
    private readonly IDbConnection _conn;
    public DbLogin(IDbConnection conn)
    {
        _conn = conn;
    }
    
    public DataTable GetUserAuthenticate(string userName, string password)
    {
        var cmd = Register.NewCommand("[dbo].[GET_USERS]", _conn as SqlConnection);
        cmd.Parameters.AddWithValue("@P_USER_ID", userName);
        cmd.Parameters.AddWithValue("@P_PASSWORD", password);
        return Register.GetResult(cmd);
    }

    public DataTable GetUserPrivilege(long id)
    {
        var cmd = Register.NewCommand("dbo.GET_USER_ROLE", _conn as SqlConnection);
        cmd.Parameters.AddWithValue("@P_ID", id);
        return cmd.GetResult();
    }

}