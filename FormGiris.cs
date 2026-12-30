using System;

using System.Data.SqlClient;

using System.Windows.Forms;



namespace HOTELPRO2

{

    public partial class FrmGiris : Form

    {

        public FrmGiris()

        {

            InitializeComponent();

        }




        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True");



        private void btnGiris_Click(object sender, EventArgs e)

        {

            try

            {

                baglanti.Open();




                SqlCommand komut = new SqlCommand("SELECT * FROM Kullanicilar WHERE KullaniciAdi = @p1 AND Sifre = @p2", baglanti);

                komut.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text);

                komut.Parameters.AddWithValue("@p2", txtSifre.Text);



                SqlDataReader reader = komut.ExecuteReader();



                if (reader.Read())

                {

                    string gelenKullanici = txtKullaniciAdi.Text;



                    MessageBox.Show("Hoş Geldiniz, " + gelenKullanici, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);



                    FrmAnasayfa anaSayfa = new FrmAnasayfa();

                    anaSayfa.aktifKullaniciAdi = gelenKullanici;

                    anaSayfa.Show();

                    this.Hide();

                }

                else

                {


                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    txtSifre.Clear();

                    txtKullaniciAdi.Focus();

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            finally

            {

                baglanti.Close();

            }

        }



        private void panel1_Paint(object sender, PaintEventArgs e)

        {



        }

    }

}