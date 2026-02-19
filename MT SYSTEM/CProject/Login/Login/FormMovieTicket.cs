using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class FormMovieTicket : Form
    {
        private DataAccess Da { get; set; }
        private string userId { get; set; }
        private FormLogin log { get; set; }
        private FormManagerDashBoard fmd { get; set; }
        public FormMovieTicket()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulatedGridView();
            this.AutoIdGenerate();
        }
        public FormMovieTicket(string userId, FormManagerDashBoard fmd)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.userId = userId;
            this.fmd = fmd;
            this.PopulatedGridView();

            this.AutoIdGenerate();
        }
        private void PopulatedGridView(string sql = "Select * from MovieTable")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvMovie.AutoGenerateColumns = false;
            this.dgvMovie.DataSource = ds.Tables[0];
        }
        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            this.PopulatedGridView();
        }

        
        private void CleanAll()
        {
            this.txtId.Clear();
            this.txtMovieTitle.Clear();
            this.txtTicketPrice.Clear();
            this.txtMovieType.Clear();
            this.dtpShowDate.Text = "";
            this.cbShowTime.SelectedIndex = -1;
            this.txtQuantity.Clear();
            this.txtAutoSearch.Clear();
            this.dgvMovie.ClearSelection();
            this.AutoIdGenerate();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            
            this.CleanAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the empty fields");
                    return;
                }

                string query = "SELECT * FROM MovieTable WHERE MovieId = '" + this.txtId.Text + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    string sql = @"UPDATE MovieTable
                   SET Title = '" + this.txtMovieTitle.Text + @"', 
                       Price = " + this.txtTicketPrice.Text + @", 
                       Quantity = " + this.txtQuantity.Text + @", 
                       Date = '" + this.dtpShowDate.Value.ToString("yyyy-MM-dd") + @"', 
                       Type = '" + this.txtMovieType.Text + @"', 
                       Time = '" + this.cbShowTime.Text + @"'
                   WHERE MovieId = '" + this.txtId.Text + "'";

                    int count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show("Data has been updated properly");
                    else
                        MessageBox.Show("Data hasn't been updated properly");
                }
                else
                {
                    string sql = @"INSERT INTO MovieTable (MovieId, Title, Type, Price, Quantity, Date, Time)
                   VALUES ('" + this.txtId.Text + "', '" + this.txtMovieTitle.Text + "', '"
                                    + this.txtMovieType.Text + "', " + this.txtTicketPrice.Text + ", "
                                    + this.txtQuantity.Text + ", '" + this.dtpShowDate.Value.ToString("yyyy-MM-dd")
                                    + "', '" + this.cbShowTime.Text + "')";

                    int count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                    {
                        MessageBox.Show("Data has been added properly.");
                        this.PopulatedGridView();
                        this.CleanAll();
                    }
                    else
                    {
                        MessageBox.Show("Data hasn't been added properly.");
                    }
                }

                this.PopulatedGridView();
                this.CleanAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred, please check: " + exc.Message);
            }
        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtId.Text) || string.IsNullOrEmpty(this.txtMovieType.Text) ||
                string.IsNullOrEmpty(this.txtMovieTitle.Text) || string.IsNullOrEmpty(this.txtQuantity.Text) ||
                string.IsNullOrEmpty(this.cbShowTime.Text) || string.IsNullOrEmpty(this.txtTicketPrice.Text) ||
                string.IsNullOrEmpty(this.dtpShowDate.Text))

                return false;
            else
                return true;
        }


        private void txtAutoSearch_TextChanged(object sender, EventArgs e)
        {
            string sql = "select* from MovieTable where Title like '" + this.txtAutoSearch.Text + "%'; ";
            this.PopulatedGridView(sql);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            

            try
            {
                if (this.dgvMovie.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                var id = this.dgvMovie.CurrentRow.Cells[0].Value.ToString();
                var title = this.dgvMovie.CurrentRow.Cells[1].Value.ToString();

                DialogResult result = MessageBox.Show("Are you sure you want to delete " + title + "?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }
                string query = "SELECT * FROM MovieTable WHERE MovieId = '" + id + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    string sql = @"DELETE FROM MovieTable WHERE MovieId = '" + id + "'";
                    int count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show(title.ToUpper() + " has been removed from the list.");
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

        private void dgvMovie_DoubleClick(object sender, EventArgs e)
        {
            this.txtId.Text = this.dgvMovie.CurrentRow.Cells[0].Value.ToString();
            this.txtMovieTitle.Text = this.dgvMovie.CurrentRow.Cells[1].Value.ToString();
            this.txtTicketPrice.Text = this.dgvMovie.CurrentRow.Cells[2].Value.ToString();
            this.dtpShowDate.Text = this.dgvMovie.CurrentRow.Cells[3].Value.ToString();
            this.cbShowTime.Text = this.dgvMovie.CurrentRow.Cells[4].Value.ToString();
            this.txtMovieType.Text = this.dgvMovie.CurrentRow.Cells[5].Value.ToString();
            this.txtQuantity.Text = this.dgvMovie.CurrentRow.Cells[6].Value.ToString();

        }
        private void AutoIdGenerate()
        {


            string sql = "SELECT MovieId from MovieTable order by MovieId desc;";
            var dt = this.Da.ExecuteQueryTable(sql);
            var oldId = dt.Rows[0][0].ToString();
            string[] temp = oldId.Split('-');
            var num = Convert.ToInt32(temp[1]);
            var newId = "T-" + (++num).ToString("d3");
            this.txtId.Text = newId;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

            FormManagerDashBoard fmdb = new FormManagerDashBoard(this.userId, this.log);
            fmdb.Visible = true;
            this.Visible = false;
        }

        private void txtSellsRecord_Click(object sender, EventArgs e)
        {
            FormSellsRecord fsr = new FormSellsRecord(this.userId, this.fmd);
            fsr.Visible = true;
            this.Visible = false;
        }

        private void txtMovieTicket_Click(object sender, EventArgs e)
        {
            this.Visible = true;
        }

        private void txtManageEmployee_Click(object sender, EventArgs e)
        {
            FormManageEmployee fme = new FormManageEmployee(this.userId,this.fmd);
            fme.Visible = true;
            this.Visible = false;

        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            FormManagerProfile fmp = new FormManagerProfile(this.userId, this.fmd);
            fmp.Visible = true;
            this.Visible = false;
        }
    }
}
