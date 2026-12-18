using LeaveTrackerData;

namespace LeaveTrackerBusinessLogic
{
    public class LeaveLogic
    {
        private AccountStore store = new AccountStore();
        private LeaveStore leaveStore = new LeaveStore();
        private int yearlyAllowance = 15;

        // ---- original methods (still used by the console app) ----
        // userIndex is the position of the account in accounts.json (what AuthLogic.Login returns).
        public int GetBalance(int userIndex)
        {
            return store.Load()[userIndex].Balance;
        }

        public bool RequestLeave(int userIndex, int days, out string message)
        {
            List<Account> accounts = store.Load();
            Account account = accounts[userIndex];

            if (days < 1)
            {
                message = "Enter at least 1 day.";
                return false;
            }

            if (days > account.Balance)
            {
                message = "Not enough balance. You have " + account.Balance + " day(s).";
                return false;
            }

            account.Balance -= days;
            store.UpdateBalance(account.Username, account.Balance);
            message = "Approved. Remaining balance: " + account.Balance;
            return true;
        }

        // ---- new methods used by the Windows Forms screens ----
        // Each account has its own saved leave requests.
        public List<LeaveRequest> LoadRequests(string username)
        {
            return leaveStore.Load(username);
        }

        public void SaveRequests(string username, List<LeaveRequest> requests)
        {
            leaveStore.Save(username, requests);
        }

        public int GetAllowance()
        {
            return yearlyAllowance;
        }

        public string[] GetLeaveTypes()
        {
            return new string[] { "Vacation", "Sick", "Unpaid", "Half Day", "Other" };
        }

        // Allowance minus all days already filed
        public int GetRemaining(List<LeaveRequest> requests)
        {
            return yearlyAllowance - requests.Sum(r => r.Days);
        }

        // Days the user may still file. When editing, the request's own days are given back.
        public int GetAvailableDays(List<LeaveRequest> requests, LeaveRequest? editing)
        {
            int remaining = GetRemaining(requests);
            if (editing != null) remaining += editing.Days;
            return remaining;
        }

        // True if this employee already has a leave on any of these dates
        public bool Overlaps(List<LeaveRequest> requests, int employeeId, DateTime start, DateTime end, LeaveRequest? editing)
        {
            return requests.Any(r => r != editing && r.EmployeeId == employeeId &&
                r.StartDate.Date <= end.Date && r.EndDate.Date >= start.Date);
        }

        // Highest existing ID + 1 (or 1 if the list is empty)
        public int GetNextId(List<LeaveRequest> requests)
        {
            return requests.Count > 0 ? requests.Max(r => r.Id) + 1 : 1;
        }
    }
}
