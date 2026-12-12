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
    public partial class FrmHastaDetay : Form
    {
        public FrmHastaDetay()
        {
            InitializeComponent();
            ButonStil.Uygula(this); // BUTTON STİLİ VE YAZI STİLLERİNİ MODERNLEŞTİRDİĞİMİZ KOD SATIRINA BAĞLANTI.
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void FrmHastaDetay_Load(object sender, EventArgs e)
        {
            // SQL TABLOSUNDAKİ DOKTOR BİLGİLERİNİ SEÇTİĞİMİZ KOD SATIRI.
            SqlCommand komut = new SqlCommand("Select Distinct DoktorBrans From Tbl_Doktorlar", bgl.baglanti());
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                cmbBrans.Items.Add(dr[0].ToString());
            }
            bgl.baglanti().Close();

            // SEÇİLEN SAATLERİN RENK KODU

            foreach (Control item in grpSaatler.Controls)
            {
                if (item is Button)
                {
                    item.BackColor = Color.Chartreuse;
                    item.Click += SaatButonu_Click;
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        // SQL BAĞLANTI YAPTIĞIMIZ KOD SATIRI.

        SqlBaglantisi bgl = new SqlBaglantisi();

        // TC VE SEÇİLEN SAATİ SQL EŞLEYEN KOD
        public string tc;
        string secilenSaat = "";

        // DOKTOR DETAY SAYFASINDAKİ RANDEVULARIM KISMINI AKTARAN.
        private void cmbDoktor_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaatleriGuncelle();
        }

        // DOKTOR DETAY SAYFASINDAKİ RANDEVULARIM KISMINI AKTARAN.
        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            SaatleriGuncelle();

        }

        void SaatleriGuncelle()
        {
            // SEÇİLEN SAATİN YEŞİL RENK OLMASINI KODU.
            secilenSaat = "";
            foreach (Control item in grpSaatler.Controls)
            {
                if (item is Button)
                {
                    item.BackColor = Color.Chartreuse;
                    item.Enabled = true;
                }
            }

            if (string.IsNullOrWhiteSpace(cmbDoktor.Text)) return;

            // SEÇİLEN BİLGİLERİ SQL TABLOSUNA KAYDEDİP, DOKTOR DETAY SAYFASINDAKİ RANDEVULARIM KISMINA EKLEYEN SQL BAĞLANTISI.

            SqlCommand komut = new SqlCommand("Select RandevuSaat From Tbl_Randevular Where LTRIM(RTRIM(RandevuDoktor))=@p1 and LTRIM(RTRIM(RandevuTarih))=@p2", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", cmbDoktor.Text.Trim());
            komut.Parameters.AddWithValue("@p2", dtpTarih.Value.ToString("dd.MM.yyyy"));
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                // SEÇİLEN SAATİN KIRMIZI RENK OLMASINI KODU.
                string doluSaat = dr[0].ToString().Trim();
                foreach (Control item in grpSaatler.Controls)
                {
                    if (item is Button && item.Text.Trim() == doluSaat)
                    {
                        item.BackColor = Color.Crimson;
                        item.Enabled = false;
                    }
                }
            }
            bgl.baglanti().Close();
        }

        private void SaatButonu_Click(object sender, EventArgs e)
        {
            // SEÇİLEN SAATİN TIKLANDIĞINDA KIRMIZI RENK OLMASI KODU.
            Button tiklanan = (Button)sender;
            secilenSaat = tiklanan.Text.Trim();

            foreach (Control item in grpSaatler.Controls)
            {
                if (item is Button && item.Enabled)
                {
                    item.BackColor = Color.Chartreuse;
                }
            }
            tiklanan.BackColor = Color.Crimson;
        }

        private void btnRandevuAl_Click(object sender, EventArgs e)
        {
            // BRANŞ DOKTOR SAAT SEÇME KODU.
            if (cmbBrans.Text == "" || cmbDoktor.Text ==  "" || secilenSaat == "")

                // UYARI MESAJI.
            {
                MessageBox.Show("Lütfen klinik, doktor ve boş bir saat seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // HASTA DETAY FORMUNDA GİRİLEN VERİLERİ RANDEVU ONAY FORMUNDA GOZUKMESİ
            FrmRandevuOnay fr = new FrmRandevuOnay();
            fr.klinik = cmbBrans.Text;
            fr.doktor = cmbDoktor.Text;
            fr.tarih = dtpTarih.Value.ToString("dd.MM.yyyy");
            fr.saat = secilenSaat;
            fr.tc = tc;
            fr.ShowDialog();

            // RANDEVU ONAYLANDIKTAN SONRA SEÖİLEN SAATİN KIRMIZI OLMASI 

            if (fr.randevuOnaylandiMi == true)
            {
                foreach (Control item in grpSaatler.Controls)
                {
                    if (item is Button && item.Text.Trim() == secilenSaat)
                    {
                        item.BackColor = Color.Crimson;
                        item.Enabled = false;
                    }
                }
                secilenSaat = "";
            }
            else
            {
                foreach (Control item in grpSaatler.Controls)
                {
                    if (item is Button && item.Enabled)
                    {
                        item.BackColor = Color.Chartreuse;
                    }
                }
                secilenSaat = "";
            }
        }

        // Branş seçilince ilgili doktorları listeler ve saatleri güncelleyen kod
        private void cmbBrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Önceki doktor ve saat seçimlerini sıfırla
            cmbDoktor.Items.Clear();
            cmbDoktor.Text = "";
            secilenSaat = "";

            if (string.IsNullOrWhiteSpace(cmbBrans.Text)) return;

            // Seçilen branşa ait doktorların ad-soyadını çek

            SqlCommand komut = new SqlCommand(
                "Select DoktorAd + ' ' + DoktorSoyad From Tbl_Doktorlar Where LTRIM(RTRIM(DoktorBrans))=@p1",
                bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", cmbBrans.Text.Trim());

            // Gelen doktorları ComboBox'a ekleyen kod
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                cmbDoktor.Items.Add(dr[0].ToString().Trim());
            }
            bgl.baglanti().Close();

            SaatleriGuncelle();
        }

        // Ana giriş ekranına (Form1) dönen kod.
        private void btnGeriGel_Click(object sender, EventArgs e)
        {
            Form1 fr = new Form1();
            fr.Show();
            this.Close();
        }
    }
}
