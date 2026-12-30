namespace HOTELPRO2
{
    partial class FrmRaporlar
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
            this.grpRaporFiltre = new System.Windows.Forms.GroupBox();
            this.lblToplamOzet = new System.Windows.Forms.Label();
            this.lblRaporTuru = new System.Windows.Forms.Label();
            this.cmbRaporTuru = new System.Windows.Forms.ComboBox();
            this.dataGridViewRaporlar = new System.Windows.Forms.DataGridView();
            this.groupBoxİşlemler = new System.Windows.Forms.GroupBox();
            this.btnRaporListele = new System.Windows.Forms.Button();
            this.btnGeri = new System.Windows.Forms.Button();
            this.grpRaporFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRaporlar)).BeginInit();
            this.groupBoxİşlemler.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpRaporFiltre
            // 
            this.grpRaporFiltre.Controls.Add(this.lblToplamOzet);
            this.grpRaporFiltre.Controls.Add(this.lblRaporTuru);
            this.grpRaporFiltre.Controls.Add(this.cmbRaporTuru);
            this.grpRaporFiltre.Location = new System.Drawing.Point(12, 12);
            this.grpRaporFiltre.Name = "grpRaporFiltre";
            this.grpRaporFiltre.Size = new System.Drawing.Size(495, 111);
            this.grpRaporFiltre.TabIndex = 0;
            this.grpRaporFiltre.TabStop = false;
            this.grpRaporFiltre.Text = "Rapor Filtreleme";
            // 
            // lblToplamOzet
            // 
            this.lblToplamOzet.AutoSize = true;
            this.lblToplamOzet.Location = new System.Drawing.Point(355, 46);
            this.lblToplamOzet.Name = "lblToplamOzet";
            this.lblToplamOzet.Size = new System.Drawing.Size(70, 13);
            this.lblToplamOzet.TabIndex = 1;
            this.lblToplamOzet.Text = "Toplam: 0 TL";
            // 
            // lblRaporTuru
            // 
            this.lblRaporTuru.AutoSize = true;
            this.lblRaporTuru.Location = new System.Drawing.Point(27, 41);
            this.lblRaporTuru.Name = "lblRaporTuru";
            this.lblRaporTuru.Size = new System.Drawing.Size(94, 13);
            this.lblRaporTuru.TabIndex = 0;
            this.lblRaporTuru.Text = "Rapor Türü Seçin:";
            // 
            // cmbRaporTuru
            // 
            this.cmbRaporTuru.FormattingEnabled = true;
            this.cmbRaporTuru.Location = new System.Drawing.Point(184, 38);
            this.cmbRaporTuru.Name = "cmbRaporTuru";
            this.cmbRaporTuru.Size = new System.Drawing.Size(121, 21);
            this.cmbRaporTuru.TabIndex = 1;
            // 
            // dataGridViewRaporlar
            // 
            this.dataGridViewRaporlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRaporlar.Location = new System.Drawing.Point(12, 235);
            this.dataGridViewRaporlar.Name = "dataGridViewRaporlar";
            this.dataGridViewRaporlar.Size = new System.Drawing.Size(495, 157);
            this.dataGridViewRaporlar.TabIndex = 2;
            this.dataGridViewRaporlar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewRaporlar_CellContentClick);
            // 
            // groupBoxİşlemler
            // 
            this.groupBoxİşlemler.Controls.Add(this.btnRaporListele);
            this.groupBoxİşlemler.Controls.Add(this.btnGeri);
            this.groupBoxİşlemler.Location = new System.Drawing.Point(12, 129);
            this.groupBoxİşlemler.Name = "groupBoxİşlemler";
            this.groupBoxİşlemler.Size = new System.Drawing.Size(489, 100);
            this.groupBoxİşlemler.TabIndex = 12;
            this.groupBoxİşlemler.TabStop = false;
            this.groupBoxİşlemler.Text = "İşlemler";
            // 
            // btnRaporListele
            // 
            this.btnRaporListele.Image = global::HOTELPRO2.Properties.Resources.to_do_list;
            this.btnRaporListele.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnRaporListele.Location = new System.Drawing.Point(73, 19);
            this.btnRaporListele.Name = "btnRaporListele";
            this.btnRaporListele.Size = new System.Drawing.Size(133, 55);
            this.btnRaporListele.TabIndex = 2;
            this.btnRaporListele.Text = "Raporu Getir";
            this.btnRaporListele.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnRaporListele.UseVisualStyleBackColor = true;
            this.btnRaporListele.Click += new System.EventHandler(this.btnRaporListele_Click);
            // 
            // btnGeri
            // 
            this.btnGeri.Image = global::HOTELPRO2.Properties.Resources.geri;
            this.btnGeri.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnGeri.Location = new System.Drawing.Point(292, 19);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(133, 55);
            this.btnGeri.TabIndex = 11;
            this.btnGeri.Text = "Geri";
            this.btnGeri.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // FrmRaporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 404);
            this.Controls.Add(this.groupBoxİşlemler);
            this.Controls.Add(this.dataGridViewRaporlar);
            this.Controls.Add(this.grpRaporFiltre);
            this.Name = "FrmRaporlar";
            this.Text = "FrmRaporlar";
            this.Load += new System.EventHandler(this.FrmRaporlar_Load);
            this.grpRaporFiltre.ResumeLayout(false);
            this.grpRaporFiltre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRaporlar)).EndInit();
            this.groupBoxİşlemler.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpRaporFiltre;
        private System.Windows.Forms.Label lblToplamOzet;
        private System.Windows.Forms.Label lblRaporTuru;
        private System.Windows.Forms.ComboBox cmbRaporTuru;
        private System.Windows.Forms.Button btnRaporListele;
        private System.Windows.Forms.DataGridView dataGridViewRaporlar;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.GroupBox groupBoxİşlemler;
    }
}