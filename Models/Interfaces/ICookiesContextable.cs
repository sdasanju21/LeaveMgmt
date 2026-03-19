
namespace LeaveMgmt.Models.Interfaces;
public interface ICookiesContextable
{
    long LoginID { get; set; }
    string Email { get; set; }
    string RoleID { get; set; }
    string UserID { get; set; }
}