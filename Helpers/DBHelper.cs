using System.Data.SqlClient;

namespace SiPustakkkkkaaaaaaaa.Helpers
{
    public static class DBHelper
    {
        private static string connString =
            "Data Source=localhost\\SQLEXPRESS;Initial Catalog=SiPustaka;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connString);
        }
    }
}