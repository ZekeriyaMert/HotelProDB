using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HOTELPRO2
{
    public partial class FrmOdayönetimi : Form
    {
        private readonly string baglantiCumlesi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True";

        private int seciliOdaId = 0;

        public FrmOdayönetimi()
        {
            InitializeComponent();
        }

        private void FrmOdayönetimi_Load(object sender, EventArgs e)
        {
            dataGridViewOdayönetimi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewOdayönetimi.MultiSelect = false;
            if (comboBoxOdatipi.Items.Count == 0)
            {
                comboBoxOdatipi.Items.AddRange(new object[]
                {
                    "Tek Kişilik",
                    "Çift Kişilik",
                    "Aile Odası",
                    "Süit"
                });
            }

            if (comboBoxDurumu.Items.Count == 0)
            {
                comboBoxDurumu.Items.AddRange(new object[]
                {
                    "Boş",
                    "Dolu",
                    "Temizlikte",
                    "Bakımda"
                });
            }

            Listele();
            Temizle();
        }

        private void Listele()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT OdaID, OdaNo, OdaTipi, Durum FROM Odalar ORDER BY OdaNo ASC", conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridViewOdayönetimi.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Temizle()
        {
            seciliOdaId = 0;
            txtOdano.Clear();
            comboBoxOdatipi.SelectedIndex = -1;
            comboBoxDurumu.SelectedIndex = -1;
            txtOdano.Focus();
        }

        private void dataGridViewOdayönetimi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridViewOdayönetimi.Rows[e.RowIndex];

            if (row.Cells["OdaID"].Value != null &&
                int.TryParse(row.Cells["OdaID"].Value.ToString(), out int id))
            {
                seciliOdaId = id;
            }

            txtOdano.Text = row.Cells["OdaNo"].Value?.ToString() ?? "";
            comboBoxOdatipi.Text = row.Cells["OdaTipi"].Value?.ToString() ?? "";
            comboBoxDurumu.Text = row.Cells["Durum"].Value?.ToString() ?? "";
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOdano.Text))
            {
                MessageBox.Show("Oda numarasını girmediniz!", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOdano.Focus();
                return;
            }

            if (!int.TryParse(txtOdano.Text.Trim(), out int odaNo) || odaNo <= 0)
            {
                MessageBox.Show("Oda numarasını hatalı girdiniz! Geçerli bir pozitif sayı girin.", "Hatalı Giriş",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOdano.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(comboBoxOdatipi.Text))
            {
                MessageBox.Show("Oda tipini seçmediniz!", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxOdatipi.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(comboBoxDurumu.Text))
            {
                MessageBox.Show("Oda durumunu seçmediniz!", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxDurumu.Focus();
                return;
            }

            string odaTipi = comboBoxOdatipi.Text.Trim();
            string durum = comboBoxDurumu.Text.Trim();

            int kapasite = 2;
            decimal gunlukFiyat = 1500m;

            if (odaTipi == "Tek Kişilik")
            {
                kapasite = 1;
                gunlukFiyat = 1000m;
            }
            else if (odaTipi == "Çift Kişilik")
            {
                kapasite = 2;
                gunlukFiyat = 1500m;
            }
            else if (odaTipi == "Aile Odası")
            {
                kapasite = 4;
                gunlukFiyat = 2500m;
            }
            else if (odaTipi == "Süit")
            {
                kapasite = 4;
                gunlukFiyat = 3500m;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();

                    using (SqlCommand kontrolCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Odalar WHERE OdaNo = @OdaNo", conn))
                    {
                        kontrolCmd.Parameters.AddWithValue("@OdaNo", odaNo);
                        int mevcut = (int)kontrolCmd.ExecuteScalar();
                        if (mevcut > 0)
                        {
                            MessageBox.Show("Bu oda numarası zaten kayıtlı.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtOdano.Focus();
                            return;
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Odalar (OdaNo, OdaTipi, Kapasite, GunlukFiyat, Durum) VALUES (@OdaNo, @OdaTipi, @Kapasite, @GunlukFiyat, @Durum)", conn))
                    {
                        cmd.Parameters.AddWithValue("@OdaNo", odaNo);
                        cmd.Parameters.AddWithValue("@OdaTipi", odaTipi);
                        cmd.Parameters.AddWithValue("@Kapasite", kapasite);
                        cmd.Parameters.AddWithValue("@GunlukFiyat", gunlukFiyat);
                        cmd.Parameters.AddWithValue("@Durum", durum);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Oda başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliOdaId == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek odayı seçin!", "Eksik Seçim",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOdano.Text))
            {
                MessageBox.Show("Oda numarasını girmediniz!", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOdano.Focus();
                return;
            }

            if (!int.TryParse(txtOdano.Text.Trim(), out int odaNo) || odaNo <= 0)
            {
                MessageBox.Show("Oda numarasını hatalı girdiniz! Geçerli bir pozitif sayı girin.", "Hatalı Giriş",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOdano.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(comboBoxOdatipi.Text))
            {
                MessageBox.Show("Oda tipini seçmediniz!", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxOdatipi.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(comboBoxDurumu.Text))
            {
                MessageBox.Show("Oda durumunu seçmediniz!", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxDurumu.Focus();
                return;
            }

            string odaTipi = comboBoxOdatipi.Text.Trim();
            string durum = comboBoxDurumu.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();

                    using (SqlCommand kontrolCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Odalar WHERE OdaNo = @OdaNo AND OdaID <> @OdaID", conn))
                    {
                        kontrolCmd.Parameters.AddWithValue("@OdaNo", odaNo);
                        kontrolCmd.Parameters.AddWithValue("@OdaID", seciliOdaId);
                        if ((int)kontrolCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Bu oda numarası başka bir odada kullanılıyor.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtOdano.Focus();
                            return;
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        @"UPDATE Odalar
                          SET OdaNo = @OdaNo, OdaTipi = @OdaTipi, Durum = @Durum
                          WHERE OdaID = @OdaID", conn))
                    {
                        cmd.Parameters.AddWithValue("@OdaNo", odaNo);
                        cmd.Parameters.AddWithValue("@OdaTipi", odaTipi);
                        cmd.Parameters.AddWithValue("@Durum", durum);
                        cmd.Parameters.AddWithValue("@OdaID", seciliOdaId);

                        int etkilenen = cmd.ExecuteNonQuery();
                        if (etkilenen == 0)
                        {
                            MessageBox.Show("Güncellenecek kayıt bulunamadı.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                MessageBox.Show("Oda bilgileri güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = seciliOdaId;

            if (id == 0 && dataGridViewOdayönetimi.CurrentRow != null &&
                dataGridViewOdayönetimi.CurrentRow.Cells["OdaID"].Value != null)
            {
                int.TryParse(dataGridViewOdayönetimi.CurrentRow.Cells["OdaID"].Value.ToString(), out id);
            }

            if (id == 0)
            {
                MessageBox.Show("Lütfen silinecek odayı tablodan seçin!", "Eksik Seçim",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();

                    using (SqlCommand k0 = new SqlCommand(
                        "DELETE FROM Odemeler WHERE RezervasyonID IN (SELECT RezervasyonID FROM Rezervasyonlar WHERE OdaID = @id)", conn))
                    {
                        k0.Parameters.AddWithValue("@id", id);
                        k0.ExecuteNonQuery();
                    }

                    using (SqlCommand k1 = new SqlCommand(
                        "DELETE FROM Konaklamalar WHERE RezervasyonID IN (SELECT RezervasyonID FROM Rezervasyonlar WHERE OdaID = @id)", conn))
                    {
                        k1.Parameters.AddWithValue("@id", id);
                        k1.ExecuteNonQuery();
                    }

                    using (SqlCommand k2 = new SqlCommand(
                        "DELETE FROM Rezervasyonlar WHERE OdaID = @id", conn))
                    {
                        k2.Parameters.AddWithValue("@id", id);
                        k2.ExecuteNonQuery();
                    }

                    using (SqlCommand k3 = new SqlCommand(
                        "DELETE FROM Odalar WHERE OdaID = @id", conn))
                    {
                        k3.Parameters.AddWithValue("@id", id);
                        k3.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Oda silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            FrmAnasayfa anaSayfa = new FrmAnasayfa();
            anaSayfa.Show();
            this.Close();
        }

        private void comboBoxOdatipi_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}