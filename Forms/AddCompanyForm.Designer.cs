namespace Garage_Door_Services
{
    partial class AddCompanyForm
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
            lblComapnyName = new Label();
            lblLocation = new Label();
            txtLocation = new TextBox();
            lblPhone = new Label();
            lblEmail = new Label();
            lblExchange = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            txtCompanyName = new TextBox();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // lblComapnyName
            // 
            lblComapnyName.AutoSize = true;
            lblComapnyName.Location = new Point(30, 33);
            lblComapnyName.Name = "lblComapnyName";
            lblComapnyName.Size = new Size(94, 15);
            lblComapnyName.TabIndex = 2;
            lblComapnyName.Text = "Company Name";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(30, 83);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(53, 15);
            lblLocation.TabIndex = 4;
            lblLocation.Text = "Location";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(140, 80);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(220, 23);
            txtLocation.TabIndex = 5;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(30, 133);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(41, 15);
            lblPhone.TabIndex = 6;
            lblPhone.Text = "Phone";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(30, 183);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email";
            // 
            // lblExchange
            // 
            lblExchange.AutoSize = true;
            lblExchange.Location = new Point(30, 233);
            lblExchange.Name = "lblExchange";
            lblExchange.Size = new Size(57, 15);
            lblExchange.TabIndex = 8;
            lblExchange.Text = "Exchange";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(140, 180);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(220, 23);
            textBox2.TabIndex = 10;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(140, 130);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(220, 23);
            textBox3.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(63, 106, 174);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(236, 306);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 14;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(317, 306);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // txtCompanyName
            // 
            txtCompanyName.Location = new Point(140, 30);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(220, 23);
            txtCompanyName.TabIndex = 16;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(140, 230);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(220, 23);
            textBox1.TabIndex = 17;
            // 
            // AddCompanyForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(213, 207, 199);
            ClientSize = new Size(404, 341);
            Controls.Add(textBox1);
            Controls.Add(txtCompanyName);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(lblExchange);
            Controls.Add(lblEmail);
            Controls.Add(lblPhone);
            Controls.Add(txtLocation);
            Controls.Add(lblLocation);
            Controls.Add(lblComapnyName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AddCompanyForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Company";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Label lblComapnyName;
        private Label lblLocation;
        private TextBox txtLocation;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblExchange;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button btnSave;
        private Button btnCancel;
        private TextBox txtCompanyName;
    }
}