namespace Login
{
    partial class EmployeeDashBoard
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
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.txtMovieTicket = new System.Windows.Forms.Label();
            this.txtSells = new System.Windows.Forms.Label();
            this.txtProfile = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DarkRed;
            this.panel3.Controls.Add(this.btnLogOut);
            this.panel3.Controls.Add(this.txtMovieTicket);
            this.panel3.Controls.Add(this.txtSells);
            this.panel3.Controls.Add(this.txtProfile);
            this.panel3.Location = new System.Drawing.Point(2, 5);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(192, 477);
            this.panel3.TabIndex = 6;
            // 
            // btnLogOut
            // 
            this.btnLogOut.BackColor = System.Drawing.Color.Maroon;
            this.btnLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnLogOut.Location = new System.Drawing.Point(44, 376);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(75, 38);
            this.btnLogOut.TabIndex = 1;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // txtMovieTicket
            // 
            this.txtMovieTicket.AutoSize = true;
            this.txtMovieTicket.BackColor = System.Drawing.Color.DarkRed;
            this.txtMovieTicket.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMovieTicket.Location = new System.Drawing.Point(38, 198);
            this.txtMovieTicket.Name = "txtMovieTicket";
            this.txtMovieTicket.Size = new System.Drawing.Size(96, 16);
            this.txtMovieTicket.TabIndex = 0;
            this.txtMovieTicket.Text = "Movie Ticket";
            this.txtMovieTicket.Click += new System.EventHandler(this.txtMovieTicket_Click);
            // 
            // txtSells
            // 
            this.txtSells.AutoSize = true;
            this.txtSells.BackColor = System.Drawing.Color.DarkRed;
            this.txtSells.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSells.Location = new System.Drawing.Point(38, 119);
            this.txtSells.Name = "txtSells";
            this.txtSells.Size = new System.Drawing.Size(34, 16);
            this.txtSells.TabIndex = 0;
            this.txtSells.Text = "Sell";
            this.txtSells.Click += new System.EventHandler(this.txtSells_Click);
            // 
            // txtProfile
            // 
            this.txtProfile.AutoSize = true;
            this.txtProfile.BackColor = System.Drawing.Color.DarkRed;
            this.txtProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfile.Location = new System.Drawing.Point(35, 56);
            this.txtProfile.Name = "txtProfile";
            this.txtProfile.Size = new System.Drawing.Size(52, 16);
            this.txtProfile.TabIndex = 0;
            this.txtProfile.Text = "Profile";
            this.txtProfile.Click += new System.EventHandler(this.txtProfile_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.MistyRose;
            this.panel2.Location = new System.Drawing.Point(200, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(548, 477);
            this.panel2.TabIndex = 7;
            // 
            // EmployeeDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(749, 492);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EmployeeDashBoard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EmployeeDashBoard";
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Label txtMovieTicket;
        private System.Windows.Forms.Label txtSells;
        private System.Windows.Forms.Label txtProfile;
        private System.Windows.Forms.Panel panel2;
    }
}