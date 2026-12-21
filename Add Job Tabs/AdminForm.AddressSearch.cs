
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace Garage_Door_Services
{
    public partial class AdminorAgentForm
    {
        private class AddressResult
        {
            public string DisplayName { get; set; } = "";
            public string City { get; set; } = "";
            public string Province { get; set; } = "";
            public string Country { get; set; } = "";
            public string ZipCode { get; set; } = "";
            public double Latitude { get; set; }
            public double Longitude { get; set; }
        }

        private List<AddressResult> addressResults = new();

        private string GetAddressValue(
            JsonElement address,
            params string[] keys)
        {
            foreach (string key in keys)
            {
                if (address.TryGetProperty(
                    key, out JsonElement value))
                {
                    return value.GetString() ?? "";
                }
            }

            return "";
        }

        // SEARCH ADDRESS
        private async Task SearchAddressAsync()
        {
            string address = txtAddress.Text.Trim();
            string zip = txtZip.Text.Trim();

            string query = $"{address} {zip}".Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Please enter an address.");
                return;
            }

            try
            {
                btnMapIt.Enabled = false;

                lstAddressSuggestions.Items.Clear();
                addressResults.Clear();
                lstAddressSuggestions.Visible = false;

                if (webViewMap.CoreWebView2 == null)
                {
                    MessageBox.Show("Map is not initialized yet.");
                    return;
                }

                string url =
                    "https://nominatim.openstreetmap.org/search" +
                    "?format=jsonv2&addressdetails=1&limit=5&q=" +
                    Uri.EscapeDataString(query);

                string jsUrl = JsonSerializer.Serialize(url);

                var completion = new TaskCompletionSource<string>(
                    TaskCreationOptions.RunContinuationsAsynchronously);

                void MessageReceived(
                    object sender,
                    CoreWebView2WebMessageReceivedEventArgs e)
                {
                    completion.TrySetResult(
                        e.TryGetWebMessageAsString());
                }

                webViewMap.CoreWebView2.WebMessageReceived +=
                    MessageReceived;

                try
                {
                    string script = $$"""
                        (async () => {
                            try {
                                const response = await fetch({{jsUrl}}, {
                                    headers: {
                                        "Accept": "application/json"
                                    }
                                });

                                const body = await response.text();

                                window.chrome.webview.postMessage(
                                    JSON.stringify({
                                        ok: response.ok,
                                        status: response.status,
                                        body: body
                                    })
                                );
                            }
                            catch (error) {
                                window.chrome.webview.postMessage(
                                    JSON.stringify({
                                        ok: false,
                                        error: String(error)
                                    })
                                );
                            }
                        })();
                        """;

                    await webViewMap.ExecuteScriptAsync(script);

                    string resultJson =
                        await completion.Task.WaitAsync(
                            TimeSpan.FromSeconds(20));

                    using JsonDocument resultDocument =
                        JsonDocument.Parse(resultJson);

                    JsonElement resultRoot =
                        resultDocument.RootElement;

                    bool success =
                        resultRoot.TryGetProperty(
                            "ok", out JsonElement okValue)
                        && okValue.GetBoolean();

                    if (!success)
                    {
                        string error =
                            resultRoot.TryGetProperty(
                                "error", out JsonElement errorValue)
                            ? errorValue.GetString() ?? "Unknown error"
                            : resultRoot.TryGetProperty(
                                "status", out JsonElement statusValue)
                                ? "HTTP status " + statusValue.GetInt32()
                                : "Unknown API error";

                        MessageBox.Show(
                            "Address API failed:\n" + error);

                        return;
                    }

                    string responseBody =
                        resultRoot.GetProperty("body")
                            .GetString() ?? "[]";

                    using JsonDocument document =
                        JsonDocument.Parse(responseBody);

                    foreach (JsonElement item in
                        document.RootElement.EnumerateArray())
                    {
                        if (!item.TryGetProperty(
                            "address", out JsonElement details))
                            continue;

                        var result = new AddressResult
                        {
                            DisplayName =
                                item.GetProperty("display_name")
                                    .GetString() ?? "",

                            City = GetAddressValue(
                                details,
                                "city", "town",
                                "municipality", "village"),

                            Province = GetAddressValue(
                                details,
                                "state", "province", "region"),

                            Country = GetAddressValue(
                                details, "country"),

                            ZipCode = GetAddressValue(
                                details, "postcode"),

                            Latitude = double.Parse(
                                item.GetProperty("lat").GetString()!,
                                CultureInfo.InvariantCulture),

                            Longitude = double.Parse(
                                item.GetProperty("lon").GetString()!,
                                CultureInfo.InvariantCulture)
                        };

                        addressResults.Add(result);

                        lstAddressSuggestions.Items.Add(
                            result.DisplayName);
                    }

                    if (addressResults.Count > 0)
                    {
                        lstAddressSuggestions.Visible = true;
                        lstAddressSuggestions.BringToFront();
                    }
                    else
                    {
                        MessageBox.Show(
                            "No matching addresses found.");
                    }
                }
                finally
                {
                    webViewMap.CoreWebView2.WebMessageReceived -=
                        MessageReceived;
                }
            }
            catch (TimeoutException)
            {
                MessageBox.Show(
                    "Address search timed out. Please try again.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Address search failed:\n" + ex.Message);
            }
            finally
            {
                btnMapIt.Enabled = true;
            }
        }

        // MAP IT BUTTON
        private async void btnMapIt_Click(
            object sender, EventArgs e)
        {
            await SearchAddressAsync();
        }

        // SELECT ADDRESS SUGGESTION
        private async void lstAddressSuggestions_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            int index = lstAddressSuggestions.SelectedIndex;

            if (index < 0 || index >= addressResults.Count)
                return;

            AddressResult selected = addressResults[index];

            txtAddress.Text = selected.DisplayName;
            txtCity.Text = selected.City;
            comboState.Text = selected.Province;
            comboCountry.Text = selected.Country;
            txtZip.Text = selected.ZipCode;

            string longitude = selected.Longitude.ToString(
                CultureInfo.InvariantCulture);

            string latitude = selected.Latitude.ToString(
                CultureInfo.InvariantCulture);

            string script = string.Format(
                "if (window.setMapLocation) " +
                "{{ window.setMapLocation({0}, {1}); }}",
                longitude,
                latitude
            );

            await webViewMap.ExecuteScriptAsync(script);

            lstAddressSuggestions.ClearSelected();
            lstAddressSuggestions.Visible = false;
        }
    }
}
