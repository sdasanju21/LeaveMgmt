
using System.Data;
using LeaveMgmt.Models.Interfaces;
using Microsoft.Data.SqlClient;

namespace LeaveMgmt.Services.DbHandler.DbRegister
{
    public static class Register
    {
        public static void DbRegister(IServiceCollection services)
        {
            services.AddScoped<IDbConnection>((services) =>
            {
               var config = services.GetService<IConfiguration>();
               var connStr = config.GetConnectionString("DefaultConnection");
               return new SqlConnection(connStr);
            });

            services.AddTransient<ILoginService, DbLogin>();
            services.AddTransient<ILeaveApprovedServices, DbLeaveApproved>();
            services.AddTransient<IErrorServiceCollections, CustomErrorService>();
            services.AddTransient<IEmployeeService, DbEmployee>();
            services.AddTransient<IAttendenceService, DbAttendence>();
            services.AddTransient<IDashboardServices, DbDashboard>();
            
        }

        public static DataTable GetResult(this SqlCommand _cmd)
        {
            try
            {            
                DataTable dt = new();          
                using(SqlDataAdapter da = new(_cmd))
                {
                    da.Fill(dt);
                }
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    
        public static SqlCommand NewCommand(string cmdText, SqlConnection connStr, CommandType commandType = CommandType.StoredProcedure)
        {
            SqlCommand cmd = NewCommand();
            if (connStr.State == ConnectionState.Open) connStr.Close();
            connStr.Open();
            cmd.Connection = connStr;
            cmd.CommandText = cmdText;
            cmd.CommandType = commandType;
            return cmd;
        }
    
        private static SqlCommand NewCommand()
        {
            SqlCommand command = new();
            command.CommandTimeout = 0;
            return command;
        }
    
    }
}