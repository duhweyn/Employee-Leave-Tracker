using Microsoft.Data.SqlClient;

namespace LeaveTrackerData
{
    // Reads and writes one account's leave requests in the LeaveRequests table.
    public class LeaveStore
    {
        public List<LeaveRequest> Load(string username)
        {
            List<LeaveRequest> requests = new List<LeaveRequest>();

            using SqlConnection connection = Db.Open();
            using SqlCommand command = new SqlCommand(
                @"SELECT lr.LeaveRequestId, lr.EmployeeId, lr.StartDate, lr.Days, lr.LeaveType, lr.Reason
                  FROM LeaveRequests lr
                  JOIN Employees e ON e.EmployeeId = lr.EmployeeId
                  JOIN Accounts a ON a.AccountId = e.AccountId
                  WHERE a.Username = @username
                  ORDER BY lr.LeaveRequestId", connection);
            command.Parameters.AddWithValue("@username", username.Trim());
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                requests.Add(new LeaveRequest
                {
                    Id = reader.GetInt32(0),
                    EmployeeId = reader.GetInt32(1),
                    StartDate = reader.GetDateTime(2),
                    Days = reader.GetInt32(3),
                    LeaveType = reader.GetString(4),
                    Reason = reader.GetString(5)
                });
            }
            return requests;
        }

        // Replaces all of this account's leave requests with the list, all or nothing.
        public void Save(string username, List<LeaveRequest> requests)
        {
            using SqlConnection connection = Db.Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            int accountId = Db.GetAccountId(connection, transaction, username);

            // the employees this account really owns
            HashSet<int> employeeIds = new HashSet<int>();
            using (SqlCommand command = new SqlCommand(
                "SELECT EmployeeId FROM Employees WHERE AccountId = @accountId", connection, transaction))
            {
                command.Parameters.AddWithValue("@accountId", accountId);
                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read()) employeeIds.Add(reader.GetInt32(0));
            }

            // wipe the old rows
            using (SqlCommand wipe = new SqlCommand(
                @"DELETE lr FROM LeaveRequests lr
                  JOIN Employees e ON e.EmployeeId = lr.EmployeeId
                  WHERE e.AccountId = @accountId", connection, transaction))
            {
                wipe.Parameters.AddWithValue("@accountId", accountId);
                wipe.ExecuteNonQuery();
            }

            // write the current list
            foreach (LeaveRequest request in requests.Where(r => employeeIds.Contains(r.EmployeeId)))
            {
                using SqlCommand insert = new SqlCommand(
                    @"INSERT INTO LeaveRequests (EmployeeId, StartDate, Days, LeaveType, Reason)
                      OUTPUT INSERTED.LeaveRequestId
                      VALUES (@employeeId, @start, @days, @type, @reason)", connection, transaction);
                insert.Parameters.AddWithValue("@employeeId", request.EmployeeId);
                insert.Parameters.AddWithValue("@start", request.StartDate.Date);
                insert.Parameters.AddWithValue("@days", request.Days);
                insert.Parameters.AddWithValue("@type", request.LeaveType);
                insert.Parameters.AddWithValue("@reason", request.Reason);
                request.Id = (int)insert.ExecuteScalar()!;
            }

            transaction.Commit();
        }
    }
}