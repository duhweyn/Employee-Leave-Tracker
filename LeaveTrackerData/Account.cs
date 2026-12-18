namespace LeaveTrackerData
{
    // One account row from the Accounts table.
    // Passwords and security answers are stored as salted hashes, never as plain text.
    public class Account
    {
        public int AccountId { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string SecurityQuestion { get; set; } = "";
        public string SecurityAnswerHash { get; set; } = "";
        public int Balance { get; set; } = 15;
    }
}