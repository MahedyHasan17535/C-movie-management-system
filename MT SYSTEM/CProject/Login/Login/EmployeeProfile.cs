using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class EmployeeProfile : Form
    {
        private EmployeeDashBoard ed { get; set; }
        private DataAccess Da { get; set; }
        private string userId { get; set; }
        private FormLogin log {  get; set; }
        public EmployeeProfile()
        {
            InitializeComponent();
            this.ed = ed;
            this.Da = new DataAccess();
            this.UserData();
        }
        public EmployeeProfile(string userId, EmployeeDashBoard ed)
        {
            InitializeComponent();
            this.ed = ed;
            this.userId = userId;
            this.Da = new DataAccess();
            if (!string.IsNullOrEmpty(this.userId))
            {
                this.UserData();
            }
            else
            {
                MessageBox.Show("Error: No valid user ID found.");
            }


        }
        private void UserData()
        {

            try
            {
                string query = "SELECT * FROM InfoTable WHERE UserId = '" + this.userId + "'";

                var dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    DataRow row = dt.Rows[0];
                    this.txtUserId.Text = row["UserId"].ToString();
                    this.txtUserName.Text = row["UserName"].ToString();
                    this.txtPassword.Text = row["Password"].ToString();
                    this.txtPhoneNumber.Text = row["PhoneNumber"].ToString();
                    this.txtEmail.Text = row["Email"].ToString();
                    this.dtpDate.Value = DateTime.Parse(row["DateOfBirth"].ToString());
                }
                else
                {
                    MessageBox.Show("No user data found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading user data: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the empty fields");
                    return;
                }
                string query = "select * from InfoTable where UserId Like 'E-%'";
                DataTable dt = this.Da.ExecuteQueryTable(query);
                string sql = @"Update InfoTable
                     set Password = '" + this.txtPassword.Text + @"',
                     UserName = '" + this.txtUserName.Text + @"',
                     Email = '" + this.txtEmail.Text + @"',
                     PhoneNumber='" + this.txtPhoneNumber.Text + @"',
                     DateofBirth = '" + this.dtpDate.Value.ToString("yyyy-MM-dd") + @"'
                     where UserId = '" + this.txtUserId.Text + @"';";
                int count = this.Da.ExecuteDMLQuery(sql);
                if (count == 1)
                {
                    MessageBox.Show("Data has been updated");
                }
                else
                {
                    MessageBox.Show("Data Hasn't Updated");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }

        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtUserId.Text) || string.IsNullOrEmpty(this.txtUserName.Text) ||
                string.IsNullOrEmpty(this.txtPassword.Text) || string.IsNullOrEmpty(this.txtPhoneNumber.Text) ||
                string.IsNullOrEmpty(this.txtEmail.Text) || string.IsNullOrEmpty(this.dtpDate.Text))

                return false;
            else
            { return true; }


        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            EmployeeDashBoard ed = new EmployeeDashBoard(this.userId,this.log);
            ed.Visible = true;
            this.Visible = false;
        }

        private void txtProfile_Click(object sender, EventArgs e)
        {
            this.Visible = true;
        }

        private void txtSells_Click(object sender, EventArgs e)
        {
            FormSell fs = new FormSell(this.userId,this.ed);
            fs.Visible = true;
            this.Visible = false;
        }

        private void txtMovieTicket_Click(object sender, EventArgs e)
        {
            FormEmployeeMovieTicket femt = new FormEmployeeMovieTicket(this.userId, this.ed);
            femt.Visible = true;
            this.Visible = false;
        }
    }
}

