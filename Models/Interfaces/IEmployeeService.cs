
using System.Data;

namespace LeaveMgmt.Models.Interfaces;

public interface IEmployeeService
{
    public DataTable InsertEmployee(EmployeeModel param);
    public DataTable GetEmployee(long Id);
    public DataTable UpdateEmployee(EmployeeModel param);
    public DataTable DeleteEmployee(long Id);
    public DataTable GetManagers();
}