namespace LeaveMgmt.Models;
public class AttendenceModel
{
    public long AttenId { get; set; }
    public long EmpId { get; set; }
    public DateOnly AttenDate { get; set; }
    public TimeOnly AttenInTime { get; set; }
    public TimeOnly AttenOutTime { get; set; }
    public TimeOnly TimeSpan { get; set; }
}