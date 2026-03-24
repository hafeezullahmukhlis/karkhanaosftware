using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace karkhanaosftware
{
    public static class DBConn
    {
        public static SqlConnection GetConnection()
        {
            var cs = ConfigurationManager.ConnectionStrings["MyDbConnection"];

            if (cs == null)
                throw new Exception("Connection string 'MyDbConnection' not found in App.config");

            SqlConnection conn = new SqlConnection(cs.ConnectionString);
            conn.Open();
            return conn;
        }

    }
}
