using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HastaneOtomosyanu
{
    public partial class Form1 : Form
    {
        SqlBaglantisi bgl = new SqlBaglantisi();  // SQL BAĞLANTI YAPTIĞIMIZ KOD SATIRI.
        public Form1()
        {
            InitializeComponent();
            ButonStil.Uygula(this);     // BUTTON STİLİ VE YAZI STİLLERİNİ MODERNLEŞTİRDİĞİMİZ KOD SATIRINA BAĞLANTI.
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnHastaGiris_Click(object sender, EventArgs e)
        {
              // SQL BİLGİLERİ HASTA TABLOSUYLA BAĞLADIĞIMIZ KOD SATIRI.
            SqlCommand komut = new SqlCommand("Select * From Tbl_Hastalar Where HastaTC=@p1 and HastaSifre=@p2", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", txtHastaTc.Text);
            komut.Parameters.AddWithValue("@p2", txtHastaSifre.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                // BUTTONLARA BASILDIĞINDA FORM GİZLEME.
                FrmHastaDetay fr = new FrmHastaDetay();
                fr.tc = txtHastaTc.Text.Trim(); // TC'Yİ HASTA DETAY FORMUNA GÖNDERİR
                fr.Show();
                this.Hide();
            }
            else
            {
                // TC VE ŞİFREDEKİ UYARI MESAJLARI
                MessageBox.Show("Hatalı Hasta T.C. veya Şifre!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            bgl.baglanti().Close();
        }


        private void btnKayıtOl_Click(object sender, EventArgs e)
        {
            // KAYIT FORMUNA GEÇİŞ KODU.
            frmHastaKayitt fr = new frmHastaKayitt();
            fr.Show();
            this.Hide();
        }

        private void btnDoktorGiris_Click(object sender, EventArgs e)
        {
            // SQL BİLGİLERİ DOKTOR TABLOSUYLA BAĞLADIĞIMIZ KOD SATIRI.
            SqlCommand komut = new SqlCommand("Select * From Tbl_Doktorlar Where DoktorTC=@p1 and DoktorSifre=@p2", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", txtDoktorTc.Text);
            komut.Parameters.AddWithValue("@p2", txtDoktorSifre.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                // DOKTORDETAY FORMUNA GEÇİŞ KODU.
                FrmDoktorDetay fr = new FrmDoktorDetay();
                fr.tc = txtDoktorTc.Text; // TC'Yİ DOKTOR DETAY FORMUNA GÖNDERİR
                fr.Show();
                this.Hide();
            }
            else
            {
                // TC VE ŞİFREDEKİ UYARI MESAJLARI
                MessageBox.Show("Hatalı TC veya Şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            bgl.baglanti().Close();
        }
    }
}
