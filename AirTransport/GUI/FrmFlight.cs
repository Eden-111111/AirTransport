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
        }

        private async void FrmFlight_Load(object sender, EventArgs e)
        {
            lstFlights = await con.GetAllFlights();
            dgvAllFlights.DataSource = lstFlights.Select(p => new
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
            dgvAllFlights.Columns[2].HeaderText = " נמל תעופה מוצא";
            dgvAllFlights.Columns[3].HeaderText = "נמל תעופה יעד";
            dgvAllFlights.Columns[4].HeaderText = "שעת המראה";
            dgvAllFlights.Columns[5].HeaderText = "תאריך המראה";


            dgvAllFlights.Columns[0].Width = 45;  // מזהה מטוס
            dgvAllFlights.Columns[1].Width = 45; // מספר טיסה
            dgvAllFlights.Columns[2].Width = 75; // נמל תעופה מוצא
            dgvAllFlights.Columns[3].Width = 75; // נמל תעופה יעד
            dgvAllFlights.Columns[4].Width = 45; // שעת המראה
            dgvAllFlights.Columns[5].Width = 60; // תאריך המראה
          



        }
    }
}
