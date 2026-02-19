using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class FormManageEmployee : Form
    {
        private DataAccess Da {  get; set; }
        private string userId { get; set; }
        private FormLogin log { get; set; }
        private FormManagerDashBoard fmd { get; set; }
        public FormManageEmployee()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulatedGridView();
            this.AutoIdGenerate();
        }
        public FormManageEmployee(string userId,FormManagerDashBoard fmd)
        {
            InitializeComponent();
            this.userId = userId;
            this.fmd = fmd;
            this.Da = new DataAccess();
            this.PopulatedGridView();
            this.AutoIdGenerate();
        }
        private void PopulatedGridView(string sql = "select * from InfoTable where UserId Like 'E-%'; ")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvEmployee.AutoGenerateColumns = false;
            this.dgvEmployee.DataSource = ds.Tables[0];

        }



        private void txtShowDetails_Click(object sender, EventArgs e)
        {
            this.PopulatedGridView();

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormManagerDashBoard fmdb = new FormManagerDashBoard(this.userId, this.log);
            fmdb.Visible = true;
            this.Visible = false;
        }

        private void dgvEmployee_DoubleClick(object sender, EventArgs e)
        {
            /* this.txtId.Text = this.dgvMovie.CurrentRow.Cells[0].Value.ToString();
             this.txtMovieTitle.Text = this.dgvMovie.CurrentRow.Cells[1].Value.ToString();
             this.txtTicketPrice.Text = this.dgvMovie.CurrentRow.Cells[2].Value.ToString();
             this.dtpShowDate.Text = this.dgvMovie.CurrentRow.Cells[3].Value.ToString();
             this.cbShowTime.Text = this.dgvMovie.CurrentRow.Cells[4].Value.ToString();
             this.txtMovieType.Text = this.dgvMovie.CurrentRow.Cells[5].Value.ToString();
             this.txtQuantity.Text = this.dgvMovie.CurrentRow.Cells[6].Value.ToString();*/
            this.txtUserId.Text = this.dgvEmployee.CurrentRow.Cells["UserId"].Value.ToString();

            this.txtPassword.Text = this.dgvEmployee.CurrentRow.Cells["Password"].Value.ToString();
            this.txtUserName.Text = this.dgvEmployee.CurrentRow.Cells["UserName"].Value.ToString();
            this.txtEmail.Text = this.dgvEmployee.CurrentRow.Cells["Email"].Value.ToString();
            this.txtPhoneNumber.Text = this.dgvEmployee.CurrentRow.Cells["PhoneNumber"].Value.ToString();
            this.cbRole.Text = this.dgvEmployee.CurrentRow.Cells["Role"].Value.ToString();
            this.dtpDatee.Text = this.dgvEmployee.CurrentRow.Cells["DateofBirth"].Value.ToString();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please Fill Up All The Emplty Fields");
                    return;
                }
                // var userId = this.dgvEmployee.CurrentRow.Cells[0].Value.ToString();
                //var name = this.dgvEmployee.CurrentRow.Cells[2].Value.ToString();
                var query = "select * from InfoTable  WHERE UserId ='" + this.txtUserId.Text + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);
                if (dt.Rows.Count == 1)
                {
                    var sql = @"Update InfoTable
                     set Password = '" + this.txtPassword.Text + @"',
                     UserName = '" + this.txtUserName.Text + @"',
                     Email = '" + this.txtEmail.Text + @"',
                     PhoneNumber='" + this.txtPhoneNumber.Text + @"',
                     Role='" + this.cbRole.Text + @"',
                     DateofBirth = '" + this.dtpDatee.Value.ToString("yyyy-MM-dd") + @"'
                     where UserId = '" + this.txtUserId.Text + @"';";
                    int count = this.Da.ExecuteDMLQuery(sql);
                    if (count == 1)
                    {
                        MessageBox.Show("Data Updated");

                    }
                    else
                    {
                        MessageBox.Show("Data Hasn't Updated");
                    }


                }
                else
                {
                    var sql = "insert into InfoTable values('" + this.txtUserId.Text + "','" + this.txtPassword.Text + "','" + this.txtUserName.Text + "','" + this.txtEmail.Text + "','" + this.txtPhoneNumber.Text + "','" + this.cbRole.Text + "','" + this.dtpDatee.Value.ToString("yyyy-MM-dd") + "');";
                    int count = this.Da.ExecuteDMLQuery(sql);
                    if (count == 1)
                    {
                        MessageBox.Show("Data Added");
                    }
                    else
                    {
                        MessageBox.Show("Data Hasn't Added");
                    }

                }
                this.PopulatedGridView();
                this.CleanAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error" + exc.Message);
            }
        }







        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtUserId.Text) || string.IsNullOrEmpty(this.txtUserName.Text) || string.IsNullOrEmpty(this.txtPassword.Text) ||
                string.IsNullOrEmpty(this.txtEmail.Text) || string.IsNullOrEmpty(this.txtPhoneNumber.Text) || string.IsNullOrEmpty(this.cbRole.Text) ||
                string.IsNullOrEmpty(this.dtpDatee.Text))
            { return false; }
            else
            { return true; }
        }



        private void txtAutoSearch_TextChanged(object sender, EventArgs e)
        {

            string sql = "select * from InfoTable where UserName Like '" + this.txtAutoSearch.Text + "%';";
            this.PopulatedGridView(sql);

        }
        private void CleanAll()
        {
            //this.txtUseId.Clear();
            this.txtUserId.Clear();
            this.txtPassword.Clear();
            this.txtUserName.Clear();
            this.txtEmail.Clear();
            this.txtPhoneNumber.Clear();
            // this.cbRole.Clear();
            this.cbRole.SelectedIndex = -1;
            this.dtpDatee.Text = "";
            this.txtAutoSearch.Clear();
            this.dgvEmployee.ClearSelection();
            this.AutoIdGenerate();


        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.CleanAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvEmployee.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var userId = this.dgvEmployee.CurrentRow.Cells[0].Value.ToString();
                var name = this.dgvEmployee.CurrentRow.Cells[2].Value.ToString();

                DialogResult result = MessageBox.Show("Are you sure you want to delete the user " + name + "?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;

                string query = "SELECT * FROM InfoTable WHERE UserId = '" + userId + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    string sql = "DELETE FROM InfoTable WHERE UserId = '" + userId + "'";
                    int count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show(name.ToUpper() + " has been removed from the list.");
                    else
                        MessageBox.Show("Data hasn't been removed properly");
                }
                else
                {
                    MessageBox.Show("No matching record found to delete.");
                }

                this.PopulatedGridView();
                this.CleanAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred, please check: " + exc.Message);
            }
        }

        private void AutoIdGenerate()
        {

            string sql = "SELECT UserId FROM InfoTable WHERE UserId LIKE 'E-%' ORDER BY UserId DESC;";
           // string sql = "SELECT UserId from InfoTable order by UserId desc;";
            var dt = this.Da.ExecuteQueryTable(sql);
            var oldId = dt.Rows[0][0].ToString();
            string[] temp = oldId.Split('-');
            var num = Convert.ToInt32(temp[1]);
            var newId = "E-" + (++num).ToString("d3");
            this.txtUserId.Text = newId;
        }

        private void txtSellsRecord_Click(object sender, EventArgs e)
        {
            FormSellsRecord fsr = new FormSellsRecord(this.userId,this.fmd);
            fsr.Visible = true;
            this.Visible = false;
        }

        private void txtMovieTicket_Click(object sender, EventArgs e)
        {
            FormMovieTicket fmt = new FormMovieTicket(this.userId, this.fmd);
            fmt.Visible = true;
            this.Visible = false;
        }

        private void txtManageEmployee_Click(object sender, EventArgs e)
        {
            this.Visible = true;
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            FormManagerProfile fmp = new FormManagerProfile(this.userId, this.fmd);
            fmp.Visible = true;
            this.Visible = false;
        }
    }
}

    
    

