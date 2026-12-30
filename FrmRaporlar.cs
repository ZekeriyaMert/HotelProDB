using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HOTELPRO2
{
    public partial class FrmRaporlar : Form
    {
        public FrmRaporlar()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=HotelProDB;Integrated Security=True");

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            dataGridViewRaporlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            cmbRaporTuru.Items.Clear();
            cmbRaporTuru.Items.Add("Ödemeler Raporu");
            cmbRaporTuru.Items.Add("Rezervasyonlar Raporu");
            cmbRaporTuru.Items.Add("Konaklamalar Raporu");
            cmbRaporTuru.Items.Add("Odalar Raporu");
            cmbRaporTuru.SelectedIndex = 0;

            lblToplamOzet.Text = "Toplam: 0 TL";
        }

        private void btnRaporListele_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbRaporTuru.Text))
            {
                MessageBox.Show("Rapor türünü seçmediniz!", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRaporTuru.Focus();
                return;
            }

            try
            {
                string secim = cmbRaporTuru.Text.Trim();
                string sorgu = "";
                decimal toplamTutar = 0;

                if (secim == "Ödemeler Raporu")
                {
                    sorgu = "SELECT * FROM Odemeler";
                }
                else if (secim == "Rezervasyonlar Raporu")
                {
                    sorgu = "SELECT * FROM Rezervasyonlar";
                }
                else if (secim == "Konaklamalar Raporu")
                {
                    sorgu = "SELECT * FROM Konaklamalar";
                }
                else if (secim == "Odalar Raporu")
                {
                    sorgu = "SELECT * FROM Odalar";
                }
                else
                {
                    MessageBox.Show("Geçerli bir rapor türü seçmediniz!", "Hatalı Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbRaporTuru.Focus();
                    return;
                }

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewRaporlar.DataSource = dt;

                if (dt.Columns.Contains("Tutar"))
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["Tutar"] != DBNull.Value)
                            toplamTutar += Convert.ToDecimal(row["Tutar"]);
                    }
                    lblToplamOzet.Text = "Toplam: " + toplamTutar.ToString("0.00") + " TL";
                }
                else if (dt.Columns.Contains("ToplamUcret"))
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["ToplamUcret"] != DBNull.Value)
                            toplamTutar += Convert.ToDecimal(row["ToplamUcret"]);
                    }
                    lblToplamOzet.Text = "Toplam: " + toplamTutar.ToString("0.00") + " TL";
                }
                else
                {
                    lblToplamOzet.Text = "Kayıt Sayısı: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor getirme hatası: " + ex.Message);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            FrmAnasayfa anaSayfa = new FrmAnasayfa();
            anaSayfa.Show();
            this.Close();
        }

        private void dataGridViewRaporlar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}