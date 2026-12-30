using AirTransport.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AirTransport.GUI
{
    public partial class AddBaggage : Form
    {
        Connect con = new Connect();
        List<Baggage> lstBaggages;

        public AddBaggage()
        {
            InitializeComponent();
            button1.Click += button1_Click; // חיבור הכפתור
        }

        private async void AddBaggage_Load(object sender, EventArgs e)
        {
            txtBaggageId.ReadOnly = true; // מספור אוטומטי
            checkBoxStatus1.Checked = true;
            button1.Enabled = false;
            await ShowNextId();
        }

        private async System.Threading.Tasks.Task ShowNextId()
        {
            lstBaggages = await con.GetAllBaggage();
            if (lstBaggages == null)
                return;

            if (lstBaggages.Count == 0)
                txtBaggageId.Text = "1";
            else
                txtBaggageId.Text = (lstBaggages.Max(x => x.BaggageId) + 1).ToString();

            button1.Enabled = true;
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

        public bool Check()
        {
            errorProvider1.Clear();
            bool b = true;
            double weight;
            int booking;

            if (!double.TryParse(txtWeight.Text, out weight) || weight <= 0)
            {
                b = false;
                errorProvider1.SetError(txtWeight, "יש להזין משקל חיובי");
            }

            if (!int.TryParse(txtBookingId.Text, out booking) || booking <= 0)
            {
                b = false;
                errorProvider1.SetError(txtBookingId, "יש להזין מספר הזמנה");
            }

            if (!CheckText(txtBaggageType)) b = false;
            if (!CheckText(txtBaggageTag)) b = false;
            if (!CheckText(txtStatus)) b = false;

            return b;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (Check())
            {
                Baggage a = new Baggage();
                a.BaggageId = int.Parse(txtBaggageId.Text);
                a.Weight = double.Parse(txtWeight.Text);
                a.BaggageType = txtBaggageType.Text.Trim();
                a.BaggageTag = txtBaggageTag.Text.Trim();
                a.BookingId = int.Parse(txtBookingId.Text);
                a.Status = txtStatus.Text.Trim(); // מצב המטען
                a.Status1 = checkBoxStatus1.Checked;      // פעיל או לא

                button1.Enabled = false; // מונע לחיצה כפולה
                if (await con.AddBaggage(a))
                {
                    txtWeight.Clear();
                    txtBaggageType.Clear();
                    txtBaggageTag.Clear();
                    txtBookingId.Clear();
                    txtStatus.Clear();
                }
                await ShowNextId();
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}