namespace LeaveMgmt.Models;

public class DbContextModel
{
    public int IsSuccess { get; set; }
    public string ErrorMessage { get; set; }
    public int? ErrorSeverity { get; set; }
    public int? ErrorState { get; set; }
    public string Msg { get; set; }
}
