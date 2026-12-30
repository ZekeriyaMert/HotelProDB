using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HOTELPRO2
{
    public partial class FrmKonaklama : Form
    {
        public FrmKonaklama()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True");

        private void VerileriListele()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Konaklamalar", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewKonaklamalar.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void RezervasyonlariDoldur()
        {
            try
            {
                cmbRezervasyon.Items.Clear();

                baglanti.Open();
                SqlCommand cmd = new SqlCommand("SELECT RezervasyonID FROM Rezervasyonlar", baglanti);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cmbRezervasyon.Items.Add(dr["RezervasyonID"].ToString());
                }
                dr.Close();
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rezervasyon listesi hatası: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void FrmKonaklama_Load(object sender, EventArgs e)
        {
            dataGridViewKonaklamalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            RezervasyonlariDoldur();
            VerileriListele();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbRezervasyon.Text))
            {
                MessageBox.Show("Rezervasyon seçmediniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRezervasyon.Focus();
                return;
            }

            if (!int.TryParse(cmbRezervasyon.Text.Trim(), out int rezervasyonId) || rezervasyonId <= 0)
            {
                MessageBox.Show("Geçerli bir rezervasyon seçmediniz!", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRezervasyon.Focus();
                return;
            }

            try
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Konaklamalar (RezervasyonID, GercekGirisTarihi, GercekCikisTarihi, Notlar) VALUES (@p1, @p2, @p3, @p4)",
                    baglanti);
                komut.Parameters.AddWithValue("@p1", rezervasyonId);
                komut.Parameters.AddWithValue("@p2", dtpGirisTarihi.Value);
                komut.Parameters.AddWithValue("@p3", DBNull.Value);
                komut.Parameters.AddWithValue("@p4", txtNotlar.Text.Trim());
                komut.ExecuteNonQuery();

                SqlCommand odaDoluCmd = new SqlCommand(
                    "UPDATE Odalar SET Durum = N'Dolu' WHERE OdaID = (SELECT OdaID FROM Rezervasyonlar WHERE RezervasyonID = @rezId)",
                    baglanti);
                odaDoluCmd.Parameters.AddWithValue("@rezId", rezervasyonId);
                odaDoluCmd.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Giriş kaydı oluşturuldu ve oda durumu 'Dolu' olarak güncellendi.");
                VerileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş hatası: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            if (dataGridViewKonaklamalar.SelectedCells.Count == 0 && dataGridViewKonaklamalar.CurrentRow == null)
            {
                MessageBox.Show("Çıkış yapılacak konaklama kaydını tablodan seçmediniz!", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpCikisTarihi.Value.Date < dtpGirisTarihi.Value.Date)
            {
                MessageBox.Show("Çıkış tarihi giriş tarihinden önce olamaz!", "Hatalı Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpCikisTarihi.Focus();
                return;
            }

            try
            {
                int secilen = dataGridViewKonaklamalar.SelectedCells.Count > 0
                    ? dataGridViewKonaklamalar.SelectedCells[0].RowIndex
                    : dataGridViewKonaklamalar.CurrentRow.Index;

                DataGridViewRow row = dataGridViewKonaklamalar.Rows[secilen];

                int konaklamaId = Convert.ToInt32(row.Cells["KonaklamaID"].Value);
                int rezervasyonId = Convert.ToInt32(row.Cells["RezervasyonID"].Value);

                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "UPDATE Konaklamalar SET GercekCikisTarihi = @p1, Notlar = @p2 WHERE KonaklamaID = @id",
                    baglanti);
                komut.Parameters.AddWithValue("@p1", dtpCikisTarihi.Value);
                komut.Parameters.AddWithValue("@p2", txtNotlar.Text.Trim());
                komut.Parameters.AddWithValue("@id", konaklamaId);
                komut.ExecuteNonQuery();

                SqlCommand odaBosCmd = new SqlCommand(
                    "UPDATE Odalar SET Durum = N'Boş' WHERE OdaID = (SELECT OdaID FROM Rezervasyonlar WHERE RezervasyonID = @rezId)",
                    baglanti);
                odaBosCmd.Parameters.AddWithValue("@rezId", rezervasyonId);
                odaBosCmd.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Çıkış işlemi tamamlandı ve oda durumu 'Boş' olarak güncellendi.");
                VerileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Çıkış hatası: " + ex.Message);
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

        private void dataGridViewKonaklamalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int secilen = dataGridViewKonaklamalar.SelectedCells[0].RowIndex;
                cmbRezervasyon.Text = dataGridViewKonaklamalar.Rows[secilen].Cells["RezervasyonID"].Value.ToString();
                txtNotlar.Text = dataGridViewKonaklamalar.Rows[secilen].Cells["Notlar"].Value.ToString();

                if (dataGridViewKonaklamalar.Rows[secilen].Cells["GercekGirisTarihi"].Value != DBNull.Value)
                    dtpGirisTarihi.Value = Convert.ToDateTime(dataGridViewKonaklamalar.Rows[secilen].Cells["GercekGirisTarihi"].Value);

                if (dataGridViewKonaklamalar.Rows[secilen].Cells["GercekCikisTarihi"].Value != DBNull.Value)
                    dtpCikisTarihi.Value = Convert.ToDateTime(dataGridViewKonaklamalar.Rows[secilen].Cells["GercekCikisTarihi"].Value);
            }
            catch
            {
            }
        }
    }
}