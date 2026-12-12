using System;
using System.Configuration;
using System.Data.SqlClient;

namespace RentACarApp.DataAccess
{
    public static class RentACarDb
    {
        public static SqlConnection CreateConnection()
        {
            var cs = ConfigurationManager.ConnectionStrings["RentACarDB"];
            if (cs == null)
                throw new InvalidOperationException("RentACarDB bağlantı sətri App.config-də tapılmadı.");
            return new SqlConnection(cs.ConnectionString);
        }
    }
}
