using SerpApi;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Collections;
using System.ComponentModel;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Drawing.Drawing2D;
namespace WinFormsApp1

{

    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            //Define textboxes for the little arrow.
            TextBox origin = txtOrigin;
            TextBox arrival = txtDestination;

            //The position of the arrow
            Point startPoint = new Point(origin.Right + 5, origin.Top + (origin.Height / 2));
            Point endPoint = new Point(arrival.Left - 5, arrival.Top + (arrival.Height / 2));

            using (Pen arrowPen = new Pen(Color.Black, 2))
            {
                // Actually draw the arrow
                arrowPen.CustomEndCap = new AdjustableArrowCap(5, 5);

                // Now the line.
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawLine(arrowPen, startPoint, endPoint);
            }
        }
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            btnSearch.Enabled = false;
            btnSearch.Text = "Searching...";

            string Origin = txtOrigin.Text;
            string Destination = txtDestination.Text;
            string Date = dtpOutbound.Value.ToString("yyyy-MM-dd");
            string ApiKey = "96324faefaee2994f5ea5a7fed625921742cd602f693fd3866dd31b371b6189c";

            List<FlightResult> results = await Task.Run(() =>
            {
                var flightList = new List<FlightResult>();

                Hashtable ht = new Hashtable();
                ht.Add("engine", "google_flights");
                ht.Add("departure_id", Origin);
                ht.Add("arrival_id", Destination);
                ht.Add("outbound_date", Date);
                ht.Add("currency", "TRY");
                ht.Add("hl", "en");
                ht.Add("type", "2");
                ht.Add("deep_search", "true");

                try
                {
                    GoogleSearch search = new GoogleSearch(ht, ApiKey);
                    JObject data = search.GetJson();
                    JArray bestFlights = (JArray)data["best_flights"] ?? (JArray)data["other_flights"];
                    if (bestFlights != null)
                    {
                        //JArray Departure_Airport = (JArray)bestFlights["departure_airport"];

                        foreach (JObject Flight in bestFlights)
                        {
                            int mins = Convert.ToInt32(Flight["total_duration"]);

                            // Create a new "FlightResult" object
                            var flight = new FlightResult
                            {
                                Price = $"{Flight["price"]}TRY",
                                Duration = $"{mins / 60}h {mins % 60}m",
                                Airline = Flight["flights"]?[0]?["airline"]?.ToString() ?? "Unknown",
                                DepartureTime = Flight["flights"]?[0]?["departure_airport"]?["time"]?.ToString() ?? "Unknown",
                                Origin = Origin,
                                Destination = Destination,
                                Date = Date

                            };

                            flightList.Add(flight);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

                return flightList;
            });

            // 3. Show the results in the table
            dgvResults.DataSource = results;
            dgvResults.DataSource = results.OrderBy(f => f.Price).ToList();

            // 4. Re-enable the button
            btnSearch.Enabled = true;
            btnSearch.Text = "Search";
        }

        private void txtDestination_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
        }

        private void dgvResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var f = (FlightResult)dgvResults.Rows[e.RowIndex].DataBoundItem;

            // This URL format tells Google: "Search for flights from X to Y on Date Z"
            // It's the most reliable way to 'hand off' a user.
            string searchUrl = $"https://www.google.com/travel/flights?q=one%20way%20flights%20from%20{f.Origin}%20to%20{f.Destination}%20on%20{f.Date}";

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = searchUrl,
                UseShellExecute = true
            });



        }

        private void txtDestination_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
    public class FlightResult
    {
        public string Airline { get; set; }
        public string Price { get; set; }
        public string Duration { get; set; }
        public string DepartureTime { get; set; }

        [Browsable(false)]
        public string Origin { get; set; }

        [Browsable(false)]
        public string Destination { get; set; }

        [Browsable(false)]
        public string Date { get; set; }
    }

}

