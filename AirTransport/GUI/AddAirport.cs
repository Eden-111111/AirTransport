using AirTransport.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AirTransport.GUI
{
    public partial class AddAirport : Form
    {
        Connect con = new Connect();
        List<Airports> lstAirports;

        public AddAirport()
        {
            InitializeComponent();
            button1.Click += button1_Click; // חיבור הכפתור לפעולה
        }

        private async void AddAirport_Load(object sender, EventArgs e)
        {
            txtAirportId.ReadOnly = true;
            status.Checked = true;
            await ShowNextId();
        }

        // מספור אוטומטי
        private async System.Threading.Tasks.Task ShowNextId()
        {
            lstAirports = await con.GetAllAirports();
            if (lstAirports == null)
                return;

            if (lstAirports.Count == 0)
                txtAirportId.Text = "1";
            else
                txtAirportId.Text = (lstAirports.Max(x => x.AirportId) + 1).ToString();
        }

        // בדיקה שהשדה לא ריק
        private bool CheckText(TextBox txt)
        {
            if (txt.Text.Trim() == "")
            {
                errorProvider1.SetError(txt, "חובה למלא שדה זה");
                return false;
            }
            return true;
        }

        // בדיקה שהוזן מספר בטווח
        private bool CheckRange(TextBox txt, double max)
        {
            double num;
            if (!double.TryParse(txt.Text, out num) || num < -max || num > max)
            {
                errorProvider1.SetError(txt, "יש להזין מספר בין -" + max + " ל-" + max);
                return false;
            }
            return true;
        }

        public bool Check()
        {
            errorProvider1.Clear();
            bool b = true;

            if (!CheckText(txtAirportName)) b = false;
            if (!CheckText(txtCity)) b = false;
            if (!CheckText(txtCountry)) b = false;
            if (!CheckText(txtRegion)) b = false;
            if (!CheckRange(txtLatitude, 90)) b = false;
            if (!CheckRange(txtLongitude, 180)) b = false;

            return b;
        }

        private void ClearFields()
        {
            txtAirportName.Clear();
            txtCity.Clear();
            txtCountry.Clear();
            txtRegion.Clear();
            txtLatitude.Clear();
            txtLongitude.Clear();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (Check())
            {
                Airports a = new Airports();
                a.AirportId = 0; // המספר נקבע במאגר
                a.AirportName = txtAirportName.Text;
                a.City = txtCity.Text;
                a.Country = txtCountry.Text;
                a.Region = txtRegion.Text;
                a.Latitude = double.Parse(txtLatitude.Text);
                a.Longitude = double.Parse(txtLongitude.Text);
                a.Status = status.Checked;

                button1.Enabled = false; // מונע לחיצה כפולה
                if (await con.AddAirport(a))
                    ClearFields();
                await ShowNextId();
                button1.Enabled = true;
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}