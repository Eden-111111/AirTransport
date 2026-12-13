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
            bool b = true;
            if (txtAircraftId.Text == "")
            {
                return b;
                
            }
        }
        private void btnAddAircraft_Click(object sender, EventArgs e)
        {

           
        }

        private void txtAirlineId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
