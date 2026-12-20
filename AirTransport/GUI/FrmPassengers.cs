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
    public partial class FrmPassengers : Form
    {
        Connect con;
        List<Passengers> lstPassengers;

        public FrmPassengers()
        {
            InitializeComponent();
            con = new Connect();

            // חיבור כפתור החיפוש ללא צורך בשינוי קובץ ה-Designer
            button1.Click += button1_Click;
        }

        private async void FrmPassengers_Load(object sender, EventArgs e)
        {
            lstPassengers = await con.GetAllPassengers();
            ShowPassengers(lstPassengers);
        }

        // מציג רשימת נוסעים בטבלה
        private void ShowPassengers(List<Passengers> list)
        {
            dgvAllPassengers.DataSource = list.Select(p => new
            {
                p.PassengerId,
                p.FirstName,
                p.LastName,
                p.PassportNumber,
            }).ToList();

            dgvAllPassengers.Columns[0].HeaderText = "ת.ז.";
            dgvAllPassengers.Columns[1].HeaderText = "שם פרטי";
            dgvAllPassengers.Columns[2].HeaderText = "שם משפחה";
            dgvAllPassengers.Columns[3].HeaderText = "מספר דרכון";
            dgvAllPassengers.Columns[0].Width = 80;
            dgvAllPassengers.Columns[1].Width = 90;
            dgvAllPassengers.Columns[2].Width = 90;
            dgvAllPassengers.Columns[3].Width = 100;
        }

        // סינון לפי השדות שמולאו. שדה ריק לא משפיע על הסינון
        private void button1_Click(object sender, EventArgs e)
        {
            if (lstPassengers == null)
                return;

            string id = txtPassengerId.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string passport = txtPassportNumber.Text.Trim();

            var filtered = lstPassengers.Where(p =>
                (id == "" || p.PassengerId.ToString().Contains(id)) &&
                (firstName == "" || (p.FirstName ?? "").Contains(firstName)) &&
                (lastName == "" || (p.LastName ?? "").Contains(lastName)) &&
                (passport == "" || (p.PassportNumber ?? "").Contains(passport))
            ).ToList();

            ShowPassengers(filtered);
        }

        // מטפלי אירועים ריקים שה-Designer מפנה אליהם
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}