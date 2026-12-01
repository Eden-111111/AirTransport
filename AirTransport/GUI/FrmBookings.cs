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
        List<Bookings>lstBookings;
        public FrmBookings()
        {
            InitializeComponent();
            con = new Connect();
        }

        private async void FrmBookings_Load(object sender, EventArgs e)
        {
            lstBookings = await con.GetAllBookings();
            dgvAllBookings.DataSource = lstBookings.Select(p => new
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
    }
}
