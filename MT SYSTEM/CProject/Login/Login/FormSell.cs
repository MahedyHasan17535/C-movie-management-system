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
    public partial class FormSell : Form
    {
        double GrandPrice = 0;
        double priceTotal = 0;
        double Price = 0;
        double Quantity = 0;
        double Back = 0;
        double BackAmount = 0;
        double givenAmount = 0;

        private string userId { get; set; }
        private EmployeeDashBoard ed { get; set; }
        private FormLogin log { get; set; }
        private DataAccess Da { get; set; }
        public FormSell()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGidView();
            this.UserData();
        }
        public FormSell(string userId, EmployeeDashBoard ed)
        {
           
            InitializeComponent();
            this.Da = new DataAccess();
            this.userId = userId;
            this.ed = ed;
            this.PopulateGidView();
            this.UserData();

        }
        public void PopulateGidView(string sql = "select * from MovieTable;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvMovieData.AutoGenerateColumns = false;
            this.dgvMovieData.DataSource = ds.Tables[0];
        }
        private void CalculatePrice(double Quantity, double Price, double givenAmount)
        {
           
            priceTotal = Quantity * Price;
            //BackAmount = givenAmount - priceTotal;
            BackAmount = Math.Round(givenAmount - priceTotal, 2);
        }
        private bool IsValidTOAdd()
        {
            if (String.IsNullOrEmpty(this.txtMovieTitle.Text) || String.IsNullOrEmpty(this.txtTicketPrice.Text) || String.IsNullOrEmpty(this.cbQuantity.Text) || String.IsNullOrEmpty(this.dtpShowDate.Text)
            || String.IsNullOrEmpty(this.txtId.Text) || String.IsNullOrEmpty(this.txtMovieType.Text) || string.IsNullOrEmpty(this.cbQuantity.Text))
                return false;
            else
                return true;
        }



        private void UserData()
        {

            try
            {
                this.userId = userId;

              
                string query = "SELECT * FROM InfoTable WHERE UserId = '" + this.userId + "'";

                var dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    DataRow row = dt.Rows[0];
                    this.txtUserId.Text = row["UserId"].ToString();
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

        private void ClearAll()
        {
            this.txtMovieTitle.Clear();
            this.txtId.Text = "";
            this.txtTicketPrice.Clear();
            this.txtMovieType.Clear();
            this.cbQuantity.SelectedIndex = -1;
            this.dtpShowDate.Text = "";
            this.cbShowTime.SelectedIndex = -1;
            this.txtAmount.Clear();
            this.txtGivenAmount.Clear();
            this.txtBackAmount.Clear();
            this.txtCustomerName.Clear();
            this.txtCustomerPhone.Clear();
        }
        private bool IsValid()
        {
            if (String.IsNullOrEmpty(this.txtCustomerName.Text) || String.IsNullOrEmpty(this.txtCustomerPhone.Text))
                return false;
            else
                return true;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidTOAdd())
                {
                    MessageBox.Show("Please fill all the information");
                    return;
                }
               
                string showTime = this.cbShowTime.Text;
                string showDate = dtpShowDate.Value.ToString("yyyy-MM-dd");
                string movieId = this.dgvMovieData.CurrentRow.Cells[1].Value.ToString();

                string checkQuery = "SELECT * FROM MovieTable WHERE MovieId = '" + movieId + "'AND Time = '" + showTime + "'AND Date ='"+showDate+"';";
                var ds = this.Da.ExecuteQuery(checkQuery);
                int availableShowCount = ds.Tables[0].Rows.Count;
                if (availableShowCount == 0)
                {
                    MessageBox.Show("The selected movie is not available ");
                    return;
                }

                int tableQuantity = Convert.ToInt32(this.dgvMovieData.CurrentRow.Cells[3].Value.ToString());
                Quantity = Convert.ToDouble(this.cbQuantity.Text);
                if (tableQuantity <= 0)
                {
                    MessageBox.Show("Movie is  not available");
                    return;
                }
                if (Quantity > tableQuantity)
                {
                    MessageBox.Show("Sorry, seats are not available in the requested quantity.");
                    return;
                }
                var qt = this.cbQuantity.Text;
                Quantity = Convert.ToDouble(qt);
                var pp = this.txtTicketPrice.Text;
                Price = Convert.ToDouble(pp);
                var givenamount = this.txtGivenAmount.Text;
                givenAmount = Convert.ToDouble(givenamount);

                this.CalculatePrice(Quantity, Price, givenAmount);

                string id = this.dgvMovieData.CurrentRow.Cells[1].Value.ToString();
                GrandPrice += priceTotal;
                Back += BackAmount;
                txtAmount.Text = GrandPrice.ToString();
                txtBackAmount.Text = Back.ToString();
                double finalQuantity = tableQuantity - Quantity;
                var update = "update MovieTable set quantity = " + finalQuantity + " where MovieId = '" + id + "';";
                this.Da.ExecuteDMLQuery(update);
                this.PopulateGidView();


                if (!this.IsValid())
                {
                    MessageBox.Show("Please Fill Customer Information");
                    return;
                }
                string sellingDate = DateTime.Now.ToString("yyyy-MM-dd");
                var query = "INSERT INTO RecordTable (CustomerName, CustomerPhoneNumber, EmployeeId,SellingDate,ShowTime, ShowDate, TotalBill,GivenAmount,ReturnAmount) " +
            "VALUES ('" + this.txtCustomerName.Text + "', '" + this.txtCustomerPhone.Text + "', '" + userId + "','" + sellingDate + "','" + this.cbShowTime.Text + "' ,'" + showDate + "', '" + this.txtAmount.Text + "','" + this.txtGivenAmount.Text + "','" + this.txtBackAmount.Text + "');";

                var count = this.Da.ExecuteDMLQuery(query);


                if (count == 1)
                {
                    MessageBox.Show("Order Completed\nTotal Amount :" + this.txtAmount.Text + "\n Customer Name: " + this.txtCustomerName.Text + " \nCustomer Phone Number: " + this.txtCustomerPhone.Text + " ");
                    GrandPrice = 0;
                    
                    this.txtAmount.Text = "0";
                    this.txtBackAmount.Text = "0";
                    this.txtGivenAmount.Text = "0";

                    this.txtCustomerPhone.Clear();
                    this.txtCustomerName.Clear();

                }
                this.PopulateGidView();

               
            
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error has occured:\n" + ex.Message);
            }
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {

            this.ClearAll();

        }

        private void dgvMovieData_DoubleClick(object sender, EventArgs e)
        {
            this.txtMovieTitle.Text = this.dgvMovieData.CurrentRow.Cells[0].Value.ToString();
            this.txtId.Text = this.dgvMovieData.CurrentRow.Cells[1].Value.ToString();
            this.txtTicketPrice.Text = this.dgvMovieData.CurrentRow.Cells[2].Value.ToString();
            this.dtpShowDate.Text = this.dgvMovieData.CurrentRow.Cells[6].Value.ToString();
            this.cbShowTime.Text = this.dgvMovieData.CurrentRow.Cells[5].Value.ToString();
            this.txtMovieType.Text = this.dgvMovieData.CurrentRow.Cells[4].Value.ToString();
            this.cbQuantity.Text = this.dgvMovieData.CurrentRow.Cells[3].Value.ToString();

        }

        private void txtSell_Click(object sender, EventArgs e)
        {
            this.Visible = true;
        }

        private void txtProfile_Click(object sender, EventArgs e)
        {
            EmployeeProfile ep = new EmployeeProfile(this.userId, this.ed);
            ep.Visible = true;
            this.Visible = false;
        }

        private void txtMovieTicket_Click(object sender, EventArgs e)
        {
            FormEmployeeMovieTicket femt = new FormEmployeeMovieTicket(this.userId, this.ed);
            femt.Visible = true;
            this.Visible = false;
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            EmployeeDashBoard ed = new EmployeeDashBoard(this.userId, this.log);
            ed.Visible = true;
            this.Visible = false;
        }

        private void txtBackAmount_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }

