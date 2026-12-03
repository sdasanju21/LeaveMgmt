using System.Data;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Services.DbHandler.DbRegister;
using Microsoft.Data.SqlClient;

namespace LeaveMgmt.Services.DbHandler;

public class DbAttendence : IAttendenceService
{
    private readonly IDbConnection _conn;

    public DbAttendence(IDbConnection conn)
    {
        _conn = conn;
    }

    public DataTable GetAttendence(long id)
    {
        try
        {
            var cmd = Register.NewCommand("dbo.GET_ATTENDENCE_BY_ID", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_ID", id);
            return cmd.GetResult();
        }
        catch
        {
            throw;
        }
    }

    public DataTable InsertAttendence(AttendenceModel param)
    {
        try
        {
            var cmd = Register.NewCommand("dbo.INSERT_ATTENDENCE", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_EMP_ID", param.EmpId);
            cmd.Parameters.AddWithValue("@P_ATTEN_DATE", param.AttenDate);
            cmd.Parameters.AddWithValue("@P_ATTEN_IN_TIME", param.AttenInTime);
            return cmd.GetResult();
        }
        catch
        {
            throw;
        }
    }

    public DataTable UpdateAttendence(AttendenceModel param)
    {
        try
        {
            var cmd = Register.NewCommand("dbo.UPDATE_OUT_ATTENDENCE", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_ATTEN_ID", param.AttenId);
            cmd.Parameters.AddWithValue("@P_ATTEN_OUT_TIME", param.AttenOutTime);
            return cmd.GetResult();
        }
        catch
        {
            throw;
        }
    }
}