namespace LeaveTrackerData
{
    // One saved account. This is exactly what gets written to accounts.json.
    // Passwords and security answers are stored as salted hashes, never as plain text.
    public class Account
    {
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string SecurityQuestion { get; set; } = "";
        public string SecurityAnswerHash { get; set; } = "";
        public int Balance { get; set; } = 15;
    }
}
