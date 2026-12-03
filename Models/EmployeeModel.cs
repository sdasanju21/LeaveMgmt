
namespace LeaveMgmt.Models;

public class EmployeeModel
{
    public long EmpId { get; set; }
    public string EmpName { get; set; }
    public string EmpRole { get; set; }
    public DateOnly Dob { get; set; }
    public DateOnly Doj { get; set; }
    public string Email { get; set; }
    public string Designation { get; set; }
    public decimal Salary { get; set; }
    public long ManagerId { get; set; }
}