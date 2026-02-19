
namespace Login
{
    partial class FormManagerDashBoard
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.txtSellsRecord = new System.Windows.Forms.Label();
            this.txtMovieTicket = new System.Windows.Forms.Label();
            this.txtManageEmployee = new System.Windows.Forms.Label();
            this.txtProfile = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkRed;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(263, 591);
            this.panel1.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnLogOut);
            this.panel3.Controls.Add(this.txtSellsRecord);
            this.panel3.Controls.Add(this.txtMovieTicket);
            this.panel3.Controls.Add(this.txtManageEmployee);
            this.panel3.Controls.Add(this.txtProfile);
            this.panel3.Location = new System.Drawing.Point(5, 2);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(256, 587);
            this.panel3.TabIndex = 5;
            // 
            // btnLogOut
            // 
            this.btnLogOut.BackColor = System.Drawing.Color.Maroon;
            this.btnLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnLogOut.Location = new System.Drawing.Point(59, 463);
            this.btnLogOut.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(100, 47);
            this.btnLogOut.TabIndex = 1;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // txtSellsRecord
            // 
            this.txtSellsRecord.AutoSize = true;
            this.txtSellsRecord.BackColor = System.Drawing.Color.DarkRed;
            this.txtSellsRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSellsRecord.Location = new System.Drawing.Point(55, 336);
            this.txtSellsRecord.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txtSellsRecord.Name = "txtSellsRecord";
            this.txtSellsRecord.Size = new System.Drawing.Size(117, 20);
            this.txtSellsRecord.TabIndex = 0;
            this.txtSellsRecord.Text = "Sells Record";
            this.txtSellsRecord.Click += new System.EventHandler(this.txtSellsRecord_Click);
            // 
            // txtMovieTicket
            // 
            this.txtMovieTicket.AutoSize = true;
            this.txtMovieTicket.BackColor = System.Drawing.Color.DarkRed;
            this.txtMovieTicket.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMovieTicket.Location = new System.Drawing.Point(51, 244);
            this.txtMovieTicket.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txtMovieTicket.Name = "txtMovieTicket";
            this.txtMovieTicket.Size = new System.Drawing.Size(115, 20);
            this.txtMovieTicket.TabIndex = 0;
            this.txtMovieTicket.Text = "Movie Ticket";
            this.txtMovieTicket.Click += new System.EventHandler(this.txtMovieTicket_Click);
            // 
            // txtManageEmployee
            // 
            this.txtManageEmployee.AutoSize = true;
            this.txtManageEmployee.BackColor = System.Drawing.Color.DarkRed;
            this.txtManageEmployee.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtManageEmployee.Location = new System.Drawing.Point(51, 146);
            this.txtManageEmployee.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txtManageEmployee.Name = "txtManageEmployee";
            this.txtManageEmployee.Size = new System.Drawing.Size(161, 20);
            this.txtManageEmployee.TabIndex = 0;
            this.txtManageEmployee.Text = "Manage Employee";
            this.txtManageEmployee.Click += new System.EventHandler(this.txtManageEmployee_Click);
            // 
            // txtProfile
            // 
            this.txtProfile.AutoSize = true;
            this.txtProfile.BackColor = System.Drawing.Color.DarkRed;
            this.txtProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfile.Location = new System.Drawing.Point(47, 69);
            this.txtProfile.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txtProfile.Name = "txtProfile";
            this.txtProfile.Size = new System.Drawing.Size(64, 20);
            this.txtProfile.TabIndex = 0;
            this.txtProfile.Text = "Profile";
            this.txtProfile.Click += new System.EventHandler(this.txtProfile_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.MistyRose;
            this.panel2.Location = new System.Drawing.Point(261, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(731, 591);
            this.panel2.TabIndex = 2;
            // 
            // FormManagerDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(988, 586);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormManagerDashBoard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManagerDashBoard";
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label txtSellsRecord;
        private System.Windows.Forms.Label txtMovieTicket;
        private System.Windows.Forms.Label txtManageEmployee;
        private System.Windows.Forms.Label txtProfile;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnLogOut;
    }
}