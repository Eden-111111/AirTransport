using AirTransport.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AirTransport.GUI
{
    public partial class AddPassenger : Form
    {
        Connect con = new Connect();
        List<Passengers> lstPassengers;

        public AddPassenger()
        {
            InitializeComponent();
            btnAddPassenger.Click += btnAddPassenger_Click; // חיבור הכפתור
        }

        private async void AddPassenger_Load(object sender, EventArgs e)
        {
            txtPassengerCode.ReadOnly = true; // מספור אוטומטי
            checkBox1.Checked = true;
            btnAddPassenger.Enabled = false;
            await ShowNextCode();
        }

        private async System.Threading.Tasks.Task ShowNextCode()
        {
            lstPassengers = await con.GetAllPassengers();
            if (lstPassengers == null)
                return;

            if (lstPassengers.Count == 0)
                txtPassengerCode.Text = "1";
            else
                txtPassengerCode.Text = (lstPassengers.Max(x => x.PassengerCode) + 1).ToString();

            btnAddPassenger.Enabled = true;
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

            // בדיקת ת.ז. בעזרת המחלקה validation
            if (!validation.LegalId(txtPassengerId.Text))
            {
                b = false;
                errorProvider1.SetError(txtPassengerId, "תעודת זהות לא תקינה");
            }
            else if (lstPassengers.Any(x => x.PassengerId == int.Parse(txtPassengerId.Text)))
            {
                b = false;
                errorProvider1.SetError(txtPassengerId, "נוסע זה כבר קיים");
            }

            if (!CheckText(txtFirstName)) b = false;
            if (!CheckText(txtLastName)) b = false;
            if (!CheckText(txtPassportNumber)) b = false;

            return b;
        }

        private async void btnAddPassenger_Click(object sender, EventArgs e)
        {
            if (Check())
            {
                Passengers p = new Passengers();
                p.PassengerId = int.Parse(txtPassengerId.Text);
                p.FirstName = txtFirstName.Text.Trim();
                p.LastName = txtLastName.Text.Trim();
                p.PassportNumber = txtPassportNumber.Text.Trim();
                p.Status = checkBox1.Checked;
                p.PassengerCode = int.Parse(txtPassengerCode.Text);

                btnAddPassenger.Enabled = false; // מונע לחיצה כפולה
                if (await con.AddPassenger(p))
                {
                    txtPassengerId.Clear();
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtPassportNumber.Clear();
                }
                await ShowNextCode();
            }
        }
    }
}