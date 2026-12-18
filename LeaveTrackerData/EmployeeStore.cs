using Microsoft.Data.SqlClient;

namespace LeaveTrackerData
{
    // Reads and writes one account's employees in the Employees table.
    public class EmployeeStore
    {
        public List<Employee> Load(string username)
        {
            List<Employee> employees = new List<Employee>();

            using SqlConnection connection = Db.Open();
            using SqlCommand command = new SqlCommand(
                @"SELECT e.EmployeeId, e.Name, e.Email, e.JoinDate
                  FROM Employees e
                  JOIN Accounts a ON a.AccountId = e.AccountId
                  WHERE a.Username = @username
                  ORDER BY e.EmployeeId", connection);
            command.Parameters.AddWithValue("@username", username.Trim());
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                employees.Add(new Employee
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    JoinDate = reader.GetDateTime(3)
                });
            }
            return employees;
        }

        // Makes the database match the list: removed employees are deleted (their leaves go with
        // them), existing ones are updated, and new ones (Id = 0) are inserted and given their new Id.
        public void Save(string username, List<Employee> employees)
        {
            using SqlConnection connection = Db.Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            int accountId = Db.GetAccountId(connection, transaction, username);

            HashSet<int> existing = new HashSet<int>();
            using (SqlCommand command = new SqlCommand(
                "SELECT EmployeeId FROM Employees WHERE AccountId = @accountId", connection, transaction))
            {
                command.Parameters.AddWithValue("@accountId", accountId);
                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read()) existing.Add(reader.GetInt32(0));
            }

            // 1. delete employees that are no longer in the list
            HashSet<int> kept = employees.Where(e => existing.Contains(e.Id)).Select(e => e.Id).ToHashSet();
            foreach (int id in existing.Where(id => !kept.Contains(id)))
            {
                using SqlCommand delete = new SqlCommand(
                    "DELETE FROM Employees WHERE EmployeeId = @id", connection, transaction);
                delete.Parameters.AddWithValue("@id", id);
                delete.ExecuteNonQuery();
            }

            // 2. update existing employees, insert new ones
            foreach (Employee employee in employees)
            {
                if (existing.Contains(employee.Id))
                {
                    using SqlCommand update = new SqlCommand(
                        @"UPDATE Employees SET Name = @name, Email = @email, JoinDate = @join
                          WHERE EmployeeId = @id", connection, transaction);
                    update.Parameters.AddWithValue("@name", employee.Name);
                    update.Parameters.AddWithValue("@email", employee.Email);
                    update.Parameters.AddWithValue("@join", employee.JoinDate.Date);
                    update.Parameters.AddWithValue("@id", employee.Id);
                    update.ExecuteNonQuery();
                }
                else
                {
                    using SqlCommand insert = new SqlCommand(
                        @"INSERT INTO Employees (AccountId, Name, Email, JoinDate)
                          OUTPUT INSERTED.EmployeeId
                          VALUES (@accountId, @name, @email, @join)", connection, transaction);
                    insert.Parameters.AddWithValue("@accountId", accountId);
                    insert.Parameters.AddWithValue("@name", employee.Name);
                    insert.Parameters.AddWithValue("@email", employee.Email);
                    insert.Parameters.AddWithValue("@join", employee.JoinDate.Date);
                    employee.Id = (int)insert.ExecuteScalar()!;   // the database picks the Id
                }
            }

            transaction.Commit();
        }
    }
}