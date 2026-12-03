
using System.Data;

namespace LeaveMgmt.Models.Interfaces;
public interface IAttendenceService
{
    public DataTable GetAttendence(long id);
    public DataTable InsertAttendence(AttendenceModel param);
    public DataTable UpdateAttendence(AttendenceModel param);
}