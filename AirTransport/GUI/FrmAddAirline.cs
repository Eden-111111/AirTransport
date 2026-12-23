using AirTransport.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AirTransport.GUI
{
    public partial class FrmAddAirline : Form
    {
        Connect con;
        List<Airlines> lstAirlines;

        public FrmAddAirline()
        {
            InitializeComponent();
            con = new Connect();

            button1.Click -= button1_Click;
            button1.Click += button1_Click;
        }

        private async void FrmAddAirline_Load(object sender, EventArgs e)
        {
            errorProvider1.SetIconAlignment(txtName, ErrorIconAlignment.MiddleLeft);
            errorProvider1.SetIconAlignment(txtCountry, ErrorIconAlignment.MiddleLeft);

            button1.Enabled = false;//עד שהמספר נטען
            await ShowNextId();
        }

        // מציג את מספר החברה הבא
        private async System.Threading.Tasks.Task ShowNextId()
        {
            lstAirlines = await con.GetAllAirlines();
            if (lstAirlines == null)
                return;

            if (lstAirlines.Count == 0)
                label5.Text = "1";
            else
                label5.Text = (lstAirlines.Max(x => x.AirlineId) + 1).ToString();

            button1.Enabled = true;
        }

        private bool CheckFields()
        {
            bool b = true;
            errorProvider1.Clear();

            if (!validation.IsValidName(txtName.Text))
            {
                errorProvider1.SetError(txtName, "שם חברה לא תקין");
                b = false;
            }

            if (!validation.IsValidName(txtCountry.Text))
            {
                errorProvider1.SetError(txtCountry, "שם ארץ לא תקין");
                b = false;
            }

            return b;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (!CheckFields())
                return;

            button1.Enabled = false;//מונע לחיצה כפולה

            Airlines a = new Airlines
            {
                AirlineName = txtName.Text.Trim(),
                Country = txtCountry.Text.Trim(),
                Status = true
            };

            if (await con.AddAirline(a))
            {
                MessageBox.Show("החברה נוספה בהצלחה");
                txtName.Clear();
                txtCountry.Clear();
                await ShowNextId();
            }
            else
            {
                MessageBox.Show("ההוספה נכשלה");
                button1.Enabled = true;
            }
        }
    }
}
