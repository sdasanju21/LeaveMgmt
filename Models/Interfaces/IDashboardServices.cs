
using System.Data;

namespace LeaveMgmt.Models.Interfaces
{
    public interface IDashboardServices
    {
        DataTable PopulateLeave(long Id);
        DataTable SaveLeave(HomeModel homeModel);
        DataTable PopulateLeaveTable(long Id);
        DataTable PopulateLeaveBalance(long Id);
        DataTable LeaveValidate(HomeModel homeModel);
        DataTable ApprovedLeaveUpdate(long Id, long UserId);

    }
}