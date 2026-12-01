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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AirTransport.GUI
{
    public partial class FrmAirlines : Form
    {
        Connect con;
        List<Airlines>lstAirlines;
        public FrmAirlines()
        {
            InitializeComponent();
            con = new Connect();
        }

        private async void FrmAirlines_Load(object sender, EventArgs e)
        {
            lstAirlines = await con.GetAllAirlines();
            dgvAllAirlines.DataSource = lstAirlines.Select(p => new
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
       

    }

}
