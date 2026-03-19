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
    public static string[] ToArray(this DataTable _dt)
    {
        try
        {
            string[] nn = _dt.AsEnumerable().Select(t => t["StoreCode"].ToString()).ToArray();
            return nn;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    public static List<T> ToList<T>(this DataTable _dt, bool isColcaseSensitive = true)
    {
        try
        {
            List<T> lst = new();
            foreach (DataRow row in _dt.Rows)
            {
                T item = GetItem<T>(row, isColcaseSensitive);
                lst.Add(item);
            }
            return lst;
        }
        catch
        {
            throw;
        }
    }
    private static T GetItem<T>(DataRow dr, bool isColcaseSensitive)
    {
        var type = typeof(T);
        T obj = Activator.CreateInstance<T>();
        foreach (DataColumn col in dr.Table.Columns)
        {
            foreach (PropertyInfo _info in type.GetProperties())
            {
                if (isColcaseSensitive)
                {
                    if (_info.Name == col.ColumnName)
                    {
                        if (dr[col.ColumnName] == DBNull.Value)
                            _info.SetValue(obj, null, null);
                        else
                            _info.SetValue(obj, dr[col.ColumnName], null);
                    }
                    else continue;
                }
                else
                {
                    if (string.Equals(_info.Name, col.ColumnName, StringComparison.OrdinalIgnoreCase))
                    {
                        if (dr[col.ColumnName] == DBNull.Value)
                            _info.SetValue(obj, null, null);
                        else
                            _info.SetValue(obj, dr[col.ColumnName], null);
                    }
                    else continue;
                }
            }
        }
        return obj;
    }
    public static DataTable ListToDataTable<T>(this IList<T> _lst)
    {
        try
        {
            DataTable dt = new(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names
                dt.Columns.Add(prop.Name);
            }
            foreach (T item in _lst)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dt.Rows.Add(values);
            }
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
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