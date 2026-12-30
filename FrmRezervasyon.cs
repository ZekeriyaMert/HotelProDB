using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HOTELPRO2
{
    public partial class FrmRezervasyon : Form
    {
        public FrmRezervasyon()
        {
            InitializeComponent();
            dataGridViewRezervasyonlar.CellClick += dataGridViewRezervasyonlar_CellClick;
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True");

        private void VerileriListele()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Rezervasyonlar ORDER BY RezervasyonID DESC", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewRezervasyonlar.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void ComboboxlariDoldur()
        {
            try
            {
                SqlDataAdapter daMusteri = new SqlDataAdapter("SELECT MusteriID, AdSoyad FROM Musteriler ORDER BY AdSoyad ASC", baglanti);
                DataTable dtMusteri = new DataTable();
                daMusteri.Fill(dtMusteri);
                cmbMusteri.DisplayMember = "AdSoyad";
                cmbMusteri.ValueMember = "MusteriID";
                cmbMusteri.DataSource = dtMusteri;
                cmbMusteri.SelectedIndex = -1;

                SqlDataAdapter daOda = new SqlDataAdapter("SELECT OdaID, OdaNo FROM Odalar ORDER BY OdaNo ASC", baglanti);
                DataTable dtOda = new DataTable();
                daOda.Fill(dtOda);
                cmbOda.DisplayMember = "OdaNo";
                cmbOda.ValueMember = "OdaID";
                cmbOda.DataSource = dtOda;
                cmbOda.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ComboBox hatası: " + ex.Message);
            }
        }

        private void FrmRezervasyon_Load(object sender, EventArgs e)
        {
            dataGridViewRezervasyonlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ComboboxlariDoldur();
            VerileriListele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedValue == null)
            {
                MessageBox.Show("Müşteri seçmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMusteri.Focus();
                return;
            }

            if (cmbOda.SelectedValue == null)
            {
                MessageBox.Show("Oda seçmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbOda.Focus();
                return;
            }

            if (dtpCikis.Value.Date <= dtpGiris.Value.Date)
            {
                MessageBox.Show("Çıkış tarihi giriş tarihinden sonra olmalıdır!", "Hatalı Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpCikis.Focus();
                return;
            }

            try
            {
                int musteriId = Convert.ToInt32(cmbMusteri.SelectedValue);
                int odaId = Convert.ToInt32(cmbOda.SelectedValue);

                baglanti.Open();

                SqlCommand cmdO = new SqlCommand("SELECT GunlukFiyat FROM Odalar WHERE OdaID = @id", baglanti);
                cmdO.Parameters.AddWithValue("@id", odaId);
                object fiyatObj = cmdO.ExecuteScalar();
                decimal fiyat = fiyatObj != null && fiyatObj != DBNull.Value ? Convert.ToDecimal(fiyatObj) : 0m;

                int gun = (dtpCikis.Value.Date - dtpGiris.Value.Date).Days;
                if (gun <= 0) gun = 1;
                decimal toplam = gun * fiyat;

                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Rezervasyonlar (MusteriID, OdaID, GirisTarihi, CikisTarihi, KisiSayisi, ToplamUcret, Durum) VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7)",
                    baglanti);
                komut.Parameters.AddWithValue("@p1", musteriId);
                komut.Parameters.AddWithValue("@p2", odaId);
                komut.Parameters.AddWithValue("@p3", dtpGiris.Value.Date);
                komut.Parameters.AddWithValue("@p4", dtpCikis.Value.Date);
                komut.Parameters.AddWithValue("@p5", 1);
                komut.Parameters.AddWithValue("@p6", toplam);
                komut.Parameters.AddWithValue("@p7", "Aktif");
                komut.ExecuteNonQuery();

                baglanti.Close();
                MessageBox.Show("Rezervasyon eklendi.");
                VerileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewRezervasyonlar.CurrentRow == null)
                {
                    MessageBox.Show("Lütfen silinecek rezervasyonu tablodan seçin!", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult onay = MessageBox.Show(
                    "Bu rezervasyonu ve bağlı konaklama/ödeme kayıtlarını silmek istediğinize emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (onay != DialogResult.Yes) return;

                int id = Convert.ToInt32(dataGridViewRezervasyonlar.CurrentRow.Cells["RezervasyonID"].Value);

                baglanti.Open();

                SqlCommand silOdeme = new SqlCommand("DELETE FROM Odemeler WHERE RezervasyonID = @id", baglanti);
                silOdeme.Parameters.AddWithValue("@id", id);
                silOdeme.ExecuteNonQuery();

                SqlCommand silKonaklama = new SqlCommand("DELETE FROM Konaklamalar WHERE RezervasyonID = @id", baglanti);
                silKonaklama.Parameters.AddWithValue("@id", id);
                silKonaklama.ExecuteNonQuery();

                SqlCommand komut = new SqlCommand("DELETE FROM Rezervasyonlar WHERE RezervasyonID = @id", baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Rezervasyon silindi.");
                VerileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewRezervasyonlar.CurrentRow == null)
                {
                    MessageBox.Show("Lütfen güncellenecek rezervasyonu tablodan seçin!", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbMusteri.SelectedValue == null)
                {
                    MessageBox.Show("Müşteri seçmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbMusteri.Focus();
                    return;
                }

                if (cmbOda.SelectedValue == null)
                {
                    MessageBox.Show("Oda seçmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbOda.Focus();
                    return;
                }

                if (dtpCikis.Value.Date <= dtpGiris.Value.Date)
                {
                    MessageBox.Show("Çıkış tarihi giriş tarihinden sonra olmalıdır!", "Hatalı Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpCikis.Focus();
                    return;
                }

                int id = Convert.ToInt32(dataGridViewRezervasyonlar.CurrentRow.Cells["RezervasyonID"].Value);
                int musteriId = Convert.ToInt32(cmbMusteri.SelectedValue);
                int odaId = Convert.ToInt32(cmbOda.SelectedValue);

                baglanti.Open();

                SqlCommand cmdO = new SqlCommand("SELECT GunlukFiyat FROM Odalar WHERE OdaID = @id", baglanti);
                cmdO.Parameters.AddWithValue("@id", odaId);
                object fiyatObj = cmdO.ExecuteScalar();
                decimal fiyat = fiyatObj != null && fiyatObj != DBNull.Value ? Convert.ToDecimal(fiyatObj) : 0m;

                int gun = (dtpCikis.Value.Date - dtpGiris.Value.Date).Days;
                if (gun <= 0) gun = 1;
                decimal toplam = gun * fiyat;

                SqlCommand komut = new SqlCommand(
                    "UPDATE Rezervasyonlar SET MusteriID=@p1, OdaID=@p2, GirisTarihi=@p3, CikisTarihi=@p4, ToplamUcret=@p5 WHERE RezervasyonID=@id",
                    baglanti);
                komut.Parameters.AddWithValue("@p1", musteriId);
                komut.Parameters.AddWithValue("@p2", odaId);
                komut.Parameters.AddWithValue("@p3", dtpGiris.Value.Date);
                komut.Parameters.AddWithValue("@p4", dtpCikis.Value.Date);
                komut.Parameters.AddWithValue("@p5", toplam);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();

                baglanti.Close();
                MessageBox.Show("Rezervasyon güncellendi.");
                VerileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            FrmAnasayfa anaSayfa = new FrmAnasayfa();
            anaSayfa.Show();
            this.Close();
        }

        private void dataGridViewRezervasyonlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridViewRezervasyonlar.Rows[e.RowIndex];

            if (row.Cells["MusteriID"].Value != null && row.Cells["MusteriID"].Value != DBNull.Value)
                cmbMusteri.SelectedValue = Convert.ToInt32(row.Cells["MusteriID"].Value);

            if (row.Cells["OdaID"].Value != null && row.Cells["OdaID"].Value != DBNull.Value)
                cmbOda.SelectedValue = Convert.ToInt32(row.Cells["OdaID"].Value);

            if (row.Cells["GirisTarihi"].Value != null && row.Cells["GirisTarihi"].Value != DBNull.Value)
                dtpGiris.Value = Convert.ToDateTime(row.Cells["GirisTarihi"].Value);

            if (row.Cells["CikisTarihi"].Value != null && row.Cells["CikisTarihi"].Value != DBNull.Value)
                dtpCikis.Value = Convert.ToDateTime(row.Cells["CikisTarihi"].Value);
        }

        private void lblÇıkış_Click(object sender, EventArgs e)
        {
        }
    }
}