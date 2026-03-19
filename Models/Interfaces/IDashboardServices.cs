
using System.Data;

namespace LeaveMgmt.Models.Interfaces
{
    public interface IDashboardServices
    {
        DataTable PopulateLeave(long Id);
        DataTable SaveLeave(HomeModel homeModel);
    }
}