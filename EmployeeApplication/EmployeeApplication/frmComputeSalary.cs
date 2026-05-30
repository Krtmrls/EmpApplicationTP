using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Check First Name
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please put the first name.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return;
            }

            // Check Last Name
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please put the last name.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return;
            }

            // Check Department
            if (string.IsNullOrWhiteSpace(txtDepartment.Text))
            {
                MessageBox.Show("Please put the department.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDepartment.Focus();
                return;
            }

            // Check Job Title
            if (string.IsNullOrWhiteSpace(txtJobTitle.Text))
            {
                MessageBox.Show("Please put the job title.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtJobTitle.Focus();
                return;
            }

            // Check Rate per Hour
            if (string.IsNullOrWhiteSpace(txtRatePerHour.Text))
            {
                MessageBox.Show("Please enter the rate per hour.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRatePerHour.Focus();
                return;
            }

            // Check Hours Worked
            if (string.IsNullOrWhiteSpace(txtHoursWorked.Text))
            {
                MessageBox.Show("Please enter the total hours worked.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoursWorked.Focus();
                return;
            }

            // Validate numeric Rate per Hour
            if (!double.TryParse(txtRatePerHour.Text, out double rate))
            {
                MessageBox.Show("Invalid Rate per Hour.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRatePerHour.Focus();
                return;
            }

            // Validate numeric Hours Worked
            if (!double.TryParse(txtHoursWorked.Text, out double hours))
            {
                MessageBox.Show("Invalid Hours Worked.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoursWorked.Focus();
                return;
            }

            // Check positive values
            if (rate <= 0 || hours <= 0)
            {
                MessageBox.Show("Rate per hour and hours worked must be greater than zero.",
                    "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Combine first and last name
            string fullName = txtFirstName.Text + " " + txtLastName.Text;

            // Create employee object
            PartTimeEmployee emp = new PartTimeEmployee
            {
                Name = fullName,
                RatePerHour = rate,
                HoursWorked = hours
            };

            // Compute salary
            double salary = emp.ComputeSalary();

            // Display results
            txtSalary.Text = salary.ToString("F2");

            // Show First Name and Last Name in Labels
            lblFirstName.Text = " " + txtFirstName.Text;
            lblLastName.Text = " " + txtLastName.Text;

        }


    }
}









