using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HastaneOtomosyanu
{
    public partial class frmHastaKayitt : Form
    {

        SqlBaglantisi bgl = new SqlBaglantisi();  // SQL BAĞLANTI YAPTIĞIMIZ KOD SATIRI.
        public frmHastaKayitt()
        {
            InitializeComponent();
            ButonStil.Uygula(this); // BUTTON STİLİ VE YAZI STİLLERİNİ MODERNLEŞTİRDİĞİMİZ KOD SATIRINA BAĞLANTI
        }

        private void btnKayıtYap_Click(object sender, EventArgs e)
        {
            // KULLANICIDAN AD SOYAD TC ŞİFRE İSTEDİĞİMİZ KOD SATIRI.
            if (txtAd.Text == "" || txtSoyad.Text == "" || txtTc.Text == "" || txtSifre.Text == "")
            {
                // UYARI MESAJ KISMI.
                MessageBox.Show("Lütfen zorunlu alanları doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // GİRİLEN VERİLERİ SQL KAYDEDEN KOD BLOĞU.
            System.Data.SqlClient.SqlCommand komut = new System.Data.SqlClient.SqlCommand("INSERT INTO Tbl_Hastalar (HastaAd, HastaSoyad, HastaTC, HastaTelefon, HastaSifre, HastaCinsiyet) VALUES (@p1, @p2, @p3, @p4, @p5, @p6)", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", txtAd.Text);
            komut.Parameters.AddWithValue("@p2", txtSoyad.Text);
            komut.Parameters.AddWithValue("@p3", txtTc.Text);
            komut.Parameters.AddWithValue("@p4", mskTelefon.Text);
            komut.Parameters.AddWithValue("@p5", txtSifre.Text);
            komut.Parameters.AddWithValue("@p6", cmbCinsiyet.Text);

            komut.ExecuteNonQuery();
            bgl.baglanti().Close();

            // BİLGİ MESAJI.
            MessageBox.Show("Kaydınız başarıyla gerçekleşmiştir. Şifreniz: " + txtSifre.Text, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void frmHastaKayitt_Load(object sender, EventArgs e)
        {

        }

        private void btnKayitGeriGel_Click(object sender, EventArgs e)
        {
            // FORM 1 GERİ GELME KODU.
            Form1 fr = new Form1();
            fr.Show();
            this.Close();
        }
    }
}
