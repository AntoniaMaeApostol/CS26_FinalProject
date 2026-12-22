using GarageDoor.Domain.Enums;
using System;
using System.Windows.Forms;

namespace Garage_Door_Services
{
    public partial class AdminorAgentForm : Form
    {
        private bool _isEditingJob = false;
        public AdminorAgentForm()
        {

            InitializeComponent();

            bool isAdmin = AppServices.CurrentUser?.Role == Role.Admin;

            tabMain.SelectedIndex = 0;

            // Load data
            if (isAdmin)
            {
                LoadUsers();
                LoadTechnicians();
            }


            // Initialize job tab
            lblUserName.Text = AppServices.CurrentUser!.FullName;

            InitJobTab();
            InitMessagesTab();
            InitJobsTab();
            InitSettingsJobsTab();
            InitSearchTab();

            if (isAdmin)
            {
                InitPayments();
                InitTechReport();
            }

            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;

            // Hide sections initially
            groupBoxCancelled.Visible = false;
            groupBoxClosed.Visible = false;

            // Hide Admin-only tabs
            if (!isAdmin)
            {
                tabMain.TabPages.Remove(tabReports);
                tabMain.TabPages.Remove(tabSettings);
            }

            Load += Form1_Load;

            btnMapIt.Click += btnMapIt_Click;

            lstAddressSuggestions.SelectedIndexChanged +=
                lstAddressSuggestions_SelectedIndexChanged;

            lstAddressSuggestions.Visible = false;

            //

        }

        private async void Form1_Load(object sender, EventArgs e)
        {



            //map initialization
            try
            {
                await webViewMap.EnsureCoreWebView2Async();

                string html = """
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset="utf-8">

                    <meta name="viewport"
                          content="width=device-width, initial-scale=1">

                    <link href="https://unpkg.com/maplibre-gl@5.6.1/dist/maplibre-gl.css"
                          rel="stylesheet" />

                    <script src="https://unpkg.com/maplibre-gl@5.6.1/dist/maplibre-gl.js"></script>

                    <style>
                        html, body, #map {
                            margin: 0;
                            padding: 0;
                            width: 100%;
                            height: 100%;
                        }
                    </style>
                </head>

                <body>
                    <div id="map"></div>

                    <script>
                        const map = new maplibregl.Map({
                            container: 'map',
                            style: 'https://tiles.openfreemap.org/styles/liberty',
                            center: [121.7740, 12.8797],
                            zoom: 5
                        });

                        map.addControl(
                            new maplibregl.NavigationControl()
                        );

                        let marker = null;

                        window.setMapLocation = function(longitude, latitude) {

                            map.flyTo({
                                center: [longitude, latitude],
                                zoom: 16
                            });

                            if (marker) {
                                marker.remove();
                            }

                            marker = new maplibregl.Marker()
                                .setLngLat([longitude, latitude])
                                .addTo(map);
                        };
                    </script>
                </body>
                </html>
                """;

                webViewMap.NavigateToString(html);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Map initialization error:\n" + ex.Message);
            }
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabAddJob && !_isEditingJob)
            {
                ClearJobForm();
            }
            else if (tabMain.SelectedTab == tabMessages)
            {
                RefreshMessages();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            AppServices.Users.Logout(AppServices.Me);
            AppServices.CurrentUser = null;
            Close();
        }

        private void tlpTechnicians_Paint(object sender, PaintEventArgs e)
        {

        }
        private void pnlPayments_Paint(object sender, PaintEventArgs e)
        {

        }


    }
}