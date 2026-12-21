using GarageDoor.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Garage_Door_Services
{
    public partial class AddTechnicianForm : Form
    {
        private string selectedTechColor = "#808080";
        public AddTechnicianForm()
        {
            InitializeComponent();

            txtTechPassword.UseSystemPasswordChar = true;

            cboAvailability.Items.Clear();
            cboAvailability.Items.Add("Available");
            cboAvailability.Items.Add("Unavailable");
            cboAvailability.Items.Add("On Leave");

            cboAvailability.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhone.Text) ||
                    string.IsNullOrWhiteSpace(txtTechUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtTechPassword.Text))
                {
                    MessageBox.Show(
                        "Please complete all required fields.",
                        "Missing Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                AppServices.Users.CreateUser(
                    AppServices.Me,
                    Role.Technician,
                    txtName.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtPhone.Text.Trim(),
                    txtTechUsername.Text.Trim(),
                    txtTechPassword.Text,
                    selectedTechColor
                );

                MessageBox.Show(
                    "Technician successfully added!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Add Technician",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedTechColor =
                        ColorTranslator.ToHtml(colorDialog.Color);

                    btnPickColor.BackColor = colorDialog.Color;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();

        }
    }
}
