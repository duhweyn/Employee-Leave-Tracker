using System.ComponentModel;
using System.Text.Json.Serialization;

namespace LeaveTrackerData
{
    public class LeaveRequest
    {
        public int Id { get; set; }

        [Browsable(false)]
        public int EmployeeId { get; set; }

        // Filled in for display only; the employee file holds the real name.
        [DisplayName("Employee"), JsonIgnore]
        public string EmployeeName { get; set; } = "";

        // A half day counts as 0.5
        [Browsable(false), JsonIgnore]
        public double Units => LeaveType == "Half Day" ? 0.5 : Days;

        [DisplayName("Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        // Computed property: no setter, always based on StartDate and Days
        [DisplayName("End Date")]
        public DateTime EndDate => StartDate.AddDays(Days - 1);

        public int Days { get; set; }

        [DisplayName("Leave Type")]
        public string LeaveType { get; set; } = "";

        public string Reason { get; set; } = "";
    }
}
