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
    public partial class FrmAdmin : Form
    {
        public FrmAdmin()
        {
            InitializeComponent();
        }
        sqlbaglantisi bgl = new sqlbaglantisi();
        private void FrmAdmin_Load(object sender, EventArgs e)
        {

        }

        private void BtnGirisYap_MouseHover(object sender, EventArgs e)
        {
            BtnGirisYap.BackColor = Color.Red;
        }

        private void BtnGirisYap_MouseLeave(object sender, EventArgs e)
        {
            BtnGirisYap.BackColor = Color.LightSeaGreen;
        }

        private void BtnGirisYap_Click(object sender, EventArgs e)
        {
            string stored;
            using (var baglanti = bgl.baglantı())
            {
                using (var komut = new SqlCommand("Select Sifre From TBLADMIN where KullaniciAd=@p1", baglanti))
                {
                    komut.Parameters.AddWithValue("@p1", TxtKullaniciAd.Text);
                    stored = komut.ExecuteScalar() as string;
                }

                if (stored != null && PasswordHasher.Verify(TxtSifre.Text, stored))
                {
                    if (!PasswordHasher.IsHashed(stored))
                    {
                        // Upgrade legacy plain-text password; skipped if the column is too narrow (see Database/ script).
                        try
                        {
                            using (var up = new SqlCommand("update TBLADMIN set Sifre=@p2 where KullaniciAd=@p1", baglanti))
                            {
                                up.Parameters.AddWithValue("@p1", TxtKullaniciAd.Text);
                                up.Parameters.AddWithValue("@p2", PasswordHasher.Hash(TxtSifre.Text));
                                up.ExecuteNonQuery();
                            }
                        }
                        catch (SqlException) { }
                    }
                    DialogResult = DialogResult.OK;
                    return;
                }
            }
            MessageBox.Show("Hatalı Kullanıcı Adı ya da Şifre", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
