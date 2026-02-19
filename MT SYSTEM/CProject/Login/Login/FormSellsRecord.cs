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
    public partial class FormSellsRecord : Form
    {
        private DataAccess Da { get; set; }
        private string userId { get; set; }
        private FormLogin log { get; set; }
        private FormManagerDashBoard fmd { get; set; }
        public FormSellsRecord()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGidView();
        }
        public FormSellsRecord(string userId,FormManagerDashBoard fmd)
        {
            InitializeComponent();
            this.userId = userId;
            this.fmd = fmd;
            this.Da = new DataAccess();
            this.PopulateGidView();
        }
        public void PopulateGidView(string sql = "select * from RecordTable;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvSellsRecord.AutoGenerateColumns = false;
            this.dgvSellsRecord.DataSource = ds.Tables[0];

        }
       

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormManagerDashBoard fmdb = new FormManagerDashBoard(this.userId, this.log);
            fmdb.Visible = true;
            this.Visible = false;

        }

        private void txtManageEmployee_Click(object sender, EventArgs e)
        {
            FormManageEmployee fme = new FormManageEmployee(this.userId, this.fmd);
            fme.Visible = true;
            this.Visible = false;
        }

        private void txtMovieTicket_Click(object sender, EventArgs e)
        {
            FormMovieTicket fmt = new FormMovieTicket(this.userId,this.fmd);
            fmt.Visible = true;
            this.Visible = false;
        }

        private void txtSellsRecord_Click(object sender, EventArgs e)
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
