using GarageDoor.Business.Managers;
using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Garage_Door_Services
{
    public partial class AdminorAgentForm : Form
    {
        //one row of unsay mugawas
        public class SearchRow
        {
            public int JobId { get; set; }
            public JobStatus StatusValue { get; set; }
            public DateTime JobDate { get; set; }
            public string Company { get; set; } = "";
            public string CustomerName { get; set; } = "";
            public string Phone { get; set; } = "";
            public string Address { get; set; } = "";
            public string City { get; set; } = "";
            public string Description { get; set; } = "";
            public string Technician { get; set; } = "";
            public string Status { get; set; } = "";
            public string Appointment { get; set; } = "";
            public string Notes { get; set; } = "";
        }

        private List<Job> _searchResults = new();
        private JobSearchCriteria? _lastSearch;                   // re-run when the tab is opened again, so edits show up
        private Font _searchBold = null!;
        private readonly ToolTip _searchTip = new();

        // your From / To boxes: this works whether they are DateTimePickers or TextBoxes
        private Control SearchFrom => dtpSearchFrom;
        private Control SearchTo => dtpSearchTo;

    }
}
