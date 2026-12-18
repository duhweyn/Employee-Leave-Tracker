namespace LeaveTrackerData
{
    // What the JSON export file holds: the employees and their leave requests.
    public class LeaveTrackerBackup
    {
        public List<Employee> Employees { get; set; } = new List<Employee>();
        public List<LeaveRequest> Requests { get; set; } = new List<LeaveRequest>();
    }
}