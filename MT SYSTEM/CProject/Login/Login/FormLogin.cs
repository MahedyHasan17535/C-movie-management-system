using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Net.NetworkInformation;
using System.Security.Policy;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Login
{
    public partial class FormLogin : Form
    {
        private DataAccess Da { get; set; }
        public FormLogin()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private void txtUserId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtUserId.Clear();
            txtPassword.Clear();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(this.txtUserId.Text) || String.IsNullOrEmpty(this.txtPassword.Text))
                {
                    MessageBox.Show("Please fill User Id and Password to continue");
                    return;
                }

                string sql = "select * from InfoTable where UserId = '" + this.txtUserId.Text + "' and Password = '" + this.txtPassword.Text + "';";
                var ds = Da.ExecuteQueryTable(sql);

                if (ds.Rows.Count == 1)
                {
                    
                    var userId = ds.Rows[0][0].ToString();
                    MessageBox.Show("Welcome! You have successfully logged in.", "Login Successful");
                    this.Hide();
                    if (ds.Rows[0][5].ToString().Equals("Manager"))
                        new FormManagerDashBoard(userId, this).Show();
                    else if (ds.Rows[0][5].ToString().Equals("Employee"))
                        new EmployeeDashBoard(userId, this).Show();

                }
                else
                {
                    MessageBox.Show("Invalid ID or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured:" + exc.Message);
            }
        }

    }
}
            




