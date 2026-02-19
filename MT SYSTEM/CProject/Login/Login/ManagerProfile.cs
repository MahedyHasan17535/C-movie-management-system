using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Login
{
    public partial class FormManagerProfile : Form
    {
        private FormLogin log {  get; set; }
        private FormManagerDashBoard fmd {  get; set; }
        private DataAccess Da { get; set; }
        private string userId { get; set; }
       public FormManagerProfile()
        {
            InitializeComponent();
           // this.log = log;
            this.fmd = fmd;
            this.Da = new DataAccess();
            this.UserData();
        }
        public FormManagerProfile(string userId, FormManagerDashBoard fmd)
        {
            InitializeComponent();
           this.fmd = fmd;
            this.userId= userId;
         //  this.log = log;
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
                this.userId = userId;
                
               // MessageBox.Show("UserId: " + this.userId);
                string query = "SELECT * FROM InfoTable WHERE UserId = '" + this.userId + "'";
             
                var dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    DataRow row = dt.Rows[0];
                    this.txtUserId.Text = row["UserId"].ToString();
                    this.txtUserName.Text =row["UserName"].ToString();
                    this.txtPassword.Text =row["Password"].ToString();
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
                string query = "select * from InfoTable where UserId Like 'M-%'";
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
            {  return true; }
              
            
          }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormManagerDashBoard fmdb = new FormManagerDashBoard(this.userId, this.log);
            fmdb.Visible = true;
            this.Visible = false;
        }

        private void txtProfile_Click(object sender, EventArgs e)
        {
            this.Visible=true;
        }

        private void txtManageEmployee_Click(object sender, EventArgs e)
        {
            FormManageEmployee fme = new FormManageEmployee(this.userId, this.fmd);
            fme.Visible = true;
            this.Visible = false;
        }

        private void txtMovieTicket_Click(object sender, EventArgs e)
        {
            FormMovieTicket fmt = new FormMovieTicket(this.userId, this.fmd);
            fmt.Visible = true;
            this.Visible = false;
        }

        private void txtSellsRecord_Click(object sender, EventArgs e)
        {
            FormSellsRecord fsr = new FormSellsRecord(this.userId, this.fmd);
            fsr.Visible = true;
            this.Visible = false;
        }
    }
    }

