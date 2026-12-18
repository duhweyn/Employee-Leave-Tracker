using System.Text.RegularExpressions;
using LeaveTrackerData;

namespace LeaveTrackerBusinessLogic
{
    public enum ResetResult
    {
        Success,
        UnknownAccount,
        WrongAnswer,
        WeakPassword
    }

    public class AuthLogic
    {
        private const int MinPasswordLength = 6;
        private readonly AccountStore store = new AccountStore();

        private static Account MakeAccount(string username, string password, string question, string answer)
        {
            return new Account
            {
                Username = username,
                PasswordHash = PasswordHasher.Hash(password),
                SecurityQuestion = question,
                SecurityAnswerHash = PasswordHasher.Hash(NormalizeAnswer(answer)),
                Balance = 15
            };
        }

        // Answers are not case-sensitive and ignore extra spaces.
        private static string NormalizeAnswer(string answer)
        {
            return answer.Trim().ToLowerInvariant();
        }

        private static int FindIndex(List<Account> accounts, string username)
        {
            return accounts.FindIndex(a => string.Equals(a.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // ---- login ----
        // Returns the account's index, or -1 when the username/password is wrong.
        public int Login(string username, string password)
        {
            List<Account> accounts = store.Load();
            int index = FindIndex(accounts, username);
            if (index != -1 && PasswordHasher.Verify(password, accounts[index].PasswordHash))
            {
                return index;
            }
            return -1;
        }

        // The username exactly as it was registered (e.g. "Dwayne" even if "dwayne" was typed).
        public string GetUsername(int index)
        {
            return store.Load()[index].Username;
        }

        // ---- create account ----
        public string[] GetSecurityQuestions()
        {
            return new string[]
            {
                "What is your favorite color?",
                "What was the name of your first pet?",
                "What city were you born in?",
                "What is your mother's maiden name?",
                "What was your first school?"
            };
        }

        // Returns an error message, or null when the password is acceptable.
        public string? ValidatePassword(string password)
        {
            if (password.Length < MinPasswordLength)
                return $"Password must be at least {MinPasswordLength} characters.";
            return null;
        }

        public bool CreateAccount(string username, string password, string question, string answer, out string message)
        {
            username = username.Trim();

            if (!Regex.IsMatch(username, "^[A-Za-z0-9_]{3,20}$"))
            {
                message = "Username must be 3-20 characters (letters, numbers or underscore).";
                return false;
            }

            string? passwordError = ValidatePassword(password);
            if (passwordError != null)
            {
                message = passwordError;
                return false;
            }

            if (string.IsNullOrWhiteSpace(question))
            {
                message = "Choose a security question.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(answer))
            {
                message = "Enter an answer to the security question.";
                return false;
            }

            if (FindIndex(store.Load(), username) != -1)
            {
                message = "That username is already taken.";
                return false;
            }

            store.Add(MakeAccount(username, password, question, answer));

            message = "Account created.";
            return true;
        }

        // ---- forgot password ----
        // Returns the account's security question, or null if the username doesn't exist.
        public string? GetSecurityQuestion(string username)
        {
            List<Account> accounts = store.Load();
            int index = FindIndex(accounts, username);
            return index == -1 ? null : accounts[index].SecurityQuestion;
        }

        public ResetResult ResetPassword(string username, string answer, string newPassword)
        {
            List<Account> accounts = store.Load();
            int index = FindIndex(accounts, username);
            if (index == -1) return ResetResult.UnknownAccount;

            if (!PasswordHasher.Verify(NormalizeAnswer(answer), accounts[index].SecurityAnswerHash))
                return ResetResult.WrongAnswer;

            if (ValidatePassword(newPassword) != null)
                return ResetResult.WeakPassword;

            store.UpdatePasswordHash(accounts[index].Username, PasswordHasher.Hash(newPassword));
            return ResetResult.Success;
        }

        // ---- delete account ----
        // Removes the account. The database deletes its employees and leave requests too (ON DELETE CASCADE).
        public bool DeleteAccount(string username)
        {
            List<Account> accounts = store.Load();
            int index = FindIndex(accounts, username);
            if (index == -1) return false;

            return store.Delete(accounts[index].Username);
        }
    }
}