namespace Garage_Door_Services
{
    partial class AddTechnicianForm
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
            lblName = new Label();
            txtName = new TextBox();
            lblLocation = new Label();
            txtLocation = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblAvailability = new Label();
            cboAvailability = new ComboBox();
            lblTechColor = new Label();
            btnPickColor = new Button();
            chkExchange = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblTechUsername = new Label();
            lblTechPassword = new Label();
            txtTechUsername = new TextBox();
            txtTechPassword = new TextBox();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 33);
            lblName.Name = "lblName";
            lblName.Size = new Size(39, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(140, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(220, 23);
            txtName.TabIndex = 1;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(30, 83);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(53, 15);
            lblLocation.TabIndex = 2;
            lblLocation.Text = "Location";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(140, 80);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(220, 23);
            txtLocation.TabIndex = 3;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(30, 133);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(41, 15);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(140, 130);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(220, 23);
            txtPhone.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(30, 183);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(140, 180);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(220, 23);
            txtEmail.TabIndex = 7;
            // 
            // lblAvailability
            // 
            lblAvailability.AutoSize = true;
            lblAvailability.Location = new Point(30, 233);
            lblAvailability.Name = "lblAvailability";
            lblAvailability.Size = new Size(65, 15);
            lblAvailability.TabIndex = 8;
            lblAvailability.Text = "Availability";
            // 
            // cboAvailability
            // 
            cboAvailability.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAvailability.FormattingEnabled = true;
            cboAvailability.Items.AddRange(new object[] { "Available", "Unavailable" });
            cboAvailability.Location = new Point(140, 230);
            cboAvailability.Name = "cboAvailability";
            cboAvailability.Size = new Size(220, 23);
            cboAvailability.TabIndex = 9;
            // 
            // lblTechColor
            // 
            lblTechColor.AutoSize = true;
            lblTechColor.Location = new Point(30, 283);
            lblTechColor.Name = "lblTechColor";
            lblTechColor.Size = new Size(36, 15);
            lblTechColor.TabIndex = 10;
            lblTechColor.Text = "Color";
            // 
            // btnPickColor
            // 
            btnPickColor.Location = new Point(140, 278);
            btnPickColor.Name = "btnPickColor";
            btnPickColor.Size = new Size(86, 23);
            btnPickColor.TabIndex = 11;
            btnPickColor.Text = "Pick";
            btnPickColor.UseVisualStyleBackColor = true;
            btnPickColor.Click += btnPickColor_Click;
            // 
            // chkExchange
            // 
            chkExchange.AutoSize = true;
            chkExchange.Location = new Point(140, 325);
            chkExchange.Name = "chkExchange";
            chkExchange.Size = new Size(76, 19);
            chkExchange.TabIndex = 12;
            chkExchange.Text = "Exchange";
            chkExchange.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(63, 106, 174);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(213, 451);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(307, 451);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblTechUsername
            // 
            lblTechUsername.AutoSize = true;
            lblTechUsername.Location = new Point(30, 373);
            lblTechUsername.Name = "lblTechUsername";
            lblTechUsername.Size = new Size(60, 15);
            lblTechUsername.TabIndex = 15;
            lblTechUsername.Text = "Username";
            // 
            // lblTechPassword
            // 
            lblTechPassword.AutoSize = true;
            lblTechPassword.Location = new Point(30, 403);
            lblTechPassword.Name = "lblTechPassword";
            lblTechPassword.Size = new Size(57, 15);
            lblTechPassword.TabIndex = 16;
            lblTechPassword.Text = "Password";
            // 
            // txtTechUsername
            // 
            txtTechUsername.Location = new Point(140, 365);
            txtTechUsername.Name = "txtTechUsername";
            txtTechUsername.Size = new Size(220, 23);
            txtTechUsername.TabIndex = 17;
            // 
            // txtTechPassword
            // 
            txtTechPassword.Location = new Point(140, 394);
            txtTechPassword.Name = "txtTechPassword";
            txtTechPassword.Size = new Size(220, 23);
            txtTechPassword.TabIndex = 18;
            // 
            // AddTechnicianForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(213, 207, 199);
            CancelButton = btnCancel;
            ClientSize = new Size(404, 528);
            Controls.Add(txtTechPassword);
            Controls.Add(txtTechUsername);
            Controls.Add(lblTechPassword);
            Controls.Add(lblTechUsername);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(chkExchange);
            Controls.Add(btnPickColor);
            Controls.Add(lblTechColor);
            Controls.Add(cboAvailability);
            Controls.Add(lblAvailability);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtLocation);
            Controls.Add(lblLocation);
            Controls.Add(txtName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AddTechnicianForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Technician";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblLocation;
        private TextBox txtLocation;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblAvailability;
        private ComboBox cboAvailability;
        private Label lblTechColor;
        private Button btnPickColor;
        private CheckBox chkExchange;
        private Button btnSave;
        private Button btnCancel;
        private Label lblTechUsername;
        private Label lblTechPassword;
        private TextBox txtTechUsername;
        private TextBox txtTechPassword;
    }
}