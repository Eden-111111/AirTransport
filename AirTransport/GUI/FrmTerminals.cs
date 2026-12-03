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
        }

        private async void FrmTerminals_Load(object sender, EventArgs e)
        {
            lstTerminals = await con.GetAllTerminals();
            dgvAllTerminals.DataSource=lstTerminals.Select(p => new
            {
                p.TerminalId,
                p.AirportId,
            }).ToList();
            dgvAllTerminals.Columns[0].HeaderText = "מספר טרמינל";
            dgvAllTerminals.Columns[0].Width = 80;

            dgvAllTerminals.Columns[1].HeaderText = "מספר שדה תעופה";
            dgvAllTerminals.Columns[1].Width = 100;
        }
    }
}
