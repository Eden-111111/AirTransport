using AirTransport.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirTransport.GUI
{
    public partial class FrmFlight : Form
    {
        Connect con;
        List<Flights> lstFlights;

        public FrmFlight()
        {
            InitializeComponent();
            con = new Connect();

            // תיבת הסינון מוסתרת עד לחיצה על הכפתור
            groupBox1.Visible = false;

            // חיבור אירועים (אף אחד מהם לא מחובר ב-Designer)
            button1.Click += button1_Click;
            txtAircraftId.TextChanged += txtAircraftId_TextChanged;
            txtFlightId.TextChanged += txtFlightId_TextChanged;
            txtDepartureAirportId.TextChanged += txtDepartureAirportId_TextChanged;
            txtArrivalAirportId.TextChanged += txtArrivalAirportId_TextChanged;
            txtDepartureTime.TextChanged += txtDepartureTime_TextChanged;
            txtDepartureDate.TextChanged += txtDepartureDate_TextChanged;
        }

        private async void FrmFlight_Load(object sender, EventArgs e)
        {
            lstFlights = await con.GetAllFlights();
            ShowFlights(lstFlights);
        }

        // מציגה בטבלה את הרשימה שהיא מקבלת
        private void ShowFlights(List<Flights> list)
        {
            dgvAllFlights.DataSource = list.Select(p => new
            {
                p.AircraftId,
                p.FlightId,
                p.DepartureAirportId,
                p.ArrivalAirportId,
                p.DepartureTime,
                p.DepartureDate,
            }).ToList();

            dgvAllFlights.Columns[0].HeaderText = "מזהה מטוס";
            dgvAllFlights.Columns[1].HeaderText = "מספר טיסה";
            dgvAllFlights.Columns[2].HeaderText = "נמל תעופה מוצא";
            dgvAllFlights.Columns[3].HeaderText = "נמל תעופה יעד";
            dgvAllFlights.Columns[4].HeaderText = "שעת המראה";
            dgvAllFlights.Columns[5].HeaderText = "תאריך המראה";

            dgvAllFlights.Columns[0].Width = 45;  // מזהה מטוס
            dgvAllFlights.Columns[1].Width = 45;  // מספר טיסה
            dgvAllFlights.Columns[2].Width = 75;  // נמל תעופה מוצא
            dgvAllFlights.Columns[3].Width = 75;  // נמל תעופה יעד
            dgvAllFlights.Columns[4].Width = 45;  // שעת המראה
            dgvAllFlights.Columns[5].Width = 60;  // תאריך המראה
        }

        // ---------- פעולות סינון, אחת לכל פקד ----------
        // Convert.ToString עובדת על כל סוג נתונים ולא קורסת על null

        // סינון לפי מספר מטוס (txtAircraftId)
        private List<Flights> FilterByAircraft(List<Flights> list)
        {
            string text = txtAircraftId.Text.Trim();

            if (text == "")
                return list;   // השדה ריק, אין סינון

            return list.Where(f => Convert.ToString(f.AircraftId).StartsWith(text)).ToList();
        }

        // סינון לפי מספר טיסה (txtFlightId)
        private List<Flights> FilterByFlight(List<Flights> list)
        {
            string text = txtFlightId.Text.Trim();

            if (text == "")
                return list;

            return list.Where(f => Convert.ToString(f.FlightId).StartsWith(text)).ToList();
        }

        // סינון לפי נמל תעופה מוצא (txtDepartureAirportId)
        private List<Flights> FilterByDepartureAirport(List<Flights> list)
        {
            string text = txtDepartureAirportId.Text.Trim();

            if (text == "")
                return list;

            return list.Where(f => Convert.ToString(f.DepartureAirportId).StartsWith(text)).ToList();
        }

        // סינון לפי נמל תעופה יעד (txtArrivalAirportId)
        private List<Flights> FilterByArrivalAirport(List<Flights> list)
        {
            string text = txtArrivalAirportId.Text.Trim();

            if (text == "")
                return list;

            return list.Where(f => Convert.ToString(f.ArrivalAirportId).StartsWith(text)).ToList();
        }

        // סינון לפי שעת המראה (txtDepartureTime)
        private List<Flights> FilterByTime(List<Flights> list)
        {
            string text = txtDepartureTime.Text.Trim();

            if (text == "")
                return list;

            // Contains ולא StartsWith, כדי שאפשר יהיה להקליד גם רק דקות
            return list.Where(f => Convert.ToString(f.DepartureTime).Contains(text)).ToList();
        }

        // סינון לפי תאריך המראה (txtDepartureDate)
        private List<Flights> FilterByDate(List<Flights> list)
        {
            string text = txtDepartureDate.Text.Trim();

            if (text == "")
                return list;

            // Contains ולא StartsWith, כדי שאפשר יהיה להקליד גם רק חודש או שנה
            return list.Where(f => Convert.ToString(f.DepartureDate).Contains(text)).ToList();
        }

        // מפעילה את ששת הסינונים ברצף ומציגה את התוצאה
        private void ApplyFilters()
        {
            if (lstFlights == null)   // הנתונים עוד לא נטענו
                return;

            List<Flights> results = lstFlights;

            results = FilterByAircraft(results);
            results = FilterByFlight(results);
            results = FilterByDepartureAirport(results);
            results = FilterByArrivalAirport(results);
            results = FilterByTime(results);
            results = FilterByDate(results);

            ShowFlights(results);
        }

        // ---------- אירועי הפקדים ----------

        private void txtAircraftId_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtFlightId_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtDepartureAirportId_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtArrivalAirportId_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtDepartureTime_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtDepartureDate_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // כפתור "סינון" פותח את תיבת הסינון
        private void button1_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
        }

        // ---------- אירועים ריקים שמחוברים ב-Designer (חובה להשאיר) ----------

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }
    }
}