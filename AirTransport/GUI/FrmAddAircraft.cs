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
    public partial class FrmAddAircraft : Form
    {
        Aircraft a;
        public FrmAddAircraft()
        {
            InitializeComponent();
            a= new Aircraft();
        }

        //פעולה שבודקת האם כל הנתונים תקינים
        public bool Check()
        {
            errorProvider1.Clear();
            bool b = true;
            //בדיקת מספר מטוס 
            if (txtAircraftId.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtAircraftId, "לא הקשת מספר מטוס");
            }
            else
            if (validation.IsNumber(txtAircraftId.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtAircraftId, "מכיל רק מספרים");
            }
            //בדיקת מספר חברת תעופה
            if (txtAirlineId.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtAirlineId, "לא הקשת מספר חברת תעופה");
            }
            else
            if (validation.IsNumber(txtAirlineId.Text) == false)
            {
                b= false;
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
                b= false;
                errorProvider1.SetError(txtSeats, "לא הזנת מספר מושבים");
            }
         else
                if(validation.IsNumber(txtSeats.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtSeats, "שדה זה מכיל רק מספרים");
            }

            return b;
        }
        private void btnAddAircraft_Click(object sender, EventArgs e)
        {
            if (Check())
            {
                a.AircraftId = int.Parse(txtAircraftId.Text);
                a.AirlineId= int.Parse(txtAirlineId.Text);
                a.Model=txtModel.Text;
                a.SeatCapacity= int.Parse(txtSeats.Text);
                MessageBox.Show("המטוס נוסף בהצלחה");
            }

           
        }

        private void txtAirlineId_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmAddAircraft_Load(object sender, EventArgs e)
        {

        }
    }
}
