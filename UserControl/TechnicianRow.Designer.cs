namespace Garage_Door_Services
{
    partial class TechnicianRow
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            lblTechnician = new Label();
            lblLocation = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblExchange = new Label();
            lblStatus = new Label();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.75F));
            tableLayoutPanel1.Controls.Add(lblStatus, 5, 0);
            tableLayoutPanel1.Controls.Add(lblExchange, 4, 0);
            tableLayoutPanel1.Controls.Add(lblEmail, 3, 0);
            tableLayoutPanel1.Controls.Add(lblPhone, 2, 0);
            tableLayoutPanel1.Controls.Add(lblLocation, 1, 0);
            tableLayoutPanel1.Controls.Add(lblTechnician, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1000, 45);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblTechnician
            // 
            lblTechnician.AutoSize = true;
            lblTechnician.Dock = DockStyle.Fill;
            lblTechnician.Location = new Point(3, 0);
            lblTechnician.Name = "lblTechnician";
            lblTechnician.Size = new Size(219, 45);
            lblTechnician.TabIndex = 0;
            lblTechnician.Text = "Technician";
            lblTechnician.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Dock = DockStyle.Fill;
            lblLocation.Location = new Point(228, 0);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(144, 45);
            lblLocation.TabIndex = 1;
            lblLocation.Text = "Location";
            lblLocation.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Dock = DockStyle.Fill;
            lblPhone.Location = new Point(378, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(156, 45);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Phone";
            lblPhone.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Location = new Point(540, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(269, 45);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblExchange
            // 
            lblExchange.AutoSize = true;
            lblExchange.Dock = DockStyle.Fill;
            lblExchange.Location = new Point(815, 0);
            lblExchange.Name = "lblExchange";
            lblExchange.Size = new Size(94, 45);
            lblExchange.TabIndex = 4;
            lblExchange.Text = "Exchange";
            lblExchange.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Location = new Point(915, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(82, 45);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TechnicianRow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "TechnicianRow";
            Size = new Size(1000, 45);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label lblStatus;
        private Label lblExchange;
        private Label lblEmail;
        private Label lblPhone;
        private Label lblLocation;
        private Label lblTechnician;
    }
}
