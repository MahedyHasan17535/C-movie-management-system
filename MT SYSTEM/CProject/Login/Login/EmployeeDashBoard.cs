using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class EmployeeDashBoard : Form
    {

        private FormLogin log {  get; set; } 
        private string userId { get; set; }
        public EmployeeDashBoard()
        {
            InitializeComponent();
        }


        public EmployeeDashBoard(string userId, FormLogin log)
        {
            try
            {
                this.log = log;
                this.userId = userId;
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing form: " + ex.Message);
            }

        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();
            loginForm.Show();
            this.Close();
        }

        private void txtMovieTicket_Click(object sender, EventArgs e)
        {

            this.Visible = false;
            FormEmployeeMovieTicket fmt = new FormEmployeeMovieTicket(this.userId, this);
            fmt.Visible = true;
        }
        private void txtSells_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormSell fs = new FormSell(this.userId,this);
            fs.Visible = true;
        }

        private void txtProfile_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            EmployeeProfile ep = new EmployeeProfile(this.userId, this);
            ep.Visible = true;
        }
    }
}
