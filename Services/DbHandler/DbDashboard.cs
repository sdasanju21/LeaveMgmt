
using System.Data;
using System.Xml;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Services.DbHandler.DbRegister;
using LeaveMgmt.Utilities;
using Microsoft.Data.SqlClient;

namespace LeaveMgmt.Services.DbHandler;

public class DbDashboard : IDashboardServices
{
    private readonly IDbConnection _conn;

    public DbDashboard(IDbConnection conn)
    {
        _conn = conn;
    }
    
    public DataTable GetDashboard()
    {
        try
        {
            var cmd = Register.NewCommand("dbo.GET_DASHBOARD", _conn as SqlConnection);
            return cmd.GetResult();
        }
        catch
        {
            throw;
        }
    }
}