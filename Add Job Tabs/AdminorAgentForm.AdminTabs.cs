using System;
using System.Collections.Generic;
using System.Text;

namespace Garage_Door_Services 
{
    public partial class AdminorAgentForm
    {
        private void comboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            string? status = comboStatus.SelectedItem?.ToString();

            groupBoxCancelled.Visible = status == "Cancelled";
            groupBoxClosed.Visible = status == "Closed";

            groupBoxCancelled.BringToFront();
            groupBoxClosed.BringToFront();
        }
    }
}
