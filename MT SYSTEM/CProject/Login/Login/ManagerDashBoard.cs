using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Login
{
    public partial class FormManagerDashBoard : Form
    {
      
        private FormLogin log {  get; set; } 
        private string userId { get; set; }

        public FormManagerDashBoard(string userId, FormLogin log)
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
        
        public FormManagerDashBoard()
        {
            try
            {

                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing form: " + ex.Message);
            }
        }


        private void txtProfile_Click(object sender, EventArgs e)
        {
           
            this.Visible = false;
            FormManagerProfile fmp = new FormManagerProfile(this.userId, this);
            fmp.Visible = true;
         
        }

        private void txtMovieTicket_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormMovieTicket fmt = new FormMovieTicket(this.userId, this);
            fmt.Visible = true;
        }

       

        private void txtManageEmployee_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormManageEmployee fme = new FormManageEmployee(this.userId, this);
            fme.Visible=true;
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();
            loginForm.Show();
            this.Close();
        }

        private void txtSellsRecord_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormSellsRecord fsr = new FormSellsRecord(this.userId, this);
            fsr.Visible = true;
        }



        
    }
}

