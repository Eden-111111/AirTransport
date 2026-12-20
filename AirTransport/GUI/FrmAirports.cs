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
    public partial class FrmAirports : Form
    {
        Connect con;
        List<Airports> lstAirports;

        public FrmAirports()
        {
            InitializeComponent();
            con = new Connect();

            // תיבת הסינון מוסתרת עד לחיצה על הכפתור
            groupBox1.Visible = false;

            // חיבור אירועים שלא מחוברים ב-Designer
            // (txtCity ו-txtArea כבר מחוברים שם ל-textBox2/textBox3)
            search.Click += search_Click;
            txtAirportName.TextChanged += txtAirportName_TextChanged;
            txtCountry.TextChanged += txtCountry_TextChanged;
        }

        private async void FrmAirports_Load(object sender, EventArgs e)
        {
            lstAirports = await con.GetAllAirports();
            ShowAirports(lstAirports);
        }

        // מציגה בטבלה את הרשימה שהיא מקבלת
        private void ShowAirports(List<Airports> list)
        {
            dgvAllAirports.DataSource = list.Select(p => new
            {
                p.AirportId,
                p.AirportName,
                p.Country,
                p.Region,
                p.City,
            }).ToList();

            dgvAllAirports.Columns[0].HeaderText = "מספר שדה תעופה";
            dgvAllAirports.Columns[1].HeaderText = "שם השדה";
            dgvAllAirports.Columns[2].HeaderText = "ארץ";
            dgvAllAirports.Columns[3].HeaderText = "אזור";
            dgvAllAirports.Columns[4].HeaderText = "עיר";
            dgvAllAirports.Columns[0].Width = 50;
        }

        // ---------- פעולות סינון, אחת לכל פקד ----------

        // סינון לפי שם שדה (txtAirportName)
        private List<Airports> FilterByName(List<Airports> list)
        {
            string text = txtAirportName.Text.Trim();

            if (text == "")
                return list;   // השדה ריק, אין סינון

            return list.Where(a => (a.AirportName ?? "").ToUpper().Contains(text.ToUpper())).ToList();
        }

        // סינון לפי ארץ (txtCountry)
        private List<Airports> FilterByCountry(List<Airports> list)
        {
            string text = txtCountry.Text.Trim();

            if (text == "")
                return list;

            return list.Where(a => (a.Country ?? "").ToUpper().Contains(text.ToUpper())).ToList();
        }

        // סינון לפי אזור (txtArea)
        private List<Airports> FilterByArea(List<Airports> list)
        {
            string text = txtArea.Text.Trim();

            if (text == "")
                return list;

            return list.Where(a => (a.Region ?? "").ToUpper().Contains(text.ToUpper())).ToList();
        }

        // סינון לפי עיר (txtCity)
        private List<Airports> FilterByCity(List<Airports> list)
        {
            string text = txtCity.Text.Trim();

            if (text == "")
                return list;

            return list.Where(a => (a.City ?? "").ToUpper().Contains(text.ToUpper())).ToList();
        }

        // מפעילה את ארבעת הסינונים ברצף ומציגה את התוצאה
        private void ApplyFilters()
        {
            if (lstAirports == null)   // הנתונים עוד לא נטענו
                return;

            List<Airports> results = lstAirports;

            results = FilterByName(results);
            results = FilterByCountry(results);
            results = FilterByArea(results);
            results = FilterByCity(results);

            ShowAirports(results);
        }

        // ---------- אירועי הפקדים ----------

        private void txtAirportName_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtCountry_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // txtArea (מחובר ב-Designer לשם הזה)
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // txtCity (מחובר ב-Designer לשם הזה)
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // כפתור "חיפוש שדה תעופה" פותח את תיבת הסינון
        private void search_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
        }

        // ---------- אירועים ריקים שמחוברים ב-Designer (חובה להשאיר) ----------

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }
    }
}