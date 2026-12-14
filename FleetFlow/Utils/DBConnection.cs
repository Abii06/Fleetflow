
using Microsoft.Data.SqlClient;

namespace FleetFlow.Utils
{
    public static class DBConnection
    {
        private static SqlConnection? connection;

        public static SqlConnection getConnection()
        {
            string connectionString = PropertyUtil.getPropertyString();

            connection = new SqlConnection(connectionString);

            return connection;
        }
    }
}
