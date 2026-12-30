using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HOTELPRO2
{
    public partial class FrmOdemeler : Form
    {
        public FrmOdemeler()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True");

        private void VerileriListele()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Odemeler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewOdemeler.DataSource = dt;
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
                cmbKonaklama.Items.Clear();

                cmbOdemeTipi.Items.Clear();
                cmbOdemeTipi.Items.Add("Nakit");
                cmbOdemeTipi.Items.Add("Kredi Kartı");
                cmbOdemeTipi.Items.Add("Havale / EFT");

                baglanti.Open();
                SqlCommand cmd = new SqlCommand("SELECT KonaklamaID FROM Konaklamalar", baglanti);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cmbKonaklama.Items.Add(dr["KonaklamaID"].ToString());
                }
                dr.Close();
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ComboBox doldurma hatası: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void FrmOdemeler_Load(object sender, EventArgs e)
        {
            dataGridViewOdemeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ComboboxlariDoldur();
            VerileriListele();
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbKonaklama.Text))
            {
                MessageBox.Show("Konaklama kaydını seçmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbKonaklama.Focus();
                return;
            }

            if (!int.TryParse(cmbKonaklama.Text.Trim(), out int konaklamaId) || konaklamaId <= 0)
            {
                MessageBox.Show("Geçerli bir konaklama kaydı seçmediniz!", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbKonaklama.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbOdemeTipi.Text))
            {
                MessageBox.Show("Ödeme türünü seçmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbOdemeTipi.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTutar.Text))
            {
                MessageBox.Show("Ödenecek tutarı girmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTutar.Focus();
                return;
            }

            if (!decimal.TryParse(txtTutar.Text.Trim().Replace(".", ","), out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Ödeme tutarını hatalı girdiniz! Geçerli ve sıfırdan büyük bir tutar girin.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTutar.Focus();
                return;
            }

            try
            {
                baglanti.Open();

                SqlCommand cmdRez = new SqlCommand("SELECT RezervasyonID FROM Konaklamalar WHERE KonaklamaID = @kid", baglanti);
                cmdRez.Parameters.AddWithValue("@kid", konaklamaId);
                object rezObj = cmdRez.ExecuteScalar();
                if (rezObj == null || rezObj == DBNull.Value)
                {
                    MessageBox.Show("Seçilen konaklamaya ait rezervasyon bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int rezervasyonId = Convert.ToInt32(rezObj);

                SqlCommand komut = new SqlCommand("INSERT INTO Odemeler (RezervasyonID, OdemeTarihi, Tutar, OdemeTipi) VALUES (@p1, @p2, @p3, @p4)", baglanti);
                komut.Parameters.AddWithValue("@p1", rezervasyonId);
                komut.Parameters.AddWithValue("@p2", dtpOdemeTarihi.Value);
                komut.Parameters.AddWithValue("@p3", tutar);
                komut.Parameters.AddWithValue("@p4", cmbOdemeTipi.Text.Trim());
                komut.ExecuteNonQuery();

                baglanti.Close();
                MessageBox.Show("Ödeme kaydedildi.");
                VerileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödeme kayıt hatası: " + ex.Message);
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

        private void dataGridViewOdemeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int secilen = dataGridViewOdemeler.SelectedCells[0].RowIndex;
                txtTutar.Text = dataGridViewOdemeler.Rows[secilen].Cells["Tutar"].Value.ToString();
                cmbOdemeTipi.Text = dataGridViewOdemeler.Rows[secilen].Cells["OdemeTipi"].Value.ToString();
                dtpOdemeTarihi.Value = Convert.ToDateTime(dataGridViewOdemeler.Rows[secilen].Cells["OdemeTarihi"].Value);
            }
            catch
            {
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewOdemeler.CurrentRow == null ||
                    dataGridViewOdemeler.CurrentRow.Cells["OdemeID"].Value == null)
                {
                    MessageBox.Show("Lütfen silinecek ödeme kaydını tablodan seçin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int odemeId = Convert.ToInt32(dataGridViewOdemeler.CurrentRow.Cells["OdemeID"].Value);

                DialogResult onay = MessageBox.Show("Seçili ödeme kaydını silmek istediğinize emin misiniz?",
                    "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay != DialogResult.Yes) return;

                using (SqlConnection conn = new SqlConnection(
                    @"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True"))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Odemeler WHERE OdemeID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", odemeId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ödeme kaydı silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbKonaklama_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbKonaklama.Text))
            {
                txtTutar.Clear();
                return;
            }

            if (!int.TryParse(cmbKonaklama.Text, out int konaklamaId))
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(
                    @"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True"))
                {
                    conn.Open();

                    string sorgu = @"
                        SELECT r.ToplamUcret
                        FROM Konaklamalar k
                        INNER JOIN Rezervasyonlar r ON k.RezervasyonID = r.RezervasyonID
                        WHERE k.KonaklamaID = @kid";

                    decimal toplamUcret = 0m;
                    using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                    {
                        cmd.Parameters.AddWithValue("@kid", konaklamaId);
                        object sonuc = cmd.ExecuteScalar();
                        if (sonuc != null && sonuc != DBNull.Value)
                        {
                            toplamUcret = Convert.ToDecimal(sonuc);
                        }
                    }

                    txtTutar.Text = toplamUcret.ToString("0.00");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tutar getirilirken hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGüncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewOdemeler.CurrentRow == null ||
                    dataGridViewOdemeler.CurrentRow.Cells["OdemeID"].Value == null)
                {
                    MessageBox.Show("Lütfen güncellenecek ödeme kaydını tablodan seçin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(cmbOdemeTipi.Text))
                {
                    MessageBox.Show("Ödeme türünü seçmediniz!", "Eksik Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbOdemeTipi.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTutar.Text))
                {
                    MessageBox.Show("Ödenecek tutarı girmediniz!", "Eksik Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTutar.Focus();
                    return;
                }

                if (!decimal.TryParse(txtTutar.Text.Trim().Replace(".", ","), out decimal tutar) || tutar <= 0)
                {
                    MessageBox.Show("Ödeme tutarını hatalı girdiniz! Geçerli ve sıfırdan büyük bir tutar girin.", "Hatalı Giriş",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTutar.Focus();
                    return;
                }

                int odemeId = Convert.ToInt32(dataGridViewOdemeler.CurrentRow.Cells["OdemeID"].Value);

                string sorgu = @"
                    UPDATE Odemeler
                    SET Tutar = @tutar,
                        OdemeTipi = @tip,
                        OdemeTarihi = @tarih
                    WHERE OdemeID = @id";

                using (SqlConnection conn = new SqlConnection(
                    @"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True"))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                    {
                        cmd.Parameters.AddWithValue("@tutar", tutar);
                        cmd.Parameters.AddWithValue("@tip", cmbOdemeTipi.Text.Trim());
                        cmd.Parameters.AddWithValue("@tarih", dtpOdemeTarihi.Value);
                        cmd.Parameters.AddWithValue("@id", odemeId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ödeme kaydı güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}