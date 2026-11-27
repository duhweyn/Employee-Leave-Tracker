using System.ComponentModel;

namespace LeaveTrackerData
{
    public class LeaveRequest
    {
        public int Id { get; set; }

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
