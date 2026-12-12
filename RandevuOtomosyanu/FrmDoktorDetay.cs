using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomosyanu
{
    public partial class FrmDoktorDetay : Form
    {
        public FrmDoktorDetay()
        {
            InitializeComponent();
            ButonStil.Uygula(this); // BUTTON STİLİ VE YAZI STİLLERİNİ MODERNLEŞTİRDİĞİMİZ KOD SATIRINA BAĞLANTI.
        }
        // SQL BAĞLANTI YAPTIĞIMIZ KOD SATIRI.
        SqlBaglantisi bgl = new SqlBaglantisi();

        // Form1'den gelecek Doktor TC bilgisi
        public string tc;

private void FrmDoktorDetay_Load_1(object sender, EventArgs e)
        {
            lblDoktorTc.Text = tc;

            //  Doktorun Ad ve Soyadını SQL den alıp eşleştiren kod.
            SqlCommand komut = new SqlCommand("Select DoktorAd, DoktorSoyad, DoktorBrans From Tbl_Doktorlar Where DoktorTC=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", lblDoktorTc.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                lblDoktorAdSoyad.Text = dr[0] + " " + dr[1];
                lblBrans.Text = dr[2].ToString();
            }
            bgl.baglanti().Close();

            //  Sadece Bu Doktora Ait Randevuları SQL Tabloya göre eşleştirmesi.
            
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(
                "Select r.RandevuTarih as 'Tarih', r.RandevuSaat as 'Saat', r.RandevuBrans as 'Klinik', " +
                "(h.HastaAd + ' ' + h.HastaSoyad) as 'Hasta Ad Soyad', r.HastaTC as 'Hasta TC' " +
                "From Tbl_Randevular r Left Join Tbl_Hastalar h On r.HastaTC = h.HastaTC " +
                "Where LTRIM(RTRIM(r.RandevuDoktor)) = @p1",
                bgl.baglanti());
            da.SelectCommand.Parameters.AddWithValue("@p1", lblDoktorAdSoyad.Text.Trim());
            da.Fill(dt);
            dgvRandevular.DataSource = dt;
            lblToplamR.Text = dt.Rows.Count.ToString();
        }
        private void btnCikis_Click_1(object sender, EventArgs e)
        {
            // DOKOTORGİRİŞ FORMUNDAN FORM1 DÖNMESİ.
            Form1 fr = new Form1();
            fr.Show();
            this.Hide();
        }

        private void dgvRandevular_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}



    





