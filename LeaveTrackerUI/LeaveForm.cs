using LeaveTrackerBusinessLogic;
using LeaveTrackerData;

namespace LeaveTrackerUI
{
    public partial class LeaveForm : Form
    {
        private readonly LeaveRequest request;
        private readonly int availableDays;

        // existing == null means "Add". Otherwise it means "Edit".
        public LeaveForm(int available, LeaveRequest? existing = null)
        {
            InitializeComponent();

            availableDays = available;
            lblAvailable.Text = $"Available: {availableDays} day(s)";

            LeaveLogic logic = new LeaveLogic();
            cboType.Items.AddRange(logic.GetLeaveTypes());
            cboType.SelectedIndex = 0;

            if (existing == null)
            {
                request = new LeaveRequest();
                this.Text = "Add Leave Request";
            }
            else
            {
                request = existing;
                this.Text = "Edit Leave Request";
                dtpStart.Value = existing.StartDate;
                nudDays.Value = existing.Days;
                cboType.SelectedItem = existing.LeaveType;
                txtReason.Text = existing.Reason;
            }
        }

        // The main form calls this to get the result
        public LeaveRequest GetRequest() => request;

        private bool ValidateInputs()
        {
            bool isValid = true;
            errProvider.Clear();   // remove old error icons

            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                errProvider.SetError(txtReason, "Reason is required.");
                isValid = false;
            }

            if ((int)nudDays.Value > availableDays)
            {
                errProvider.SetError(nudDays, $"You only have {availableDays} day(s) available.");
                isValid = false;
            }

            return isValid;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            request.StartDate = dtpStart.Value.Date;
            request.Days = (int)nudDays.Value;
            request.LeaveType = cboType.Text;
            request.Reason = txtReason.Text.Trim();

            this.DialogResult = DialogResult.OK;   // closes this form and returns OK
        }
    }
}
