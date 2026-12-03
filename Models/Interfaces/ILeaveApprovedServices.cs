
using System.Data;

namespace LeaveMgmt.Models.Interfaces
{
    public interface ILeaveApprovedServices
    {
        DataTable PopulateLeave(long Id);
        DataTable SaveLeave(LeaveApprovedModel homeModel);
        DataTable PopulateLeaveTable(long Id, string callInd);
        DataTable PopulateLeaveBalance(long Id);
        DataTable LeaveValidate(LeaveApprovedModel homeModel);
        DataTable ApprovedLeaveUpdate(long Id, long UserId);
        public DataTable PopulateLeaveBalanceByEmp(long Id);
        public DataTable PopulateEmployee();

        
    }
}