namespace HOTELPRO2
{
    partial class FrmKonaklama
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
            this.cmbRezervasyon = new System.Windows.Forms.ComboBox();
            this.grpKonaklamaBilgileri = new System.Windows.Forms.GroupBox();
            this.lblCikisTarihi = new System.Windows.Forms.Label();
            this.lblNotlar = new System.Windows.Forms.Label();
            this.lblGirisTarihi = new System.Windows.Forms.Label();
            this.txtNotlar = new System.Windows.Forms.TextBox();
            this.dtpGirisTarihi = new System.Windows.Forms.DateTimePicker();
            this.dtpCikisTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblRezervasyon = new System.Windows.Forms.Label();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.btnGirisYap = new System.Windows.Forms.Button();
            this.dataGridViewKonaklamalar = new System.Windows.Forms.DataGridView();
            this.groupBoxİşlemler = new System.Windows.Forms.GroupBox();
            this.btnGeri = new System.Windows.Forms.Button();
            this.grpKonaklamaBilgileri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKonaklamalar)).BeginInit();
            this.groupBoxİşlemler.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbRezervasyon
            // 
            this.cmbRezervasyon.FormattingEnabled = true;
            this.cmbRezervasyon.Location = new System.Drawing.Point(90, 30);
            this.cmbRezervasyon.Name = "cmbRezervasyon";
            this.cmbRezervasyon.Size = new System.Drawing.Size(121, 21);
            this.cmbRezervasyon.TabIndex = 3;
            // 
            // grpKonaklamaBilgileri
            // 
            this.grpKonaklamaBilgileri.Controls.Add(this.lblCikisTarihi);
            this.grpKonaklamaBilgileri.Controls.Add(this.lblNotlar);
            this.grpKonaklamaBilgileri.Controls.Add(this.lblGirisTarihi);
            this.grpKonaklamaBilgileri.Controls.Add(this.txtNotlar);
            this.grpKonaklamaBilgileri.Controls.Add(this.dtpGirisTarihi);
            this.grpKonaklamaBilgileri.Controls.Add(this.dtpCikisTarihi);
            this.grpKonaklamaBilgileri.Controls.Add(this.lblRezervasyon);
            this.grpKonaklamaBilgileri.Controls.Add(this.cmbRezervasyon);
            this.grpKonaklamaBilgileri.Location = new System.Drawing.Point(12, 12);
            this.grpKonaklamaBilgileri.Name = "grpKonaklamaBilgileri";
            this.grpKonaklamaBilgileri.Size = new System.Drawing.Size(532, 117);
            this.grpKonaklamaBilgileri.TabIndex = 2;
            this.grpKonaklamaBilgileri.TabStop = false;
            this.grpKonaklamaBilgileri.Text = "Konaklama";
            // 
            // lblCikisTarihi
            // 
            this.lblCikisTarihi.AutoSize = true;
            this.lblCikisTarihi.Location = new System.Drawing.Point(283, 82);
            this.lblCikisTarihi.Name = "lblCikisTarihi";
            this.lblCikisTarihi.Size = new System.Drawing.Size(61, 13);
            this.lblCikisTarihi.TabIndex = 3;
            this.lblCikisTarihi.Text = "Çıkış Tarihi:";
            // 
            // lblNotlar
            // 
            this.lblNotlar.AutoSize = true;
            this.lblNotlar.Location = new System.Drawing.Point(17, 87);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new System.Drawing.Size(53, 13);
            this.lblNotlar.TabIndex = 2;
            this.lblNotlar.Text = "Açıklama:";
            // 
            // lblGirisTarihi
            // 
            this.lblGirisTarihi.AutoSize = true;
            this.lblGirisTarihi.Location = new System.Drawing.Point(283, 30);
            this.lblGirisTarihi.Name = "lblGirisTarihi";
            this.lblGirisTarihi.Size = new System.Drawing.Size(59, 13);
            this.lblGirisTarihi.TabIndex = 1;
            this.lblGirisTarihi.Text = "Giriş Tarihi:";
            // 
            // txtNotlar
            // 
            this.txtNotlar.Location = new System.Drawing.Point(90, 82);
            this.txtNotlar.Multiline = true;
            this.txtNotlar.Name = "txtNotlar";
            this.txtNotlar.Size = new System.Drawing.Size(107, 25);
            this.txtNotlar.TabIndex = 6;
            // 
            // dtpGirisTarihi
            // 
            this.dtpGirisTarihi.Location = new System.Drawing.Point(346, 27);
            this.dtpGirisTarihi.Name = "dtpGirisTarihi";
            this.dtpGirisTarihi.Size = new System.Drawing.Size(169, 20);
            this.dtpGirisTarihi.TabIndex = 4;
            // 
            // dtpCikisTarihi
            // 
            this.dtpCikisTarihi.Location = new System.Drawing.Point(350, 75);
            this.dtpCikisTarihi.Name = "dtpCikisTarihi";
            this.dtpCikisTarihi.Size = new System.Drawing.Size(169, 20);
            this.dtpCikisTarihi.TabIndex = 5;
            // 
            // lblRezervasyon
            // 
            this.lblRezervasyon.AutoSize = true;
            this.lblRezervasyon.Location = new System.Drawing.Point(17, 33);
            this.lblRezervasyon.Name = "lblRezervasyon";
            this.lblRezervasyon.Size = new System.Drawing.Size(72, 13);
            this.lblRezervasyon.TabIndex = 0;
            this.lblRezervasyon.Text = "Rezervasyon:";
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.Location = new System.Drawing.Point(182, 19);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(85, 54);
            this.btnCikisYap.TabIndex = 8;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // btnGirisYap
            // 
            this.btnGirisYap.Location = new System.Drawing.Point(53, 19);
            this.btnGirisYap.Name = "btnGirisYap";
            this.btnGirisYap.Size = new System.Drawing.Size(85, 54);
            this.btnGirisYap.TabIndex = 7;
            this.btnGirisYap.Text = "Giriş Yap";
            this.btnGirisYap.UseVisualStyleBackColor = true;
            this.btnGirisYap.Click += new System.EventHandler(this.btnGirisYap_Click);
            // 
            // dataGridViewKonaklamalar
            // 
            this.dataGridViewKonaklamalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewKonaklamalar.Location = new System.Drawing.Point(12, 232);
            this.dataGridViewKonaklamalar.Name = "dataGridViewKonaklamalar";
            this.dataGridViewKonaklamalar.Size = new System.Drawing.Size(532, 150);
            this.dataGridViewKonaklamalar.TabIndex = 9;
            this.dataGridViewKonaklamalar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewKonaklamalar_CellClick);
            // 
            // groupBoxİşlemler
            // 
            this.groupBoxİşlemler.Controls.Add(this.btnGirisYap);
            this.groupBoxİşlemler.Controls.Add(this.btnGeri);
            this.groupBoxİşlemler.Controls.Add(this.btnCikisYap);
            this.groupBoxİşlemler.Location = new System.Drawing.Point(12, 135);
            this.groupBoxİşlemler.Name = "groupBoxİşlemler";
            this.groupBoxİşlemler.Size = new System.Drawing.Size(532, 91);
            this.groupBoxİşlemler.TabIndex = 11;
            this.groupBoxİşlemler.TabStop = false;
            this.groupBoxİşlemler.Text = "İşlemler";
            // 
            // btnGeri
            // 
            this.btnGeri.Image = global::HOTELPRO2.Properties.Resources.geri;
            this.btnGeri.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnGeri.Location = new System.Drawing.Point(299, 19);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(85, 54);
            this.btnGeri.TabIndex = 10;
            this.btnGeri.Text = "Geri";
            this.btnGeri.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // FrmKonaklama
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(570, 394);
            this.Controls.Add(this.groupBoxİşlemler);
            this.Controls.Add(this.dataGridViewKonaklamalar);
            this.Controls.Add(this.grpKonaklamaBilgileri);
            this.Name = "FrmKonaklama";
            this.Text = "FrmKonaklama";
            this.Load += new System.EventHandler(this.FrmKonaklama_Load);
            this.grpKonaklamaBilgileri.ResumeLayout(false);
            this.grpKonaklamaBilgileri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKonaklamalar)).EndInit();
            this.groupBoxİşlemler.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbRezervasyon;
        private System.Windows.Forms.GroupBox grpKonaklamaBilgileri;
        private System.Windows.Forms.Label lblCikisTarihi;
        private System.Windows.Forms.Label lblNotlar;
        private System.Windows.Forms.Label lblGirisTarihi;
        private System.Windows.Forms.Label lblRezervasyon;
        private System.Windows.Forms.DateTimePicker dtpGirisTarihi;
        private System.Windows.Forms.DateTimePicker dtpCikisTarihi;
        private System.Windows.Forms.TextBox txtNotlar;
        private System.Windows.Forms.Button btnGirisYap;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.DataGridView dataGridViewKonaklamalar;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.GroupBox groupBoxİşlemler;
    }
}