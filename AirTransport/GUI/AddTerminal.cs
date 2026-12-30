using AirTransport.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AirTransport.GUI
{
    public partial class AddTerminal : Form
    {
        Connect con = new Connect();
        List<Terminals> lstTerminals;
        List<Airports> lstAirports;

        public AddTerminal()
        {
            InitializeComponent();
            button1.Click -= button1_Click; // מונע חיבור כפול
            button1.Click += button1_Click;
        }

        private async void AddTerminal_Load(object sender, EventArgs e)
        {
            txtTerminalId.ReadOnly = true;
            checkBoxStatus.Checked = true;
            await LoadData();
        }

        // טעינת הנתונים והצגת מספר הטרמינל הבא
        private async System.Threading.Tasks.Task LoadData()
        {
            button1.Enabled = false;
            try
            {
                lstAirports = await con.GetAllAirports();
                lstTerminals = await con.GetAllTerminals();

                if (lstAirports == null || lstTerminals == null)
                    return;

                if (lstTerminals.Count == 0)
                    txtTerminalId.Text = "1";
                else
                    txtTerminalId.Text = (lstTerminals.Max(x => x.TerminalId) + 1).ToString();

                button1.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("אין תקשורת עם השרת: " + ex.Message);
            }
        }

        public bool Check()
        {
            errorProvider1.Clear();
            int airportId;

            if (!int.TryParse(txtAirportId.Text, out airportId))
            {
                errorProvider1.SetError(txtAirportId, "יש להזין מספר שדה תעופה");
                return false;
            }
            if (!lstAirports.Any(x => x.AirportId == airportId))
            {
                errorProvider1.SetError(txtAirportId, "שדה תעופה זה לא קיים");
                return false;
            }
            return true;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (!Check())
                return;

            Terminals t = new Terminals();
            t.TerminalId = 0; // המאגר נותן את המספר
            t.AirportId = int.Parse(txtAirportId.Text);
            t.Status = checkBoxStatus.Checked;

            button1.Enabled = false;
            try
            {
                if (await con.AddTerminal(t))
                    txtAirportId.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ההוספה נכשלה: " + ex.Message);
            }
            await LoadData(); // המספר הבא
        }
    }
}