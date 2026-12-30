namespace HOTELPRO2
{
    partial class FrmAnasayfa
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblHOTELPRO = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.btnKonaklama = new System.Windows.Forms.Button();
            this.btnRezarvasyonlar = new System.Windows.Forms.Button();
            this.btnOdayönetimi = new System.Windows.Forms.Button();
            this.btnOdemeler = new System.Windows.Forms.Button();
            this.btnCıkıs = new System.Windows.Forms.Button();
            this.btnMüsterikayıtları = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.pnlOdaDurumu = new System.Windows.Forms.Panel();
            this.lblBakim = new System.Windows.Forms.Label();
            this.lblDoluOda = new System.Windows.Forms.Label();
            this.lblTemizlik = new System.Windows.Forms.Label();
            this.lblBosOda = new System.Windows.Forms.Label();
            this.lblOdadurumu = new System.Windows.Forms.Label();
            this.pnlYonetici = new System.Windows.Forms.Panel();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblHosgeldiniz = new System.Windows.Forms.Label();
            this.pnlTablo = new System.Windows.Forms.Panel();
            this.lblRezervasyonlar = new System.Windows.Forms.Label();
            this.dataGridViewRezervasyon = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlOdaDurumu.SuspendLayout();
            this.pnlYonetici.SuspendLayout();
            this.pnlTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRezervasyon)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblHOTELPRO);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(175, 450);
            this.panel1.TabIndex = 0;
            // 
            // lblHOTELPRO
            // 
            this.lblHOTELPRO.AutoSize = true;
            this.lblHOTELPRO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblHOTELPRO.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHOTELPRO.ForeColor = System.Drawing.SystemColors.Control;
            this.lblHOTELPRO.Location = new System.Drawing.Point(25, 20);
            this.lblHOTELPRO.Name = "lblHOTELPRO";
            this.lblHOTELPRO.Size = new System.Drawing.Size(108, 31);
            this.lblHOTELPRO.TabIndex = 1;
            this.lblHOTELPRO.Text = "HOTELPRO";
            this.lblHOTELPRO.UseCompatibleTextRendering = true;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.btnAnaSayfa);
            this.panel2.Controls.Add(this.btnKonaklama);
            this.panel2.Controls.Add(this.btnRezarvasyonlar);
            this.panel2.Controls.Add(this.btnOdayönetimi);
            this.panel2.Controls.Add(this.btnOdemeler);
            this.panel2.Controls.Add(this.btnCıkıs);
            this.panel2.Controls.Add(this.btnMüsterikayıtları);
            this.panel2.Controls.Add(this.btnRaporlar);
            this.panel2.Location = new System.Drawing.Point(0, 72);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(175, 378);
            this.panel2.TabIndex = 0;
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.ForeColor = System.Drawing.Color.Black;
            this.btnAnaSayfa.Location = new System.Drawing.Point(24, 18);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(120, 33);
            this.btnAnaSayfa.TabIndex = 1;
            this.btnAnaSayfa.Text = "AnaSayfa";
            this.btnAnaSayfa.UseVisualStyleBackColor = true;
            // 
            // btnKonaklama
            // 
            this.btnKonaklama.ForeColor = System.Drawing.Color.Black;
            this.btnKonaklama.Location = new System.Drawing.Point(24, 174);
            this.btnKonaklama.Name = "btnKonaklama";
            this.btnKonaklama.Size = new System.Drawing.Size(120, 33);
            this.btnKonaklama.TabIndex = 1;
            this.btnKonaklama.Text = "Konaklama İşlemleri";
            this.btnKonaklama.UseVisualStyleBackColor = true;
            this.btnKonaklama.Click += new System.EventHandler(this.btnKonaklama_Click);
            // 
            // btnRezarvasyonlar
            // 
            this.btnRezarvasyonlar.ForeColor = System.Drawing.Color.Black;
            this.btnRezarvasyonlar.Location = new System.Drawing.Point(24, 135);
            this.btnRezarvasyonlar.Name = "btnRezarvasyonlar";
            this.btnRezarvasyonlar.Size = new System.Drawing.Size(120, 33);
            this.btnRezarvasyonlar.TabIndex = 4;
            this.btnRezarvasyonlar.Text = "Rezarvasyonlar";
            this.btnRezarvasyonlar.UseVisualStyleBackColor = true;
            this.btnRezarvasyonlar.Click += new System.EventHandler(this.btnRezervasyonlar_Click);
            // 
            // btnOdayönetimi
            // 
            this.btnOdayönetimi.ForeColor = System.Drawing.Color.Black;
            this.btnOdayönetimi.Location = new System.Drawing.Point(24, 57);
            this.btnOdayönetimi.Name = "btnOdayönetimi";
            this.btnOdayönetimi.Size = new System.Drawing.Size(120, 33);
            this.btnOdayönetimi.TabIndex = 2;
            this.btnOdayönetimi.Text = "Odayönetimi";
            this.btnOdayönetimi.UseVisualStyleBackColor = true;
            this.btnOdayönetimi.Click += new System.EventHandler(this.btnOdaYonetimi_Click);
            // 
            // btnOdemeler
            // 
            this.btnOdemeler.ForeColor = System.Drawing.Color.Black;
            this.btnOdemeler.Location = new System.Drawing.Point(24, 213);
            this.btnOdemeler.Name = "btnOdemeler";
            this.btnOdemeler.Size = new System.Drawing.Size(120, 33);
            this.btnOdemeler.TabIndex = 2;
            this.btnOdemeler.Text = "Ödeme İşlemleri";
            this.btnOdemeler.UseVisualStyleBackColor = true;
            this.btnOdemeler.Click += new System.EventHandler(this.btnOdeme_Click);
            // 
            // btnCıkıs
            // 
            this.btnCıkıs.ForeColor = System.Drawing.Color.Black;
            this.btnCıkıs.Location = new System.Drawing.Point(24, 291);
            this.btnCıkıs.Name = "btnCıkıs";
            this.btnCıkıs.Size = new System.Drawing.Size(120, 33);
            this.btnCıkıs.TabIndex = 5;
            this.btnCıkıs.Text = "Çıkış";
            this.btnCıkıs.UseVisualStyleBackColor = true;
            this.btnCıkıs.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnMüsterikayıtları
            // 
            this.btnMüsterikayıtları.ForeColor = System.Drawing.Color.Black;
            this.btnMüsterikayıtları.Location = new System.Drawing.Point(24, 96);
            this.btnMüsterikayıtları.Name = "btnMüsterikayıtları";
            this.btnMüsterikayıtları.Size = new System.Drawing.Size(120, 33);
            this.btnMüsterikayıtları.TabIndex = 3;
            this.btnMüsterikayıtları.Text = "Müsterikayıtları";
            this.btnMüsterikayıtları.UseVisualStyleBackColor = true;
            this.btnMüsterikayıtları.Click += new System.EventHandler(this.btnMusteriKayitlari_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.ForeColor = System.Drawing.Color.Black;
            this.btnRaporlar.Location = new System.Drawing.Point(24, 252);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(120, 33);
            this.btnRaporlar.TabIndex = 3;
            this.btnRaporlar.Text = "Raporlar";
            this.btnRaporlar.UseVisualStyleBackColor = true;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // pnlOdaDurumu
            // 
            this.pnlOdaDurumu.BackColor = System.Drawing.Color.White;
            this.pnlOdaDurumu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOdaDurumu.Controls.Add(this.lblBakim);
            this.pnlOdaDurumu.Controls.Add(this.lblDoluOda);
            this.pnlOdaDurumu.Controls.Add(this.lblTemizlik);
            this.pnlOdaDurumu.Controls.Add(this.lblBosOda);
            this.pnlOdaDurumu.Controls.Add(this.lblOdadurumu);
            this.pnlOdaDurumu.Location = new System.Drawing.Point(528, 25);
            this.pnlOdaDurumu.Name = "pnlOdaDurumu";
            this.pnlOdaDurumu.Size = new System.Drawing.Size(238, 100);
            this.pnlOdaDurumu.TabIndex = 1;
            // 
            // lblBakim
            // 
            this.lblBakim.AutoSize = true;
            this.lblBakim.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblBakim.Location = new System.Drawing.Point(143, 63);
            this.lblBakim.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBakim.Name = "lblBakim";
            this.lblBakim.Size = new System.Drawing.Size(45, 13);
            this.lblBakim.TabIndex = 6;
            this.lblBakim.Text = "Bakım:0";
            // 
            // lblDoluOda
            // 
            this.lblDoluOda.AutoSize = true;
            this.lblDoluOda.ForeColor = System.Drawing.Color.IndianRed;
            this.lblDoluOda.Location = new System.Drawing.Point(140, 22);
            this.lblDoluOda.Name = "lblDoluOda";
            this.lblDoluOda.Size = new System.Drawing.Size(64, 13);
            this.lblDoluOda.TabIndex = 2;
            this.lblDoluOda.Text = "Dolu Oda: 0";
            // 
            // lblTemizlik
            // 
            this.lblTemizlik.AutoSize = true;
            this.lblTemizlik.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblTemizlik.Location = new System.Drawing.Point(140, 42);
            this.lblTemizlik.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTemizlik.Name = "lblTemizlik";
            this.lblTemizlik.Size = new System.Drawing.Size(54, 13);
            this.lblTemizlik.TabIndex = 5;
            this.lblTemizlik.Text = "Temizlik:0";
            // 
            // lblBosOda
            // 
            this.lblBosOda.AutoSize = true;
            this.lblBosOda.Location = new System.Drawing.Point(140, 4);
            this.lblBosOda.Name = "lblBosOda";
            this.lblBosOda.Size = new System.Drawing.Size(60, 13);
            this.lblBosOda.TabIndex = 2;
            this.lblBosOda.Text = "Boş Oda: 0";
            // 
            // lblOdadurumu
            // 
            this.lblOdadurumu.AutoSize = true;
            this.lblOdadurumu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOdadurumu.ForeColor = System.Drawing.Color.Black;
            this.lblOdadurumu.Location = new System.Drawing.Point(3, 40);
            this.lblOdadurumu.Name = "lblOdadurumu";
            this.lblOdadurumu.Size = new System.Drawing.Size(115, 20);
            this.lblOdadurumu.TabIndex = 2;
            this.lblOdadurumu.Text = "Oda Durumu:";
            // 
            // pnlYonetici
            // 
            this.pnlYonetici.BackColor = System.Drawing.Color.White;
            this.pnlYonetici.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlYonetici.Controls.Add(this.lblTarih);
            this.pnlYonetici.Controls.Add(this.lblHosgeldiniz);
            this.pnlYonetici.Location = new System.Drawing.Point(267, 25);
            this.pnlYonetici.Name = "pnlYonetici";
            this.pnlYonetici.Size = new System.Drawing.Size(200, 100);
            this.pnlYonetici.TabIndex = 2;
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTarih.ForeColor = System.Drawing.Color.Black;
            this.lblTarih.Location = new System.Drawing.Point(3, 49);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(140, 16);
            this.lblTarih.TabIndex = 3;
            this.lblTarih.Text = "Text: Tarih: --/--/----";
            // 
            // lblHosgeldiniz
            // 
            this.lblHosgeldiniz.AutoSize = true;
            this.lblHosgeldiniz.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHosgeldiniz.ForeColor = System.Drawing.Color.Black;
            this.lblHosgeldiniz.Location = new System.Drawing.Point(3, 16);
            this.lblHosgeldiniz.Name = "lblHosgeldiniz";
            this.lblHosgeldiniz.Size = new System.Drawing.Size(151, 16);
            this.lblHosgeldiniz.TabIndex = 3;
            this.lblHosgeldiniz.Text = "Aktif Kullanıcı: Admin";
            // 
            // pnlTablo
            // 
            this.pnlTablo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTablo.Controls.Add(this.lblRezervasyonlar);
            this.pnlTablo.Controls.Add(this.dataGridViewRezervasyon);
            this.pnlTablo.Location = new System.Drawing.Point(267, 207);
            this.pnlTablo.Name = "pnlTablo";
            this.pnlTablo.Size = new System.Drawing.Size(517, 191);
            this.pnlTablo.TabIndex = 3;
            // 
            // lblRezervasyonlar
            // 
            this.lblRezervasyonlar.AutoSize = true;
            this.lblRezervasyonlar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRezervasyonlar.ForeColor = System.Drawing.Color.Black;
            this.lblRezervasyonlar.Location = new System.Drawing.Point(201, 10);
            this.lblRezervasyonlar.Name = "lblRezervasyonlar";
            this.lblRezervasyonlar.Size = new System.Drawing.Size(132, 20);
            this.lblRezervasyonlar.TabIndex = 5;
            this.lblRezervasyonlar.Text = "Rezervasyonlar";
            // 
            // dataGridViewRezervasyon
            // 
            this.dataGridViewRezervasyon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRezervasyon.Location = new System.Drawing.Point(-1, 33);
            this.dataGridViewRezervasyon.Name = "dataGridViewRezervasyon";
            this.dataGridViewRezervasyon.Size = new System.Drawing.Size(517, 157);
            this.dataGridViewRezervasyon.TabIndex = 4;
            // 
            // FrmAnasayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 450);
            this.Controls.Add(this.pnlTablo);
            this.Controls.Add(this.pnlYonetici);
            this.Controls.Add(this.pnlOdaDurumu);
            this.Controls.Add(this.panel1);
            this.ForeColor = System.Drawing.Color.SeaGreen;
            this.Name = "FrmAnasayfa";
            this.Text = "AnaSayfa";
            this.Load += new System.EventHandler(this.FrmAnasayfa_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.pnlOdaDurumu.ResumeLayout(false);
            this.pnlOdaDurumu.PerformLayout();
            this.pnlYonetici.ResumeLayout(false);
            this.pnlYonetici.PerformLayout();
            this.pnlTablo.ResumeLayout(false);
            this.pnlTablo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRezervasyon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnCıkıs;
        private System.Windows.Forms.Button btnAnaSayfa;
        private System.Windows.Forms.Button btnRezarvasyonlar;
        private System.Windows.Forms.Button btnOdayönetimi;
        private System.Windows.Forms.Button btnMüsterikayıtları;
        private System.Windows.Forms.Button btnKonaklama;
        private System.Windows.Forms.Button btnOdemeler;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblHOTELPRO;
        private System.Windows.Forms.Panel pnlOdaDurumu;
        private System.Windows.Forms.Label lblOdadurumu;
        private System.Windows.Forms.Label lblBosOda;
        private System.Windows.Forms.Label lblDoluOda;
        private System.Windows.Forms.Panel pnlYonetici;
        private System.Windows.Forms.Label lblHosgeldiniz;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Panel pnlTablo;
        private System.Windows.Forms.DataGridView dataGridViewRezervasyon;
        private System.Windows.Forms.Label lblRezervasyonlar;
        private System.Windows.Forms.Label lblBakim;
        private System.Windows.Forms.Label lblTemizlik;
    }
}

