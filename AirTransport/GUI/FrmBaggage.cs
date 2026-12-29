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
    public partial class FrmBaggage : Form
    {
        Connect con;
        List<Baggage> lstBaggages;

        public FrmBaggage()
        {
            InitializeComponent();
            con = new Connect();

            // תיבת הסינון מוסתרת עד לחיצה על הכפתור
            groupBox1.Visible = false;

            // חיבור אירועים שלא מחוברים ב-Designer
            // (txtBaggageTag כבר מחובר שם ל-textBox2_TextChanged)
            btnSearch.Click += btnSearch_Click;
            txtId.TextChanged += txtId_TextChanged;
            txtOrder.TextChanged += txtOrder_TextChanged;
            txtWeight.TextChanged += txtWeight_TextChanged;
            txtBaggageType.TextChanged += txtBaggageType_TextChanged;
        }

        private async void FrmBaggage_Load(object sender, EventArgs e)
        {
            lstBaggages = await con.GetAllBaggage();
            ShowBaggage(lstBaggages);
        }

        // מציגה בטבלה את הרשימה שהיא מקבלת
        private void ShowBaggage(List<Baggage> list)
        {
            dgvAllBaggage.DataSource = list.Select(p => new
            {
                p.BaggageId,
                p.BookingId,
                p.Status,
                p.BaggageType,
                p.BaggageTag,
                p.Weight,
            }).ToList();

            dgvAllBaggage.Columns[0].HeaderText = "מספר המטען";
            dgvAllBaggage.Columns[1].HeaderText = "מספר הזמנה";
            dgvAllBaggage.Columns[2].HeaderText = "סטטוס";
            dgvAllBaggage.Columns[3].HeaderText = "סוג המטען";
            dgvAllBaggage.Columns[4].HeaderText = "מספר תג כבודה";
            dgvAllBaggage.Columns[5].HeaderText = "משקל הכבודה";
            dgvAllBaggage.Columns[0].Width = 75;
            dgvAllBaggage.Columns[1].Width = 75;
            dgvAllBaggage.Columns[2].Width = 50;
            dgvAllBaggage.Columns[4].Width = 50;
            dgvAllBaggage.Columns[5].Width = 50;
        }

        // ---------- פעולות סינון, אחת לכל פקד ----------
        // Convert.ToString עובדת על כל סוג נתונים ולא קורסת על null

        // סינון לפי מספר מטען (txtId)
        private List<Baggage> FilterById(List<Baggage> list)
        {
            string text = txtId.Text.Trim();

            if (text == "")
                return list;   // השדה ריק, אין סינון

            return list.Where(b => Convert.ToString(b.BaggageId).StartsWith(text)).ToList();
        }

        // סינון לפי מספר הזמנה (txtOrder)
        private List<Baggage> FilterByOrder(List<Baggage> list)
        {
            string text = txtOrder.Text.Trim();

            if (text == "")
                return list;

            return list.Where(b => Convert.ToString(b.BookingId).StartsWith(text)).ToList();
        }

        // סינון לפי מספר תג כבודה (txtBaggageTag)
        private List<Baggage> FilterByTag(List<Baggage> list)
        {
            string text = txtBaggageTag.Text.Trim();

            if (text == "")
                return list;

            return list.Where(b => Convert.ToString(b.BaggageTag).ToUpper().Contains(text.ToUpper())).ToList();
        }

        // סינון לפי משקל (txtWeight)
        private List<Baggage> FilterByWeight(List<Baggage> list)
        {
            string text = txtWeight.Text.Trim();

            if (text == "")
                return list;

            return list.Where(b => Convert.ToString(b.Weight).StartsWith(text)).ToList();
        }

        // סינון לפי סוג מטען (txtBaggageType)
        private List<Baggage> FilterByType(List<Baggage> list)
        {
            string text = txtBaggageType.Text.Trim();

            if (text == "")
                return list;

            return list.Where(b => Convert.ToString(b.BaggageType).ToUpper().Contains(text.ToUpper())).ToList();
        }

        // מפעילה את חמשת הסינונים ברצף ומציגה את התוצאה
        private void ApplyFilters()
        {
            if (lstBaggages == null)   // הנתונים עוד לא נטענו
                return;

            List<Baggage> results = lstBaggages;

            results = FilterById(results);
            results = FilterByOrder(results);
            results = FilterByTag(results);
            results = FilterByWeight(results);
            results = FilterByType(results);

            ShowBaggage(results);
        }

        // ---------- אירועי הפקדים ----------

        private void txtId_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtOrder_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // txtBaggageTag (מחובר ב-Designer לשם הזה)
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtWeight_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtBaggageType_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // כפתור "סינון" פותח את תיבת הסינון
        private void btnSearch_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
        }

        // ---------- אירועים ריקים שמחוברים ב-Designer (חובה להשאיר) ----------

        private void dgvAllBaggage_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
