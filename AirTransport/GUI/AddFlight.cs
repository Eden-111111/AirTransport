using AirTransport.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace AirTransport.GUI
{
    public partial class AddFlight : Form
    {
        Connect con = new Connect();
        List<Flights> lstFlights;
        List<Aircraft> lstAircrafts;
        List<Airports> lstAirports;

        public AddFlight()
        {
            InitializeComponent();
            button1.Click += button1_Click; // חיבור הכפתור
        }

        private async void AddFlight_Load(object sender, EventArgs e)
        {
            txtFlightId.ReadOnly = true; // מספור אוטומטי
            checkBoxStatus1.Checked = true;
            await LoadData();
        }

        // טעינת הנתונים והצגת מספר הטיסה הבא
        private async System.Threading.Tasks.Task LoadData()
        {
            button1.Enabled = false;
            try
            {
                lstFlights = await con.GetAllFlights();
                lstAircrafts = await con.GetAllAircrafts();
                lstAirports = await con.GetAllAirports();

                if (lstFlights == null || lstAircrafts == null || lstAirports == null)
                    return;

                if (lstFlights.Count == 0)
                    txtFlightId.Text = "1";
                else
                    txtFlightId.Text = (lstFlights.Max(x => x.FlightId) + 1).ToString();

                button1.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("אין תקשורת עם השרת: " + ex.Message);
            }
        }

        // בדיקה ששדה התעופה קיים
        private bool CheckAirport(TextBox txt)
        {
            if (!lstAirports.Any(x => x.AirportId.ToString() == txt.Text.Trim()))
            {
                errorProvider1.SetError(txt, "שדה תעופה זה לא קיים");
                return false;
            }
            return true;
        }

        public bool Check()
        {
            errorProvider1.Clear();
            bool b = true;
            int aircraftId;
            DateTime date, time;

            if (!int.TryParse(txtAircraftId.Text, out aircraftId)
                || !lstAircrafts.Any(x => x.AircraftId == aircraftId))
            {
                b = false;
                errorProvider1.SetError(txtAircraftId, "מטוס זה לא קיים");
            }

            if (!CheckAirport(txtDepartureAirportId)) b = false;

            if (!CheckAirport(txtArrivalAirportId))
                b = false;
            else if (txtArrivalAirportId.Text.Trim() == txtDepartureAirportId.Text.Trim())
            {
                b = false;
                errorProvider1.SetError(txtArrivalAirportId, "היעד חייב להיות שונה מהמוצא");
            }

            if (!DateTime.TryParse(txtDepartureDate.Text, out date) || date.Date < DateTime.Today)
            {
                b = false;
                errorProvider1.SetError(txtDepartureDate, "תאריך לא תקין, למשל 15/01/2027");
            }

            if (txtStatus.Text.Trim() == "")
            {
                b = false;
                errorProvider1.SetError(txtStatus, "חובה למלא סטטוס טיסה");
            }

            if (!DateTime.TryParseExact(txtDepartureTime.Text.Trim(), "H:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
            {
                b = false;
                errorProvider1.SetError(txtDepartureTime, "שעה לא תקינה, למשל 14:30");
            }

            return b;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (!Check())
                return;

            Flights f = new Flights();
            f.FlightId = 0; // המאגר נותן את המספר
            f.AircraftId = int.Parse(txtAircraftId.Text);
            f.DepartureAirportId = txtDepartureAirportId.Text.Trim();
            f.ArrivalAirportId = txtArrivalAirportId.Text.Trim();
            f.DepartureDate = DateTime.Parse(txtDepartureDate.Text).ToString("yyyy-MM-dd");
            f.Status = txtStatus.Text.Trim();
            f.DepartureTime = txtDepartureTime.Text.Trim();
            f.Status1 = checkBoxStatus1.Checked;

            button1.Enabled = false;
            try
            {
                if (await con.AddFlight(f))
                {
                    txtAircraftId.Clear();
                    txtDepartureAirportId.Clear();
                    txtArrivalAirportId.Clear();
                    txtDepartureDate.Clear();
                    txtStatus.Clear();
                    txtDepartureTime.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ההוספה נכשלה: " + ex.Message);
            }
            await LoadData(); // המספר הבא
        }
    }
}