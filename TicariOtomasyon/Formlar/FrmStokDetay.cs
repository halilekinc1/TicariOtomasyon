using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace TicariOtomasyon.Formlar
{
    public partial class FrmStokDetay : Form
    {
        public FrmStokDetay()
        {
            InitializeComponent();
        }
        public string ad;

        sqlbaglantisi bgl = new sqlbaglantisi();
        private void FrmStokDetay_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From TBLURUNLER where UrunAd=@p1", bgl.baglantı());
            da.SelectCommand.Parameters.AddWithValue("@p1", ad);
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
    }
}
