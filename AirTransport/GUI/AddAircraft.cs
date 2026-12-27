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
    public partial class AddAircraft : Form
    {
        Connect con = new Connect();
        List<Aircraft> lstAircrafts;
        Aircraft a;

        public AddAircraft()
        {
            InitializeComponent();
            a = new Aircraft();
        }

        private async void FrmAddAircraft_Load(object sender, EventArgs e)
        {
            btnAddAircraft.Enabled = false; // עד שהמספר נטען
            await ShowNextId();
        }

        private async System.Threading.Tasks.Task ShowNextId()
        {
            lstAircrafts = await con.GetAllAircrafts();
            if (lstAircrafts == null)
                return;

            if (lstAircrafts.Count == 0)
                label6.Text = "1";
            else
                label6.Text = (lstAircrafts.Max(x => x.AircraftId) + 1).ToString();

            btnAddAircraft.Enabled = true;
        }

        //פעולה שבודקת האם כל הנתונים תקינים
        public bool Check()
        {
            errorProvider1.Clear();
            bool b = true;

            //בדיקת מספר חברת תעופה
            if (txtAirlineId.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtAirlineId, "לא הקשת מספר חברת תעופה");
            }
            else if (validation.IsNumber(txtAirlineId.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtAirlineId, "מכיל רק מספרים");
            }

            //בדיקת מודל
            if (validation.IsValidAircraftModel(txtModel.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtModel, "מודל שגוי");
            }

            //בדיקת מושבים
            if (txtSeats.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtSeats, "לא הזנת מספר מושבים");
            }
            else if (validation.IsNumber(txtSeats.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtSeats, "שדה זה מכיל רק מספרים");
            }

            return b;
        }

        private async void btnAddAircraft_Click(object sender, EventArgs e)
        {
            if (Check())
            {
                a.AirlineId = int.Parse(txtAirlineId.Text);
                a.Model = txtModel.Text;
                a.SeatCapacity = int.Parse(txtSeats.Text);

                btnAddAircraft.Enabled = false; // מונע לחיצה כפולה
                await con.AddAircraft(a); // שליחה לשרת, כולל הודעת הצלחה או כישלון
                await ShowNextId(); // עדכון המספר הבא
            }
        }

        private void txtAirlineId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}