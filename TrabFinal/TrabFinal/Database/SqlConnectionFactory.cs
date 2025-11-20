using System.Data.SqlClient;

namespace CarrosApp.Database
{
    public static class SqlConnectionFactory
    {
        private static readonly string connectionString =
           "Data Source=DESKTOP-IE1FUDG\\SQLEXPRESS;Initial Catalog=trabFinal;Integrated Security=True;TrustServerCertificate=True;";


        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}

