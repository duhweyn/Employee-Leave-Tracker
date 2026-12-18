using Microsoft.Data.SqlClient;

namespace LeaveTrackerData
{
    // The one place that knows how to reach the database.
    public static class Db
    {
        // Default: the LocalDB instance we created. Set the LEAVETRACKER_CONNECTION
        // environment variable to point the app at a different server without changing code.
        public static string ConnectionString { get; } =
            Environment.GetEnvironmentVariable("LEAVETRACKER_CONNECTION")
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=LeaveTrackerDb;Integrated Security=True;TrustServerCertificate=True";

        // Returns an open connection. Callers wrap it in a using block.
        public static SqlConnection Open()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        // Used to check the connection works.
        public static bool CanConnect(out string error)
        {
            try
            {
                using SqlConnection connection = Open();
                error = "";
                return true;
            }
            catch (SqlException ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // Looks up an account's ID from its username (used by the employee and leave stores).
        public static int GetAccountId(SqlConnection connection, SqlTransaction? transaction, string username)
        {
            using SqlCommand command = new SqlCommand(
                "SELECT AccountId FROM Accounts WHERE Username = @username", connection, transaction);
            command.Parameters.AddWithValue("@username", username.Trim());

            object? result = command.ExecuteScalar();
            if (result == null) throw new InvalidOperationException("Account not found: " + username);
            return (int)result;
        }
    }
}