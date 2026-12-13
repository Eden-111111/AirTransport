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
            con= new Connect();
        }

        private async void FrmAircrafts_Load(object sender, EventArgs e)
        {
            lstaircrafts = await con.GetAllAircrafts();
            dgvAllAircrafts.DataSource= lstaircrafts.Select(p=>new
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
        private void dgvAllAircrafts_CellContentClick(
object sender,
DataGridViewCellEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
        }
       
    }
}
