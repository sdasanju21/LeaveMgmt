
namespace LeaveMgmt.Models
{
    public class LeaveApprovedModel
    {
        public long DetailId { get; set; }
        public string LeaveId { get; set; }
        public string EmpId { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public int NoOfDays { get; set; }
        public string Remarks { get; set; }
        public bool ApproveFlag { get; set; }
        public string ApproveBy { get; set; }       
    }

    public class LeaveBalanceModel
    {
        public long EmpId { get; set; }
    }
    
}