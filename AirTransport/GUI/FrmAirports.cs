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
    public partial class FrmAirports : Form
    {
        Connect con;
        List<Airports> lstAirports;
        public FrmAirports()
        {
            InitializeComponent();
            con = new Connect();
        }

        private async void FrmAirports_Load(object sender, EventArgs e)
        {
            lstAirports = await con.GetAllAirports();
            dgvAllAirports.DataSource = lstAirports.Select(p => new
            {
                p.AirportId,
                p.AirportName,
                p.Country,
                p.Region,
                p.City,

            }).ToList();

        }
    }
}
