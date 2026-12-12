using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomosyanu
{
    public partial class FrmRandevuOnay : Form
    {
        public FrmRandevuOnay()
        {
            InitializeComponent();
            ButonStil.Uygula(this); // BUTTON STİLİ VE YAZI STİLLERİNİ MODERNLEŞTİRDİĞİMİZ KOD SATIRINA BAĞLANTI.
        }

        // SQL BAĞLANTI YAPTIĞIMIZ KOD SATIRI.
        SqlBaglantisi bgl = new SqlBaglantisi();

        // SQL TABLOSUNDAN ALDIĞI BİLGİLER

        public string klinik, doktor, tarih, saat, tc;
        public bool randevuOnaylandiMi = false;

        private void btnOnayla_Click_1(object sender, EventArgs e)
        {
            // SQL BİLGİLERİ RANDEVU TABLOSUYLA BAĞLADIĞIMIZ KOD SATIRI.
            SqlCommand komut = new SqlCommand("Insert Into Tbl_Randevular (RandevuTarih, RandevuSaat, RandevuBrans, RandevuDoktor, RandevuDurum, HastaTC) values (@p1, @p2, @p3, @p4, 1, @p5)", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", tarih);
            komut.Parameters.AddWithValue("@p2", saat);
            komut.Parameters.AddWithValue("@p3", klinik);
            komut.Parameters.AddWithValue("@p4", doktor);

            if (string.IsNullOrWhiteSpace(tc))
            {
                // TC UYARI MESAJI
                MessageBox.Show("Hasta T.C. bilgisi bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // RANDEVUYU VERİ TABANINA KAYDEDEN KOD.
            komut.Parameters.AddWithValue("@p5", tc.Trim());
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();

            // BİLGİ MESAJI VEREN KOD.
            MessageBox.Show("Randevunuz onaylanmıştır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // RANDEVU ONAY DURUMUNA GÖRE RANDEVU ONAY FORMUNU KAPATAN KOD.
            randevuOnaylandiMi = true;
            this.Close();
        }

        private void btnİptal_Click(object sender, EventArgs e)
        {
            // İptal butonuna basılınca işlemi iptal edip pencereyi kapatan kod.
            randevuOnaylandiMi = false;
            this.Close();
        }

        private void FrmRandevuOnay_Load(object sender, EventArgs e)
        {
            // Form açıldığında seçilen randevu özet bilgilerini etiketlere yazan kod.
            lblKlinik.Text = "Klinik: " + klinik;
            lblDoktor.Text = "Doktor: " + doktor;
            lblTarih.Text = "Tarih: " + tarih;
            lblSaat.Text = "Saat: " + saat;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        
    }
    
}