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
    public partial class FrmAirlines : Form
    {
        Connect con;
        List<Airlines> lstAirlines;

        public FrmAirlines()
        {
            InitializeComponent();
            con = new Connect();

            // תיבת הסינון מוסתרת עד לחיצה על הכפתור (כמו בטופס המטוסים)
            groupBox.Visible = false;

            // חיבור אירועים שלא מחוברים ב-Designer
            AirlineSearch.Click += AirlineSearch_Click;
            txtAirlineId.TextChanged += txtAirlineId_TextChanged;
            txtAirlineName.TextChanged += txtAirlineName_TextChanged;
            txtCountry.TextChanged += txtCountry_TextChanged;
        }

        private async void FrmAirlines_Load(object sender, EventArgs e)
        {
            lstAirlines = await con.GetAllAirlines();
            ShowAirlines(lstAirlines);
        }

        // מציגה בטבלה את הרשימה שהיא מקבלת
        private void ShowAirlines(List<Airlines> list)
        {
            dgvAllAirlines.DataSource = list.Select(p => new
            {
                p.AirlineId,
                p.AirlineName,
                p.Country,
                p.Status,
            }).ToList();

            dgvAllAirlines.Columns[0].HeaderText = "מספר חברת התעופה";
            dgvAllAirlines.Columns[1].HeaderText = "שם החברה";
            dgvAllAirlines.Columns[2].HeaderText = "ארץ";
            dgvAllAirlines.Columns[3].HeaderText = "סטטוס";
        }

        // ---------- פעולות סינון, אחת לכל פקד ----------

        // סינון לפי מספר חברה (txtAirlineId)
        private List<Airlines> FilterById(List<Airlines> list)
        {
            string text = txtAirlineId.Text.Trim();

            if (text == "")
                return list;   // השדה ריק, אין סינון

            return list.Where(a => a.AirlineId.ToString().StartsWith(text)).ToList();
        }

        // סינון לפי שם חברה (txtAirlineName)
        private List<Airlines> FilterByName(List<Airlines> list)
        {
            string text = txtAirlineName.Text.Trim();

            if (text == "")
                return list;

            return list.Where(a => (a.AirlineName ?? "").ToUpper().Contains(text.ToUpper())).ToList();
        }

        // סינון לפי ארץ (txtCountry)
        private List<Airlines> FilterByCountry(List<Airlines> list)
        {
            string text = txtCountry.Text.Trim();

            if (text == "")
                return list;

            return list.Where(a => (a.Country ?? "").ToUpper().Contains(text.ToUpper())).ToList();
        }

        // מפעילה את שלושת הסינונים ברצף ומציגה את התוצאה
        private void ApplyFilters()
        {
            if (lstAirlines == null)   // הנתונים עוד לא נטענו
                return;

            List<Airlines> results = lstAirlines;

            results = FilterById(results);
            results = FilterByName(results);
            results = FilterByCountry(results);

            ShowAirlines(results);
        }

        // ---------- אירועי הפקדים ----------

        private void txtAirlineId_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtAirlineName_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtCountry_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // כפתור "סינון" פותח את תיבת הסינון
        private void AirlineSearch_Click(object sender, EventArgs e)
        {
            groupBox.Visible = true;
        }

        // ---------- אירועים ריקים שמחוברים ב-Designer (חובה להשאיר) ----------

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}
