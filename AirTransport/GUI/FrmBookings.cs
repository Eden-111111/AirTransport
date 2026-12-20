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
    public partial class FrmBookings : Form
    {
        Connect con;
        List<Bookings> lstBookings;

        public FrmBookings()
        {
            InitializeComponent();
            con = new Connect();

            // תיבת הסינון מוסתרת עד לחיצה על הכפתור
            groupBox1.Visible = false;

            // חיבור אירועים שלא מחוברים ב-Designer
            // (txtTicketPrice כבר מחובר שם ל-textBox6_TextChanged)
            button1.Click += button1_Click;
            txtBookingId.TextChanged += txtBookingId_TextChanged;
            txtPassengerCode.TextChanged += txtPassengerCode_TextChanged;
            txtFlightId.TextChanged += txtFlightId_TextChanged;
            txtBookingDate.TextChanged += txtBookingDate_TextChanged;
            txtSeatId.TextChanged += txtSeatId_TextChanged;
        }

        private async void FrmBookings_Load(object sender, EventArgs e)
        {
            lstBookings = await con.GetAllBookings();
            ShowBookings(lstBookings);
        }

        // מציגה בטבלה את הרשימה שהיא מקבלת
        private void ShowBookings(List<Bookings> list)
        {
            dgvAllBookings.DataSource = list.Select(p => new
            {
                p.SeatId,
                p.BookingDate,
                p.BookingId,
                p.FlightId,
                p.PassengerCode,
                p.TicketPrice,
            }).ToList();

            dgvAllBookings.Columns[0].HeaderText = "מספר מושב";
            dgvAllBookings.Columns[1].HeaderText = "תאריך הזמנה";
            dgvAllBookings.Columns[2].HeaderText = "מספר הזמנה";
            dgvAllBookings.Columns[3].HeaderText = "מספר טיסה";
            dgvAllBookings.Columns[4].HeaderText = "מספר נוסע";
            dgvAllBookings.Columns[5].HeaderText = "מחיר הכרטיס";
        }

        // ---------- פעולות סינון, אחת לכל פקד ----------
        // Convert.ToString עובדת על כל סוג נתונים ולא קורסת על null

        // סינון לפי מספר הזמנה (txtBookingId)
        private List<Bookings> FilterByBookingId(List<Bookings> list)
        {
            string text = txtBookingId.Text.Trim();

            if (text == "")
                return list;   // השדה ריק, אין סינון

            return list.Where(b => Convert.ToString(b.BookingId).StartsWith(text)).ToList();
        }

        // סינון לפי קוד נוסע (txtPassengerCode)
        private List<Bookings> FilterByPassenger(List<Bookings> list)
        {
            string text = txtPassengerCode.Text.Trim();

            if (text == "")
                return list;

            return list.Where(b => Convert.ToString(b.PassengerCode).StartsWith(text)).ToList();
        }

        // סינון לפי מספר טיסה (txtFlightId)
        private List<Bookings> FilterByFlight(List<Bookings> list)
        {
            string text = txtFlightId.Text.Trim();

            if (text == "")
                return list;

            return list.Where(b => Convert.ToString(b.FlightId).StartsWith(text)).ToList();
        }

        // סינון לפי תאריך הזמנה (txtBookingDate)
        private List<Bookings> FilterByDate(List<Bookings> list)
        {
            string text = txtBookingDate.Text.Trim();

            if (text == "")
                return list;

            // Contains ולא StartsWith, כדי שאפשר יהיה להקליד גם רק חודש או שנה
            return list.Where(b => Convert.ToString(b.BookingDate).Contains(text)).ToList();
        }

        // סינון לפי מספר מושב (txtSeatId)
        private List<Bookings> FilterBySeat(List<Bookings> list)
        {
            string text = txtSeatId.Text.Trim();

            if (text == "")
                return list;

            return list.Where(b => Convert.ToString(b.SeatId).StartsWith(text)).ToList();
        }

        // סינון לפי מחיר כרטיס (txtTicketPrice)
        private List<Bookings> FilterByPrice(List<Bookings> list)
        {
            string text = txtTicketPrice.Text.Trim();

            if (text == "")
                return list;

            return list.Where(b => Convert.ToString(b.TicketPrice).StartsWith(text)).ToList();
        }

        // מפעילה את ששת הסינונים ברצף ומציגה את התוצאה
        private void ApplyFilters()
        {
            if (lstBookings == null)   // הנתונים עוד לא נטענו
                return;

            List<Bookings> results = lstBookings;

            results = FilterByBookingId(results);
            results = FilterByPassenger(results);
            results = FilterByFlight(results);
            results = FilterByDate(results);
            results = FilterBySeat(results);
            results = FilterByPrice(results);

            ShowBookings(results);
        }

        // ---------- אירועי הפקדים ----------

        private void txtBookingId_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtPassengerCode_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtFlightId_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtBookingDate_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtSeatId_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // txtTicketPrice (מחובר ב-Designer לשם הזה)
        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // כפתור "סינון" פותח את תיבת הסינון
        private void button1_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
        }

        // ---------- אירוע ריק שמחובר ב-Designer (חובה להשאיר) ----------

        private void label5_Click(object sender, EventArgs e)
        {
        }
    }
}