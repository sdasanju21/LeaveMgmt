
using System.Data;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Services.DbHandler.DbRegister;
using Microsoft.Data.SqlClient;

namespace LeaveMgmt.Services.DbHandler;

public class DbEmployee : IEmployeeService
{
    private readonly IDbConnection _conn;

    public DbEmployee(IDbConnection conn)
    {
        _conn = conn;
    }
    public DataTable DeleteEmployee(long Id)
    {
        try
        {
            var cmd = Register.NewCommand("dbo.DELETE_EMPLOYEE", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_EMP_ID", Id);
            return cmd.GetResult();
        }
        catch
        {
            throw;
        }
    }

    public DataTable GetEmployee(long Id)
    {
        try
        {
            var cmd = Register.NewCommand("dbo.GET_EMPLOYEES_BY_ID", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_EMP_ID", Id);
            return cmd.GetResult();
        }
        catch
        {
            throw;
        }
    }

    public DataTable GetManagers()
    {
        try
        {
            var cmd = Register.NewCommand("dbo.GET_MANAGERS", _conn as SqlConnection);
            return cmd.GetResult();
        }
        catch
        {
            throw;
        }
    }

    public DataTable InsertEmployee(EmployeeModel param)
    {
        try
        {
            var cmd = Register.NewCommand("dbo.INSERT_EMPLOYEE", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_EMP_NAME", param.EmpName);
            cmd.Parameters.AddWithValue("@P_EMP_ROLE", param.EmpRole);
            cmd.Parameters.AddWithValue("@P_DOB", param.Dob);
            cmd.Parameters.AddWithValue("@P_DOJ", param.Doj);
            cmd.Parameters.AddWithValue("@P_EMAIL", param.Email);
            cmd.Parameters.AddWithValue("@P_DESIGNATION", param.Designation);
            cmd.Parameters.AddWithValue("@P_SALARY", param.Salary);
            cmd.Parameters.AddWithValue("@P_MANAGER_ID", param.ManagerId);
            return cmd.GetResult();
        }
        catch
        {
            throw;
        }
    }

    public DataTable UpdateEmployee(EmployeeModel param)
    {
        try
        {
            var cmd = Register.NewCommand("dbo.UPDATE_EMPLOYEE", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_EMP_ID", param.EmpId);
            cmd.Parameters.AddWithValue("@P_EMP_NAME", param.EmpName);
            cmd.Parameters.AddWithValue("@P_EMP_ROLE", param.EmpRole);
            cmd.Parameters.AddWithValue("@P_DOB", param.Dob);
            cmd.Parameters.AddWithValue("@P_DOJ", param.Doj);
            cmd.Parameters.AddWithValue("@P_EMAIL", param.Email);
            cmd.Parameters.AddWithValue("@P_DESIGNATION", param.Designation);
            cmd.Parameters.AddWithValue("@P_SALARY", param.Salary);
            cmd.Parameters.AddWithValue("@P_MANAGER_ID", param.ManagerId);
            return cmd.GetResult();
        }
        catch
        {
            throw;
        }
    }
}