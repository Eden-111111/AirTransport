using AirTransport.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirTransport.GUI
{
    public partial class FrmAircrafts : Form
    {
        Connect con;
        List<Aircraft> lstaircrafts;

        public FrmAircrafts()
        {
            InitializeComponent();
            con = new Connect();

            // חיבור אירועים שלא מחוברים ב-Designer
            // (txtAirport כבר מחובר שם, לכן הוא לא מופיע כאן)
            btnSearch.Click += btnSearch_Click;
            txtModel.TextChanged += txtModel_TextChanged;
            txtAircraft.TextChanged += txtAircraft_TextChanged;
        }

        private async void FrmAircrafts_Load(object sender, EventArgs e)
        {
            lstaircrafts = await con.GetAllAircrafts();
            ShowAircrafts(lstaircrafts);
        }

        // מציגה בטבלה את הרשימה שהיא מקבלת
        private void ShowAircrafts(List<Aircraft> list)
        {
            dgvAllAircrafts.DataSource = list.Select(p => new
            {
                p.AircraftId,
                p.AirlineId,
                p.SeatCapacity,
                p.Model,
            }).ToList();

            dgvAllAircrafts.Columns[0].HeaderText = "מספר מטוס";
            dgvAllAircrafts.Columns[1].HeaderText = "מספר שדה תעופה";
            dgvAllAircrafts.Columns[2].HeaderText = "מספר מושבים";
            dgvAllAircrafts.Columns[3].HeaderText = "מודל";
            dgvAllAircrafts.Columns[0].Width = 50;
            dgvAllAircrafts.Columns[1].Width = 50;
            dgvAllAircrafts.Columns[2].Width = 50;
        }

        // ---------- פעולות סינון, אחת לכל פקד ----------

        // סינון לפי מספר מטוס (txtAircraft)
        private List<Aircraft> FilterByAircraft(List<Aircraft> list)
        {
            string text = txtAircraft.Text.Trim();

            if (text == "")
                return list;   // השדה ריק, אין סינון

            return list.Where(a => a.AircraftId.ToString().StartsWith(text)).ToList();
        }

        // סינון לפי מספר שדה תעופה (txtAirport)
        private List<Aircraft> FilterByAirport(List<Aircraft> list)
        {
            string text = txtAirport.Text.Trim();

            if (text == "")
                return list;

            return list.Where(a => a.AirlineId.ToString().StartsWith(text)).ToList();
        }

        // סינון לפי מודל (txtModel)
        private List<Aircraft> FilterByModel(List<Aircraft> list)
        {
            string text = txtModel.Text.Trim();

            if (text == "")
                return list;

            return list.Where(a => (a.Model ?? "").ToUpper().Contains(text.ToUpper())).ToList();
        }

        // מפעילה את שלושת הסינונים ברצף ומציגה את התוצאה
        private void ApplyFilters()
        {
            if (lstaircrafts == null)   // הנתונים עוד לא נטענו
                return;

            List<Aircraft> results = lstaircrafts;

            results = FilterByAircraft(results);
            results = FilterByAirport(results);
            results = FilterByModel(results);

            ShowAircrafts(results);
        }

        // ---------- אירועי הפקדים ----------

        private void txtAircraft_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtAirport_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtModel_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // כפתור "פתח סינון"
        private void btnSearch_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
        }

        // ---------- אירועים ריקים שמחוברים ב-Designer (חובה להשאיר) ----------

        private void dgvAllAircrafts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }
    }
}
