using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PeopleDesk
{
    public class LeaveForm : Form
    {
        private readonly ComboBox cmbEmployee = new ComboBox();
        private readonly ComboBox cmbType = new ComboBox();
        private readonly DateTimePicker dtStart = new DateTimePicker();
        private readonly NumericUpDown numDays = new NumericUpDown();
        private readonly Button btnSubmit = new Button();
        private readonly Button btnApprove = new Button();
        private readonly DataGridView gridRequests = new DataGridView();
        private readonly Label lblStatus = new Label();

        public LeaveForm()
        {
            BuildScreen();
            Load += LeaveForm_Load;
            btnSubmit.Click += btnSubmit_Click;
            btnApprove.Click += btnApprove_Click;
        }

        private void LeaveForm_Load(object sender, EventArgs e)
        {
            try
            {
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "EmployeeId";
                cmbEmployee.DataSource = Db.Query("usp_Employee_List");
                LoadRequests();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedValue == null)
            {
                lblStatus.Text = "Choose an employee.";
                return;
            }
            try
            {
                DataTable balance = Db.Query("usp_Leave_CheckBalance",
                    "@EmployeeId", cmbEmployee.SelectedValue);
                decimal remaining = Convert.ToDecimal(balance.Rows[0]["RemainingDays"]);

                if (numDays.Value > remaining)
                {
                    lblStatus.Text = "Only " + remaining.ToString("0.#") + " days are left.";
                    return;
                }

                DataTable result = Db.Query("usp_Leave_Submit",
                    "@EmployeeId", cmbEmployee.SelectedValue,
                    "@LeaveType", cmbType.Text,
                    "@StartDate", dtStart.Value.Date,
                    "@Days", numDays.Value);
                LoadRequests();
                lblStatus.Text = "Request " + result.Rows[0]["RequestId"] + " was submitted.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "The request was not submitted.";
                ShowError(ex);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (gridRequests.CurrentCell == null)
            {
                lblStatus.Text = "Choose a request from the list.";
                return;
            }
            try
            {
                object requestId = gridRequests.CurrentCell.Value;
                Db.Query("usp_Leave_Approve", "@RequestId", requestId);
                LoadRequests();
                lblStatus.Text = "Request " + requestId + " was approved.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "The request was not approved.";
                ShowError(ex);
            }
        }

        private void LoadRequests()
        {
            gridRequests.DataSource = Db.Query("usp_Leave_List");
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(this, "Something went wrong." + Environment.NewLine + Environment.NewLine + ex.Message,
                "People Desk - Leave requests", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void BuildScreen()
        {
            Color dark = Color.FromArgb(24, 58, 55);
            Color line = Color.FromArgb(221, 226, 224);

            Text = "People Desk - Leave requests";
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(960, 600);
            MinimumSize = new Size(900, 520);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            var header = new Panel { BackColor = dark, Dock = DockStyle.Top, Height = 64 };
            header.Controls.Add(new Label
            {
                Text = "Leave requests",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            });
            Controls.Add(header);

            Place(new Label { Text = "Employee" }, 24, 82, 220, 22);
            Place(cmbEmployee, 24, 106, 220, 28);
            Place(new Label { Text = "Leave type" }, 260, 82, 130, 22);
            Place(cmbType, 260, 106, 130, 28);
            Place(new Label { Text = "Start date" }, 406, 82, 150, 22);
            Place(dtStart, 406, 106, 150, 28);
            Place(new Label { Text = "Days" }, 572, 82, 70, 22);
            Place(numDays, 572, 106, 70, 28);
            Place(btnSubmit, 662, 101, 130, 36);
            Place(btnApprove, 802, 101, 134, 36);
            Place(lblStatus, 24, 150, 912, 24);
            Place(gridRequests, 24, 180, 912, 396);

            cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.AddRange(new object[] { "Annual", "Emergency" });
            cmbType.SelectedIndex = 0;
            dtStart.Format = DateTimePickerFormat.Short;
            dtStart.Value = DateTime.Today.AddDays(7);
            numDays.Minimum = 1;
            numDays.Maximum = 30;

            btnSubmit.Text = "Submit";
            btnApprove.Text = "Approve";
            Flat(btnSubmit, dark, Color.White, dark);
            Flat(btnApprove, Color.White, dark, dark);

            gridRequests.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridRequests.ReadOnly = true;
            gridRequests.AllowUserToAddRows = false;
            gridRequests.AllowUserToResizeRows = false;
            gridRequests.RowHeadersVisible = false;
            gridRequests.MultiSelect = false;
            gridRequests.BackgroundColor = Color.White;
            gridRequests.BorderStyle = BorderStyle.FixedSingle;
            gridRequests.GridColor = line;
            gridRequests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridRequests.EnableHeadersVisualStyles = false;
            gridRequests.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            gridRequests.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 245, 244);
            gridRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridRequests.ColumnHeadersHeight = 36;
            gridRequests.RowTemplate.Height = 32;
            gridRequests.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 226, 221);
            gridRequests.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private static void Flat(Button button, Color back, Color text, Color border)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = back;
            button.ForeColor = text;
            button.FlatAppearance.BorderColor = border;
        }

        private void Place(Control control, int x, int y, int width, int height)
        {
            control.SetBounds(x, y, width, height);
            Controls.Add(control);
        }
    }
}
