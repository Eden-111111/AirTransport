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
    public partial class FrmBaggage : Form
    {
        Connect con;
        List<Baggage> lstBaggages;
        public FrmBaggage()
        {
            InitializeComponent();
            con = new Connect();
        }

        private async void FrmBaggage_Load(object sender, EventArgs e)
        {
            lstBaggages = await con.GetAllBaggage();
            dgvAllBaggage.DataSource = lstBaggages.Select(p => new
            {
                p.BaggageId,
                p.BookingId,
                p.Status,
                p.BaggageType,
                p.BaggageTag,
                p.Weight,
            }).ToList();
            dgvAllBaggage.Columns[0].HeaderText = "מספר המטען";
            dgvAllBaggage.Columns[1].HeaderText = "מספר הזמנה";
            dgvAllBaggage.Columns[2].HeaderText = "סטטוס";
            dgvAllBaggage.Columns[3].HeaderText = "סוג המטען";
            dgvAllBaggage.Columns[4].HeaderText = "מספר תג כבודה";
            dgvAllBaggage.Columns[5].HeaderText = "משקל הכבודה";
            dgvAllBaggage.Columns[0].Width =75;
            dgvAllBaggage.Columns[1].Width = 75;
            dgvAllBaggage.Columns[2].Width = 50;
            dgvAllBaggage.Columns[4].Width = 50;
            dgvAllBaggage.Columns[5].Width = 50;
        }
    }
}
