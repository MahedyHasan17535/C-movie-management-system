namespace Login
{
    partial class FormSellsRecord
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvSellsRecord = new System.Windows.Forms.DataGridView();
            this.BillId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ShowTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ShowDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GivenAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BackAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EmployeeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SellingDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalBill = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.txtSellsRecord = new System.Windows.Forms.Label();
            this.txtMovieTicket = new System.Windows.Forms.Label();
            this.txtManageEmployee = new System.Windows.Forms.Label();
            this.btnProfile = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSellsRecord)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.MistyRose;
            this.panel2.Controls.Add(this.dgvSellsRecord);
            this.panel2.Location = new System.Drawing.Point(199, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(842, 479);
            this.panel2.TabIndex = 8;
            // 
            // dgvSellsRecord
            // 
            this.dgvSellsRecord.AllowUserToAddRows = false;
            this.dgvSellsRecord.AllowUserToDeleteRows = false;
            this.dgvSellsRecord.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSellsRecord.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.BillId,
            this.CustomerName,
            this.CustomerPhone,
            this.ShowTime,
            this.ShowDate,
            this.GivenAmount,
            this.BackAmount,
            this.EmployeeId,
            this.SellingDate,
            this.TotalBill});
            this.dgvSellsRecord.Location = new System.Drawing.Point(2, 2);
            this.dgvSellsRecord.Margin = new System.Windows.Forms.Padding(2);
            this.dgvSellsRecord.Name = "dgvSellsRecord";
            this.dgvSellsRecord.ReadOnly = true;
            this.dgvSellsRecord.RowHeadersWidth = 51;
            this.dgvSellsRecord.RowTemplate.Height = 24;
            this.dgvSellsRecord.Size = new System.Drawing.Size(840, 484);
            this.dgvSellsRecord.TabIndex = 3;
            // 
            // BillId
            // 
            this.BillId.DataPropertyName = "BillId";
            this.BillId.HeaderText = "Bill ID";
            this.BillId.MinimumWidth = 6;
            this.BillId.Name = "BillId";
            this.BillId.ReadOnly = true;
            this.BillId.Width = 125;
            // 
            // CustomerName
            // 
            this.CustomerName.DataPropertyName = "CustomerName";
            this.CustomerName.HeaderText = "CustomerName";
            this.CustomerName.MinimumWidth = 6;
            this.CustomerName.Name = "CustomerName";
            this.CustomerName.ReadOnly = true;
            this.CustomerName.Width = 125;
            // 
            // CustomerPhone
            // 
            this.CustomerPhone.DataPropertyName = "CustomerPhoneNumber";
            this.CustomerPhone.HeaderText = "Customer Phone";
            this.CustomerPhone.MinimumWidth = 6;
            this.CustomerPhone.Name = "CustomerPhone";
            this.CustomerPhone.ReadOnly = true;
            this.CustomerPhone.Width = 125;
            // 
            // ShowTime
            // 
            this.ShowTime.DataPropertyName = "ShowTime";
            this.ShowTime.HeaderText = "Show Time";
            this.ShowTime.Name = "ShowTime";
            this.ShowTime.ReadOnly = true;
            // 
            // ShowDate
            // 
            this.ShowDate.DataPropertyName = "ShowDate";
            this.ShowDate.HeaderText = "Show Date";
            this.ShowDate.Name = "ShowDate";
            this.ShowDate.ReadOnly = true;
            // 
            // GivenAmount
            // 
            this.GivenAmount.DataPropertyName = "GivenAmount";
            this.GivenAmount.HeaderText = "Given Amount";
            this.GivenAmount.Name = "GivenAmount";
            this.GivenAmount.ReadOnly = true;
            // 
            // BackAmount
            // 
            this.BackAmount.DataPropertyName = "ReturnAmount";
            this.BackAmount.HeaderText = "Back Amount";
            this.BackAmount.Name = "BackAmount";
            this.BackAmount.ReadOnly = true;
            // 
            // EmployeeId
            // 
            this.EmployeeId.DataPropertyName = "EmployeeId";
            this.EmployeeId.HeaderText = "Employee Id";
            this.EmployeeId.MinimumWidth = 6;
            this.EmployeeId.Name = "EmployeeId";
            this.EmployeeId.ReadOnly = true;
            this.EmployeeId.Width = 125;
            // 
            // SellingDate
            // 
            this.SellingDate.DataPropertyName = "SellingDate";
            this.SellingDate.HeaderText = "Selling Date";
            this.SellingDate.MinimumWidth = 6;
            this.SellingDate.Name = "SellingDate";
            this.SellingDate.ReadOnly = true;
            this.SellingDate.Width = 125;
            // 
            // TotalBill
            // 
            this.TotalBill.DataPropertyName = "TotalBill";
            this.TotalBill.HeaderText = "Total Bill";
            this.TotalBill.MinimumWidth = 6;
            this.TotalBill.Name = "TotalBill";
            this.TotalBill.ReadOnly = true;
            this.TotalBill.Width = 125;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkRed;
            this.panel1.Controls.Add(this.btnProfile);
            this.panel1.Controls.Add(this.btnBack);
            this.panel1.Controls.Add(this.txtSellsRecord);
            this.panel1.Controls.Add(this.txtMovieTicket);
            this.panel1.Controls.Add(this.txtManageEmployee);
            this.panel1.Location = new System.Drawing.Point(0, -3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(203, 492);
            this.panel1.TabIndex = 9;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.DarkRed;
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(63, 400);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 30);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // txtSellsRecord
            // 
            this.txtSellsRecord.AutoSize = true;
            this.txtSellsRecord.BackColor = System.Drawing.Color.DarkRed;
            this.txtSellsRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSellsRecord.Location = new System.Drawing.Point(42, 190);
            this.txtSellsRecord.Name = "txtSellsRecord";
            this.txtSellsRecord.Size = new System.Drawing.Size(97, 16);
            this.txtSellsRecord.TabIndex = 3;
            this.txtSellsRecord.Text = "Sells Record";
            this.txtSellsRecord.Click += new System.EventHandler(this.txtSellsRecord_Click);
            // 
            // txtMovieTicket
            // 
            this.txtMovieTicket.AutoSize = true;
            this.txtMovieTicket.BackColor = System.Drawing.Color.DarkRed;
            this.txtMovieTicket.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMovieTicket.Location = new System.Drawing.Point(42, 117);
            this.txtMovieTicket.Name = "txtMovieTicket";
            this.txtMovieTicket.Size = new System.Drawing.Size(96, 16);
            this.txtMovieTicket.TabIndex = 2;
            this.txtMovieTicket.Text = "Movie Ticket";
            this.txtMovieTicket.Click += new System.EventHandler(this.txtMovieTicket_Click);
            // 
            // txtManageEmployee
            // 
            this.txtManageEmployee.AutoSize = true;
            this.txtManageEmployee.BackColor = System.Drawing.Color.DarkRed;
            this.txtManageEmployee.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtManageEmployee.Location = new System.Drawing.Point(23, 54);
            this.txtManageEmployee.Name = "txtManageEmployee";
            this.txtManageEmployee.Size = new System.Drawing.Size(137, 16);
            this.txtManageEmployee.TabIndex = 1;
            this.txtManageEmployee.Text = "Manage Employee";
            this.txtManageEmployee.Click += new System.EventHandler(this.txtManageEmployee_Click);
            // 
            // btnProfile
            // 
            this.btnProfile.AutoSize = true;
            this.btnProfile.BackColor = System.Drawing.Color.DarkRed;
            this.btnProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProfile.Location = new System.Drawing.Point(75, 238);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(52, 16);
            this.btnProfile.TabIndex = 10;
            this.btnProfile.Text = "Profile";
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // FormSellsRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1042, 492);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSellsRecord";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormSellsRecord";
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSellsRecord)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvSellsRecord;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label txtSellsRecord;
        private System.Windows.Forms.Label txtMovieTicket;
        private System.Windows.Forms.Label txtManageEmployee;
        private System.Windows.Forms.DataGridViewTextBoxColumn BillId;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn ShowTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn ShowDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn GivenAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn BackAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmployeeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn SellingDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalBill;
        private System.Windows.Forms.Label btnProfile;
    }
}