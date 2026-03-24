using System;
using System.Data;
using System.Data.SqlClient;

namespace LibrarySystem
{
    public static class DataAccess
    {
        // Connection string assuming local SQL Server (SQLEXPRESS) or LocalDB, using Windows Authentication.
        // Change "Server=..." to your actual server instance if it's different.
        private static readonly string ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDB;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static void ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using var connection = GetConnection();
            using var command = new SqlCommand(query, connection);
            if (parameters != null)
                command.Parameters.AddRange(parameters);
            
            connection.Open();
            command.ExecuteNonQuery();
        }

        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            using var connection = GetConnection();
            using var command = new SqlCommand(query, connection);
            if (parameters != null)
                command.Parameters.AddRange(parameters);
            
            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }
}
