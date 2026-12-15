namespace Garage_Door_Services
{
    partial class CompanyRow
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
            lblCompany = new Label();
            lblLocation = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblExchange = new Label();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(lblExchange, 4, 0);
            tableLayoutPanel1.Controls.Add(lblEmail, 3, 0);
            tableLayoutPanel1.Controls.Add(lblPhone, 2, 0);
            tableLayoutPanel1.Controls.Add(lblLocation, 1, 0);
            tableLayoutPanel1.Controls.Add(lblCompany, 0, 0);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1000, 40);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblCompany
            // 
            lblCompany.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblCompany.AutoSize = true;
            lblCompany.Location = new Point(91, 0);
            lblCompany.Name = "lblCompany";
            lblCompany.Size = new Size(67, 40);
            lblCompany.TabIndex = 0;
            lblCompany.Text = "Companies";
            lblCompany.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLocation
            // 
            lblLocation.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(323, 0);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(53, 40);
            lblLocation.TabIndex = 1;
            lblLocation.Text = "Location";
            lblLocation.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPhone
            // 
            lblPhone.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(504, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(41, 40);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Phone";
            lblPhone.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(707, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 40);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblExchange
            // 
            lblExchange.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblExchange.AutoSize = true;
            lblExchange.Location = new Point(896, 0);
            lblExchange.Name = "lblExchange";
            lblExchange.Size = new Size(57, 40);
            lblExchange.TabIndex = 4;
            lblExchange.Text = "Exchange";
            lblExchange.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CompanyRow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "CompanyRow";
            Size = new Size(1000, 40);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label lblExchange;
        private Label lblEmail;
        private Label lblPhone;
        private Label lblLocation;
        private Label lblCompany;
    }
}
