using System.ComponentModel;

namespace LeaveTrackerData
{
    public class Employee
    {
        [Browsable(false)]
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        [DisplayName("Joining Date")]
        public DateTime JoinDate { get; set; } = DateTime.Today;
    }
}
