using System;

using System.Data;

using System.Data.SqlClient;

using System.Drawing;

using System.Windows.Forms;



namespace HOTELPRO2

{

    public partial class FrmAnasayfa : Form

    {

        public string aktifKullaniciAdi;



        public FrmAnasayfa()

        {

            InitializeComponent();

        }



        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True");



        private void FrmAnasayfa_Load(object sender, EventArgs e)


        {
            dataGridViewRezervasyon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRezervasyon.MultiSelect = false;

            try

            {

                if (!string.IsNullOrEmpty(aktifKullaniciAdi))

                {

                    lblHosgeldiniz.Text = "Aktif Kullanıcı: " + aktifKullaniciAdi;

                }

                else

                {

                    lblHosgeldiniz.Text = "Aktif Kullanıcı: Admin";

                }



                lblTarih.Text = "Tarih: " + DateTime.Now.ToShortDateString();



                baglanti.Open();



                SqlCommand komutBos = new SqlCommand("SELECT COUNT(*) FROM Odalar WHERE Durum = N'Boş'", baglanti);

                int bosOda = (int)komutBos.ExecuteScalar();

                lblBosOda.ForeColor = Color.SeaGreen;

                lblBosOda.Text = "Boş Oda: " + bosOda;



                SqlCommand komutDolu = new SqlCommand("SELECT COUNT(*) FROM Odalar WHERE Durum = N'Dolu'", baglanti);

                int doluOda = (int)komutDolu.ExecuteScalar();

                lblDoluOda.ForeColor = Color.Crimson;

                lblDoluOda.Text = "Dolu Oda: " + doluOda;



                SqlCommand komutTemizlik = new SqlCommand("SELECT COUNT(*) FROM Odalar WHERE Durum IN (N'Temizlik', N'Temizlikte')", baglanti);

                int temizlikOda = (int)komutTemizlik.ExecuteScalar();

                lblTemizlik.ForeColor = Color.DodgerBlue;

                lblTemizlik.Text = "Temizlik: " + temizlikOda;



                SqlCommand komutBakim = new SqlCommand("SELECT COUNT(*) FROM Odalar WHERE Durum IN (N'Bakım', N'Bakımda')", baglanti);

                int bakimOda = (int)komutBakim.ExecuteScalar();

                lblBakim.ForeColor = Color.DarkOrange;

                lblBakim.Text = "Bakım: " + bakimOda;



                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Rezervasyonlar", baglanti);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridViewRezervasyon.DataSource = dt;

            }

            catch (Exception ex)

            {

                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            finally

            {

                if (baglanti.State == ConnectionState.Open) baglanti.Close();

            }

        }



        private void btnOdaYonetimi_Click(object sender, EventArgs e)

        {

            FrmOdayönetimi frmOda = new FrmOdayönetimi();

            frmOda.Show();

            this.Hide();

        }



        private void btnMusteriKayitlari_Click(object sender, EventArgs e)

        {

            FrmMüşterikayıtları frmMusteri = new FrmMüşterikayıtları();

            frmMusteri.Show();

            this.Hide();

        }



        private void btnRezervasyonlar_Click(object sender, EventArgs e)

        {

            FrmRezervasyon frmRez = new FrmRezervasyon();

            frmRez.Show();

            this.Hide();

        }



        private void btnKonaklama_Click(object sender, EventArgs e)

        {

            FrmKonaklama frmKonaklama = new FrmKonaklama();

            frmKonaklama.Show();

            this.Hide();

        }



        private void btnOdeme_Click(object sender, EventArgs e)

        {

            FrmOdemeler frmOdeme = new FrmOdemeler();

            frmOdeme.Show();

            this.Hide();

        }



        private void btnRaporlar_Click(object sender, EventArgs e)

        {

            FrmRaporlar frmRapor = new FrmRaporlar();

            frmRapor.Show();

            this.Hide();

        }



        private void btnCikis_Click(object sender, EventArgs e)

        {

            DialogResult secim = MessageBox.Show("Çıkmak istediğinizden emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secim == DialogResult.Yes)

            {

                Application.Exit();

            }

        }

    }

}