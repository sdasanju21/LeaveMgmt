
using System.Data;
using System.Xml;
using LeaveMgmt.Models;
using LeaveMgmt.Models.Interfaces;
using LeaveMgmt.Services.DbHandler.DbRegister;
using LeaveMgmt.Utilities;
using Microsoft.Data.SqlClient;

namespace LeaveMgmt.Services.DbHandler
{
    public class DbLeaveApproved : ILeaveApprovedServices
    {
        private readonly IDbConnection _conn;

        public DbLeaveApproved(IDbConnection conn)
        {
            _conn = conn;
        }

        public DataTable PopulateLeave(long Id)
        {
            try
            {
                var cmd = Register.NewCommand("dbo.GET_MST_LEAVE", _conn as SqlConnection);
                cmd.Parameters.AddWithValue("@P_ID", Id);
                return cmd.GetResult();
            }
            catch
            {
                throw;
            }
        }

        public DataTable SaveLeave(LeaveApprovedModel homeModel)
        {
            try
            {
                var cmd = Register.NewCommand("INSERT_DAT_EMP_LEAVE", _conn as SqlConnection);
                cmd.Parameters.AddWithValue("@P_LEAVE_ID", homeModel.LeaveId.ToInt());
                cmd.Parameters.AddWithValue("@P_ID", homeModel.EmpId.ToLong());
                cmd.Parameters.AddWithValue("@P_DATE_FROM", homeModel.DateFrom);
                cmd.Parameters.AddWithValue("@P_DATE_TO", homeModel.DateTo);
                cmd.Parameters.AddWithValue("@P_NO_OF_DAYS", homeModel.NoOfDays);
                cmd.Parameters.AddWithValue("@P_REMARKS", homeModel.Remarks);
                return cmd.GetResult();
            }
            catch
            {
                throw;
            }
        }

        public DataTable PopulateLeaveTable(long Id, string callInd)
        {
            var cmd = Register.NewCommand("GET_DASHBOARD_DETAILS", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_ID", Id);
            cmd.Parameters.AddWithValue("@P_IND", callInd);
            return cmd.GetResult();
        }

        public DataTable PopulateLeaveBalance(long Id)
        {
            var cmd = Register.NewCommand("GET_LEAVE_DETAILS", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_ID", Id);
            return cmd.GetResult();
        }

        public DataTable PopulateLeaveBalanceByEmp(long Id)
        {
            var cmd = Register.NewCommand("GET_LEAVE_DETAILS_BY_EMP_ID", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_EMP_ID", Id);
            return cmd.GetResult();
        }

        public DataTable LeaveValidate(LeaveApprovedModel homeModel)
        {
            var cmd = Register.NewCommand("LEAVE_VALIDATE", _conn as SqlConnection);
            cmd.Parameters.AddWithValue("@P_DATE_FROM", homeModel.DateFrom);
            cmd.Parameters.AddWithValue("@P_DATE_TO", homeModel.DateTo);
            cmd.Parameters.AddWithValue("@P_EMP_ID", homeModel.EmpId);
            return cmd.GetResult();
        }
        
        public DataTable ApprovedLeaveUpdate(long Id, long UserId)
        {
            try
            {
                var cmd = Register.NewCommand("dbo.UPDATE_DAT_EMP_LEAVE", _conn as SqlConnection);
                cmd.Parameters.AddWithValue("@P_DETAIL_ID", Id);
                cmd.Parameters.AddWithValue("@P_APPROVED_BY", UserId);
                return cmd.GetResult();
            }
            catch
            {
                throw;
            }
        }
        
        public DataTable PopulateEmployee()
        {
            try
            {
                var cmd = Register.NewCommand("dbo.GET_EMPLOYEE_LIST", _conn as SqlConnection);
                return cmd.GetResult();
            }
            catch
            {
                throw;
            }
        }
    }
}