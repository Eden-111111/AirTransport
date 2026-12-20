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
    public partial class FrmTerminals : Form
    {
        Connect con;
        List<Terminals> lstTerminals;

        public FrmTerminals()
        {
            InitializeComponent();
            con = new Connect();

            // חיבור כפתור החיפוש ללא צורך בשינוי קובץ ה-Designer
            button1.Click += button1_Click;
        }

        private async void FrmTerminals_Load(object sender, EventArgs e)
        {
            lstTerminals = await con.GetAllTerminals();
            ShowTerminals(lstTerminals);
        }

        // מציג רשימת טרמינלים בטבלה
        private void ShowTerminals(List<Terminals> list)
        {
            dgvAllTerminals.DataSource = list.Select(p => new
            {
                p.TerminalId,
                p.AirportId,
            }).ToList();

            dgvAllTerminals.Columns[0].HeaderText = "מספר טרמינל";
            dgvAllTerminals.Columns[0].Width = 80;

            dgvAllTerminals.Columns[1].HeaderText = "מספר שדה תעופה";
            dgvAllTerminals.Columns[1].Width = 100;
        }

        // סינון לפי השדות שמולאו. שדה ריק לא משפיע על הסינון
        private void button1_Click(object sender, EventArgs e)
        {
            if (lstTerminals == null)
                return;

            string terminalId = txtTerminalId.Text.Trim();
            string airportId = txtAirportId.Text.Trim();

            var filtered = lstTerminals.Where(p =>
                (terminalId == "" || p.TerminalId.ToString().Contains(terminalId)) &&
                (airportId == "" || p.AirportId.ToString().Contains(airportId))
            ).ToList();

            ShowTerminals(filtered);
        }

        // מטפלי אירועים ריקים שה-Designer מפנה אליהם
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}