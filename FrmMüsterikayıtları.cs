using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HOTELPRO2
{
    public partial class FrmMüşterikayıtları : Form
    {
        public FrmMüşterikayıtları()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True");
        int seciliMusteriId = 0;

        private void VerileriListele()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Musteriler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewMusteriKayıtları.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AlanlariTemizle()
        {
            seciliMusteriId = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTC.Clear();
            txtTelefon.Clear();
            txtMail.Clear();
            txtAdres.Clear();
            txtAd.Focus();
        }

        private void FrmMüşterikayıtları_Load(object sender, EventArgs e)
        {
            dataGridViewMusteriKayıtları.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            VerileriListele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Müşteri adını girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAd.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Müşteri soyadını girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoyad.Focus();
                return;
            }

            string tc = txtTC.Text.Trim();
            if (string.IsNullOrWhiteSpace(tc))
            {
                MessageBox.Show("T.C. Kimlik Numarasını girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTC.Focus();
                return;
            }

            if (tc.Length != 11)
            {
                MessageBox.Show("T.C. Kimlik numarasını eksik girdiniz! Tam 11 haneli olmalıdır.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTC.Focus();
                return;
            }

            string telefon = txtTelefon.Text.Trim();
            if (string.IsNullOrWhiteSpace(telefon))
            {
                MessageBox.Show("Telefon numarasını girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return;
            }

            if (telefon.Length < 10)
            {
                MessageBox.Show("Telefon numarasını eksik girdiniz!", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return;
            }

            string mail = txtMail.Text.Trim();
            if (string.IsNullOrWhiteSpace(mail))
            {
                MessageBox.Show("Mail adresini girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMail.Focus();
                return;
            }

            if (!mail.Contains("@") || !mail.Contains("."))
            {
                MessageBox.Show("Geçerli bir mail adresi girmediniz!", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAdres.Text))
            {
                MessageBox.Show("Adresi girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdres.Focus();
                return;
            }

            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Musteriler (AdSoyad, TCNo, Telefon, Eposta, Adres) VALUES (@p1, @p2, @p3, @p4, @p5)",
                    baglanti);
                komut.Parameters.AddWithValue("@p1", txtAd.Text.Trim() + " " + txtSoyad.Text.Trim());
                komut.Parameters.AddWithValue("@p2", tc);
                komut.Parameters.AddWithValue("@p3", telefon);
                komut.Parameters.AddWithValue("@p4", mail);
                komut.Parameters.AddWithValue("@p5", txtAdres.Text.Trim());
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Müşteri başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriListele();
                AlanlariTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0 && string.IsNullOrWhiteSpace(txtTC.Text))
            {
                MessageBox.Show("Lütfen silinecek müşteriyi tablodan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Bu müşteriyi ve müşteriye bağlı rezervasyon/konaklama/ödeme kayıtlarını silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            try
            {
                baglanti.Open();

                if (seciliMusteriId > 0)
                {
                    SqlCommand silOdeme = new SqlCommand(
                        "DELETE FROM Odemeler WHERE RezervasyonID IN (SELECT RezervasyonID FROM Rezervasyonlar WHERE MusteriID = @id)",
                        baglanti);
                    silOdeme.Parameters.AddWithValue("@id", seciliMusteriId);
                    silOdeme.ExecuteNonQuery();

                    SqlCommand silKonaklama = new SqlCommand(
                        "DELETE FROM Konaklamalar WHERE RezervasyonID IN (SELECT RezervasyonID FROM Rezervasyonlar WHERE MusteriID = @id)",
                        baglanti);
                    silKonaklama.Parameters.AddWithValue("@id", seciliMusteriId);
                    silKonaklama.ExecuteNonQuery();

                    SqlCommand silRez = new SqlCommand(
                        "DELETE FROM Rezervasyonlar WHERE MusteriID = @id",
                        baglanti);
                    silRez.Parameters.AddWithValue("@id", seciliMusteriId);
                    silRez.ExecuteNonQuery();

                    SqlCommand komut = new SqlCommand("DELETE FROM Musteriler WHERE MusteriID = @id", baglanti);
                    komut.Parameters.AddWithValue("@id", seciliMusteriId);
                    komut.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand komut = new SqlCommand("DELETE FROM Musteriler WHERE TCNo = @tc", baglanti);
                    komut.Parameters.AddWithValue("@tc", txtTC.Text.Trim());
                    komut.ExecuteNonQuery();
                }

                baglanti.Close();

                MessageBox.Show("Müşteri kaydı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriListele();
                AlanlariTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan güncellenecek müşteriye tıklayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Müşteri adını girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAd.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Müşteri soyadını girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoyad.Focus();
                return;
            }

            string tc = txtTC.Text.Trim();
            if (string.IsNullOrWhiteSpace(tc))
            {
                MessageBox.Show("T.C. Kimlik Numarasını girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTC.Focus();
                return;
            }

            if (tc.Length != 11)
            {
                MessageBox.Show("T.C. Kimlik numarasını eksik girdiniz! Tam 11 haneli olmalıdır.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTC.Focus();
                return;
            }

            string telefon = txtTelefon.Text.Trim();
            if (string.IsNullOrWhiteSpace(telefon))
            {
                MessageBox.Show("Telefon numarasını girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return;
            }

            if (telefon.Length < 10)
            {
                MessageBox.Show("Telefon numarasını eksik girdiniz!", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return;
            }

            string mail = txtMail.Text.Trim();
            if (string.IsNullOrWhiteSpace(mail))
            {
                MessageBox.Show("Mail adresini girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMail.Focus();
                return;
            }

            if (!mail.Contains("@") || !mail.Contains("."))
            {
                MessageBox.Show("Geçerli bir mail adresi girmediniz!", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAdres.Text))
            {
                MessageBox.Show("Adresi girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdres.Focus();
                return;
            }

            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                    "UPDATE Musteriler SET AdSoyad = @p1, TCNo = @p2, Telefon = @p3, Eposta = @p4, Adres = @p5 WHERE MusteriID = @id",
                    baglanti);
                komut.Parameters.AddWithValue("@p1", txtAd.Text.Trim() + " " + txtSoyad.Text.Trim());
                komut.Parameters.AddWithValue("@p2", tc);
                komut.Parameters.AddWithValue("@p3", telefon);
                komut.Parameters.AddWithValue("@p4", mail);
                komut.Parameters.AddWithValue("@p5", txtAdres.Text.Trim());
                komut.Parameters.AddWithValue("@id", seciliMusteriId);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Müşteri bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriListele();
                AlanlariTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void dataGridViewMusterikitayları_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int secilen = dataGridViewMusteriKayıtları.SelectedCells[0].RowIndex;
                DataGridViewRow row = dataGridViewMusteriKayıtları.Rows[secilen];

                if (row.Cells["MusteriID"].Value != null &&
                    int.TryParse(row.Cells["MusteriID"].Value.ToString(), out int id))
                {
                    seciliMusteriId = id;
                }

                string adSoyad = row.Cells["AdSoyad"].Value?.ToString() ?? "";
                string[] parcalar = adSoyad.Split(' ');
                txtAd.Text = parcalar.Length > 0 ? parcalar[0] : "";
                txtSoyad.Text = parcalar.Length > 1 ? string.Join(" ", parcalar, 1, parcalar.Length - 1) : "";

                txtTC.Text = row.Cells["TCNo"].Value?.ToString() ?? "";
                txtTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
                txtMail.Text = row.Cells["Eposta"].Value?.ToString() ?? "";
                txtAdres.Text = row.Cells["Adres"].Value?.ToString() ?? "";
            }
            catch
            {
            }
        }

        private void txtTC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTC_TextChanged(object sender, EventArgs e)
        {
            if (txtTC.Text.Length > 11)
            {
                txtTC.Text = txtTC.Text.Substring(0, 11);
                txtTC.SelectionStart = txtTC.Text.Length;
            }
        }

        private void FrmMüşterikayıtları_Load_1(object sender, EventArgs e)
        {
        }

        private void lbladres_Click(object sender, EventArgs e)
        {
        }
    }
}