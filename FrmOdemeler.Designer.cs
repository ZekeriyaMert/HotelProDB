namespace HOTELPRO2
{
    partial class FrmOdemeler
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpOdemeBilgileri = new System.Windows.Forms.GroupBox();
            this.dtpOdemeTarihi = new System.Windows.Forms.DateTimePicker();
            this.cmbOdemeTipi = new System.Windows.Forms.ComboBox();
            this.txtTutar = new System.Windows.Forms.TextBox();
            this.cmbKonaklama = new System.Windows.Forms.ComboBox();
            this.lblOdemeTarihi = new System.Windows.Forms.Label();
            this.lblOdemeTipi = new System.Windows.Forms.Label();
            this.lblTutar = new System.Windows.Forms.Label();
            this.lblKonaklama = new System.Windows.Forms.Label();
            this.dataGridViewOdemeler = new System.Windows.Forms.DataGridView();
            this.btnGeri = new System.Windows.Forms.Button();
            this.btnOdemeAl = new System.Windows.Forms.Button();
            this.groupBoxİşlemler = new System.Windows.Forms.GroupBox();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGüncelle = new System.Windows.Forms.Button();
            this.grpOdemeBilgileri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOdemeler)).BeginInit();
            this.groupBoxİşlemler.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpOdemeBilgileri
            // 
            this.grpOdemeBilgileri.Controls.Add(this.dtpOdemeTarihi);
            this.grpOdemeBilgileri.Controls.Add(this.cmbOdemeTipi);
            this.grpOdemeBilgileri.Controls.Add(this.txtTutar);
            this.grpOdemeBilgileri.Controls.Add(this.cmbKonaklama);
            this.grpOdemeBilgileri.Controls.Add(this.lblOdemeTarihi);
            this.grpOdemeBilgileri.Controls.Add(this.lblOdemeTipi);
            this.grpOdemeBilgileri.Controls.Add(this.lblTutar);
            this.grpOdemeBilgileri.Controls.Add(this.lblKonaklama);
            this.grpOdemeBilgileri.Location = new System.Drawing.Point(12, 12);
            this.grpOdemeBilgileri.Name = "grpOdemeBilgileri";
            this.grpOdemeBilgileri.Size = new System.Drawing.Size(540, 123);
            this.grpOdemeBilgileri.TabIndex = 0;
            this.grpOdemeBilgileri.TabStop = false;
            this.grpOdemeBilgileri.Text = "Ödeme Al";
            // 
            // dtpOdemeTarihi
            // 
            this.dtpOdemeTarihi.Location = new System.Drawing.Point(341, 66);
            this.dtpOdemeTarihi.Name = "dtpOdemeTarihi";
            this.dtpOdemeTarihi.Size = new System.Drawing.Size(170, 20);
            this.dtpOdemeTarihi.TabIndex = 7;
            // 
            // cmbOdemeTipi
            // 
            this.cmbOdemeTipi.FormattingEnabled = true;
            this.cmbOdemeTipi.Items.AddRange(new object[] {
            "Nakit",
            "",
            "Kredi Kartı"});
            this.cmbOdemeTipi.Location = new System.Drawing.Point(351, 24);
            this.cmbOdemeTipi.Name = "cmbOdemeTipi";
            this.cmbOdemeTipi.Size = new System.Drawing.Size(121, 21);
            this.cmbOdemeTipi.TabIndex = 5;
            // 
            // txtTutar
            // 
            this.txtTutar.Location = new System.Drawing.Point(122, 63);
            this.txtTutar.Name = "txtTutar";
            this.txtTutar.Size = new System.Drawing.Size(100, 20);
            this.txtTutar.TabIndex = 6;
            // 
            // cmbKonaklama
            // 
            this.cmbKonaklama.FormattingEnabled = true;
            this.cmbKonaklama.Location = new System.Drawing.Point(94, 27);
            this.cmbKonaklama.Name = "cmbKonaklama";
            this.cmbKonaklama.Size = new System.Drawing.Size(121, 21);
            this.cmbKonaklama.TabIndex = 4;
            this.cmbKonaklama.SelectedIndexChanged += new System.EventHandler(this.cmbKonaklama_SelectedIndexChanged);
            // 
            // lblOdemeTarihi
            // 
            this.lblOdemeTarihi.AutoSize = true;
            this.lblOdemeTarihi.Location = new System.Drawing.Point(262, 71);
            this.lblOdemeTarihi.Name = "lblOdemeTarihi";
            this.lblOdemeTarihi.Size = new System.Drawing.Size(73, 13);
            this.lblOdemeTarihi.TabIndex = 3;
            this.lblOdemeTarihi.Text = "Ödeme Tarihi:";
            // 
            // lblOdemeTipi
            // 
            this.lblOdemeTipi.AutoSize = true;
            this.lblOdemeTipi.Location = new System.Drawing.Point(276, 27);
            this.lblOdemeTipi.Name = "lblOdemeTipi";
            this.lblOdemeTipi.Size = new System.Drawing.Size(69, 13);
            this.lblOdemeTipi.TabIndex = 2;
            this.lblOdemeTipi.Text = "Ödeme Türü:";
            // 
            // lblTutar
            // 
            this.lblTutar.AutoSize = true;
            this.lblTutar.Location = new System.Drawing.Point(6, 66);
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.Size = new System.Drawing.Size(110, 13);
            this.lblTutar.TabIndex = 1;
            this.lblTutar.Text = "Ödenecek Tutar (TL):";
            // 
            // lblKonaklama
            // 
            this.lblKonaklama.AutoSize = true;
            this.lblKonaklama.Location = new System.Drawing.Point(18, 27);
            this.lblKonaklama.Name = "lblKonaklama";
            this.lblKonaklama.Size = new System.Drawing.Size(63, 13);
            this.lblKonaklama.TabIndex = 0;
            this.lblKonaklama.Text = "Konaklama:";
            // 
            // dataGridViewOdemeler
            // 
            this.dataGridViewOdemeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOdemeler.Location = new System.Drawing.Point(12, 295);
            this.dataGridViewOdemeler.Name = "dataGridViewOdemeler";
            this.dataGridViewOdemeler.Size = new System.Drawing.Size(540, 150);
            this.dataGridViewOdemeler.TabIndex = 7;
            this.dataGridViewOdemeler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewOdemeler_CellClick);
            // 
            // btnGeri
            // 
            this.btnGeri.Image = global::HOTELPRO2.Properties.Resources.geri;
            this.btnGeri.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnGeri.Location = new System.Drawing.Point(397, 22);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(119, 60);
            this.btnGeri.TabIndex = 12;
            this.btnGeri.Text = "Geri";
            this.btnGeri.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // btnOdemeAl
            // 
            this.btnOdemeAl.Image = global::HOTELPRO2.Properties.Resources.money__2_;
            this.btnOdemeAl.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnOdemeAl.Location = new System.Drawing.Point(23, 21);
            this.btnOdemeAl.Name = "btnOdemeAl";
            this.btnOdemeAl.Size = new System.Drawing.Size(119, 60);
            this.btnOdemeAl.TabIndex = 8;
            this.btnOdemeAl.Text = "Ödemeyi Kaydet";
            this.btnOdemeAl.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnOdemeAl.UseVisualStyleBackColor = true;
            this.btnOdemeAl.Click += new System.EventHandler(this.btnOdemeAl_Click);
            // 
            // groupBoxİşlemler
            // 
            this.groupBoxİşlemler.Controls.Add(this.btnGüncelle);
            this.groupBoxİşlemler.Controls.Add(this.btnSil);
            this.groupBoxİşlemler.Controls.Add(this.btnOdemeAl);
            this.groupBoxİşlemler.Controls.Add(this.btnGeri);
            this.groupBoxİşlemler.Location = new System.Drawing.Point(12, 141);
            this.groupBoxİşlemler.Name = "groupBoxİşlemler";
            this.groupBoxİşlemler.Size = new System.Drawing.Size(540, 100);
            this.groupBoxİşlemler.TabIndex = 13;
            this.groupBoxİşlemler.TabStop = false;
            this.groupBoxİşlemler.Text = "İşlemler";
            // 
            // btnSil
            // 
            this.btnSil.Image = global::HOTELPRO2.Properties.Resources.sil;
            this.btnSil.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSil.Location = new System.Drawing.Point(157, 21);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(119, 60);
            this.btnSil.TabIndex = 13;
            this.btnSil.Text = "Sil";
            this.btnSil.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGüncelle
            // 
            this.btnGüncelle.Image = global::HOTELPRO2.Properties.Resources.yenile;
            this.btnGüncelle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnGüncelle.Location = new System.Drawing.Point(282, 22);
            this.btnGüncelle.Name = "btnGüncelle";
            this.btnGüncelle.Size = new System.Drawing.Size(109, 59);
            this.btnGüncelle.TabIndex = 14;
            this.btnGüncelle.Text = "Güncelle";
            this.btnGüncelle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGüncelle.UseVisualStyleBackColor = true;
            this.btnGüncelle.Click += new System.EventHandler(this.btnGüncelle_Click);
            // 
            // FrmOdemeler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(614, 457);
            this.Controls.Add(this.groupBoxİşlemler);
            this.Controls.Add(this.dataGridViewOdemeler);
            this.Controls.Add(this.grpOdemeBilgileri);
            this.Name = "FrmOdemeler";
            this.Text = "FrmOdemeler";
            this.Load += new System.EventHandler(this.FrmOdemeler_Load);
            this.grpOdemeBilgileri.ResumeLayout(false);
            this.grpOdemeBilgileri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOdemeler)).EndInit();
            this.groupBoxİşlemler.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpOdemeBilgileri;
        private System.Windows.Forms.ComboBox cmbOdemeTipi;
        private System.Windows.Forms.ComboBox cmbKonaklama;
        private System.Windows.Forms.Label lblOdemeTarihi;
        private System.Windows.Forms.Label lblOdemeTipi;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.Label lblKonaklama;
        private System.Windows.Forms.DataGridView dataGridViewOdemeler;
        private System.Windows.Forms.TextBox txtTutar;
        private System.Windows.Forms.Button btnOdemeAl;
        private System.Windows.Forms.DateTimePicker dtpOdemeTarihi;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.GroupBox groupBoxİşlemler;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGüncelle;
    }
}