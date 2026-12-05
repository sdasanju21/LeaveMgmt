using System.Data;
using System.Reflection;
using LeaveMgmt.Models;
using System.Security.Claims;
using Newtonsoft.Json;


namespace LeaveMgmt.Utilities;

public static class AppCodes
{
    public static long ToLong(this string _num)
    {
        try
        {
            return Convert.ToInt64(_num);
        }
        catch
        {
            throw;
        }
    }
    public static int ToInt(this string _num)
    {
        try
        {
            return Convert.ToInt32(_num);
        }
        catch
        {
            throw;
        }
    }
    public static decimal ToDecimal(this string _num)
    {
        try
        {
            return Convert.ToDecimal(_num);
        }
        catch
        {
            throw;
        }
    }
    public static bool ToBool(this int _num)
    {
        return Convert.ToBoolean(_num);
    }
    public static bool ToBool(this object _obj)
    {
        return Convert.ToString(_obj).ToInt().ToBool();
    }
    public static UserCookiesContext GetCookiesValues(this HttpContext context)
    {
        try
        {
            var claims = context.User.Claims;
            return new UserCookiesContext
            {
                LoginID = claims.FirstOrDefault(t => t.Type == ClaimTypes.Sid).Value.ToLong(),
                Email = claims.FirstOrDefault(t => t.Type == ClaimTypes.Email).Value,
                RoleID = claims.FirstOrDefault(t => t.Type == ClaimTypes.Role).Value,
                UserID = claims.FirstOrDefault(t => t.Type == ClaimTypes.NameIdentifier).Value
            };
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    public static string DatatableToJson(this DataTable table)
    {
        if (table == null)
        {
            return string.Empty;
        }
        string jsonString = JsonConvert.SerializeObject(table, Formatting.Indented);

        return jsonString;
    }

}