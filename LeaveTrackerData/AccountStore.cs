using Microsoft.Data.SqlClient;

namespace LeaveTrackerData
{
    // The "database" layer for accounts: reads and writes the Accounts table.
    public class AccountStore
    {
        public List<Account> Load()
        {
            List<Account> accounts = new List<Account>();

            using SqlConnection connection = Db.Open();
            using SqlCommand command = new SqlCommand(
                @"SELECT AccountId, Username, PasswordHash, SecurityQuestion, SecurityAnswerHash, Balance
                  FROM Accounts ORDER BY AccountId", connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                accounts.Add(new Account
                {
                    AccountId = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    SecurityQuestion = reader.GetString(3),
                    SecurityAnswerHash = reader.GetString(4),
                    Balance = reader.GetInt32(5)
                });
            }
            return accounts;
        }

        public void Add(Account account)
        {
            using SqlConnection connection = Db.Open();
            using SqlCommand command = new SqlCommand(
                @"INSERT INTO Accounts (Username, PasswordHash, SecurityQuestion, SecurityAnswerHash, Balance)
                  VALUES (@username, @passwordHash, @question, @answerHash, @balance)", connection);
            command.Parameters.AddWithValue("@username", account.Username);
            command.Parameters.AddWithValue("@passwordHash", account.PasswordHash);
            command.Parameters.AddWithValue("@question", account.SecurityQuestion);
            command.Parameters.AddWithValue("@answerHash", account.SecurityAnswerHash);
            command.Parameters.AddWithValue("@balance", account.Balance);
            command.ExecuteNonQuery();
        }

        public void UpdatePasswordHash(string username, string passwordHash)
        {
            using SqlConnection connection = Db.Open();
            using SqlCommand command = new SqlCommand(
                "UPDATE Accounts SET PasswordHash = @hash WHERE Username = @username", connection);
            command.Parameters.AddWithValue("@hash", passwordHash);
            command.Parameters.AddWithValue("@username", username);
            command.ExecuteNonQuery();
        }

        public void UpdateBalance(string username, int balance)
        {
            using SqlConnection connection = Db.Open();
            using SqlCommand command = new SqlCommand(
                "UPDATE Accounts SET Balance = @balance WHERE Username = @username", connection);
            command.Parameters.AddWithValue("@balance", balance);
            command.Parameters.AddWithValue("@username", username);
            command.ExecuteNonQuery();
        }

        // Employees and leave requests are removed too (ON DELETE CASCADE).
        public bool Delete(string username)
        {
            using SqlConnection connection = Db.Open();
            using SqlCommand command = new SqlCommand(
                "DELETE FROM Accounts WHERE Username = @username", connection);
            command.Parameters.AddWithValue("@username", username);
            return command.ExecuteNonQuery() > 0;
        }
    }
}