namespace Garage_Door_Services
{
    partial class ActivityCard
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
            pnlCard = new Panel();
            rtbMessage = new RichTextBox();
            lblTItle = new Label();
            lblAddJob_Log_Time = new Label();
            lblAddJob_Log_Name = new Label();
            pictureBox2 = new PictureBox();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.AutoSize = true;
            pnlCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlCard.BackColor = Color.FromArgb(242, 242, 242);
            pnlCard.Controls.Add(rtbMessage);
            pnlCard.Controls.Add(lblTItle);
            pnlCard.Controls.Add(lblAddJob_Log_Time);
            pnlCard.Controls.Add(lblAddJob_Log_Name);
            pnlCard.Controls.Add(pictureBox2);
            pnlCard.Dock = DockStyle.Top;
            pnlCard.Location = new Point(0, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(900, 131);
            pnlCard.TabIndex = 3;
            // 
            // rtbMessage
            // 
            rtbMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbMessage.BorderStyle = BorderStyle.None;
            rtbMessage.Location = new Point(119, 83);
            rtbMessage.Name = "rtbMessage";
            rtbMessage.ReadOnly = true;
            rtbMessage.ScrollBars = RichTextBoxScrollBars.None;
            rtbMessage.Size = new Size(759, 45);
            rtbMessage.TabIndex = 4;
            rtbMessage.TabStop = false;
            rtbMessage.Text = "";
            // 
            // lblTItle
            // 
            lblTItle.AllowDrop = true;
            lblTItle.AutoSize = true;
            lblTItle.Font = new Font("Verdana", 10F);
            lblTItle.Location = new Point(119, 63);
            lblTItle.Name = "lblTItle";
            lblTItle.Size = new Size(96, 17);
            lblTItle.TabIndex = 3;
            lblTItle.Text = "Job Updated";
            // 
            // lblAddJob_Log_Time
            // 
            lblAddJob_Log_Time.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAddJob_Log_Time.AutoSize = true;
            lblAddJob_Log_Time.Font = new Font("Verdana", 9F);
            lblAddJob_Log_Time.ForeColor = Color.Gray;
            lblAddJob_Log_Time.Location = new Point(810, 23);
            lblAddJob_Log_Time.Name = "lblAddJob_Log_Time";
            lblAddJob_Log_Time.Size = new Size(36, 14);
            lblAddJob_Log_Time.TabIndex = 2;
            lblAddJob_Log_Time.Text = "Time";
            // 
            // lblAddJob_Log_Name
            // 
            lblAddJob_Log_Name.AutoSize = true;
            lblAddJob_Log_Name.Font = new Font("Verdana", 12F);
            lblAddJob_Log_Name.Location = new Point(119, 23);
            lblAddJob_Log_Name.Name = "lblAddJob_Log_Name";
            lblAddJob_Log_Name.Size = new Size(55, 18);
            lblAddJob_Log_Name.TabIndex = 1;
            lblAddJob_Log_Name.Text = "Name";
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(35, 40);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(64, 64);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // ActivityCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlCard);
            Name = "ActivityCard";
            Size = new Size(900, 150);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlCard;
        private RichTextBox rtbMessage;
        private Label lblTItle;
        private Label lblAddJob_Log_Time;
        private Label lblAddJob_Log_Name;
        private PictureBox pictureBox2;
    }
}
