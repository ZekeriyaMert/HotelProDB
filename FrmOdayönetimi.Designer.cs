namespace HOTELPRO2
{
    partial class FrmOdayönetimi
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
            this.groupBoxOdaYönetimi = new System.Windows.Forms.GroupBox();
            this.comboBoxDurumu = new System.Windows.Forms.ComboBox();
            this.comboBoxOdatipi = new System.Windows.Forms.ComboBox();
            this.txtOdano = new System.Windows.Forms.TextBox();
            this.lblDurumu = new System.Windows.Forms.Label();
            this.lblOdatipi = new System.Windows.Forms.Label();
            this.lblOdano = new System.Windows.Forms.Label();
            this.groupBoxİşlemler = new System.Windows.Forms.GroupBox();
            this.btnGeri = new System.Windows.Forms.Button();
            this.btnGüncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.dataGridViewOdayönetimi = new System.Windows.Forms.DataGridView();
            this.groupBoxOdaYönetimi.SuspendLayout();
            this.groupBoxİşlemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOdayönetimi)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxOdaYönetimi
            // 
            this.groupBoxOdaYönetimi.Controls.Add(this.comboBoxDurumu);
            this.groupBoxOdaYönetimi.Controls.Add(this.comboBoxOdatipi);
            this.groupBoxOdaYönetimi.Controls.Add(this.txtOdano);
            this.groupBoxOdaYönetimi.Controls.Add(this.lblDurumu);
            this.groupBoxOdaYönetimi.Controls.Add(this.lblOdatipi);
            this.groupBoxOdaYönetimi.Controls.Add(this.lblOdano);
            this.groupBoxOdaYönetimi.Location = new System.Drawing.Point(13, 13);
            this.groupBoxOdaYönetimi.Name = "groupBoxOdaYönetimi";
            this.groupBoxOdaYönetimi.Size = new System.Drawing.Size(467, 120);
            this.groupBoxOdaYönetimi.TabIndex = 0;
            this.groupBoxOdaYönetimi.TabStop = false;
            this.groupBoxOdaYönetimi.Text = "OdaYönetimi";
            // 
            // comboBoxDurumu
            // 
            this.comboBoxDurumu.FormattingEnabled = true;
            this.comboBoxDurumu.Location = new System.Drawing.Point(215, 90);
            this.comboBoxDurumu.Name = "comboBoxDurumu";
            this.comboBoxDurumu.Size = new System.Drawing.Size(121, 21);
            this.comboBoxDurumu.TabIndex = 5;
            // 
            // comboBoxOdatipi
            // 
            this.comboBoxOdatipi.FormattingEnabled = true;
            this.comboBoxOdatipi.Location = new System.Drawing.Point(308, 41);
            this.comboBoxOdatipi.Name = "comboBoxOdatipi";
            this.comboBoxOdatipi.Size = new System.Drawing.Size(121, 21);
            this.comboBoxOdatipi.TabIndex = 4;
            // 
            // txtOdano
            // 
            this.txtOdano.Location = new System.Drawing.Point(100, 37);
            this.txtOdano.Name = "txtOdano";
            this.txtOdano.Size = new System.Drawing.Size(100, 20);
            this.txtOdano.TabIndex = 3;
            // 
            // lblDurumu
            // 
            this.lblDurumu.AutoSize = true;
            this.lblDurumu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDurumu.Location = new System.Drawing.Point(138, 91);
            this.lblDurumu.Name = "lblDurumu";
            this.lblDurumu.Size = new System.Drawing.Size(62, 15);
            this.lblDurumu.TabIndex = 2;
            this.lblDurumu.Text = "Durumu:";
            // 
            // lblOdatipi
            // 
            this.lblOdatipi.AutoSize = true;
            this.lblOdatipi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOdatipi.Location = new System.Drawing.Point(237, 42);
            this.lblOdatipi.Name = "lblOdatipi";
            this.lblOdatipi.Size = new System.Drawing.Size(65, 15);
            this.lblOdatipi.TabIndex = 1;
            this.lblOdatipi.Text = "Oda Tipi:";
            // 
            // lblOdano
            // 
            this.lblOdano.AutoSize = true;
            this.lblOdano.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOdano.Location = new System.Drawing.Point(23, 38);
            this.lblOdano.Name = "lblOdano";
            this.lblOdano.Size = new System.Drawing.Size(57, 15);
            this.lblOdano.TabIndex = 0;
            this.lblOdano.Text = "Oda no:";
            // 
            // groupBoxİşlemler
            // 
            this.groupBoxİşlemler.Controls.Add(this.btnGeri);
            this.groupBoxİşlemler.Controls.Add(this.btnGüncelle);
            this.groupBoxİşlemler.Controls.Add(this.btnSil);
            this.groupBoxİşlemler.Controls.Add(this.btnEkle);
            this.groupBoxİşlemler.Location = new System.Drawing.Point(12, 161);
            this.groupBoxİşlemler.Name = "groupBoxİşlemler";
            this.groupBoxİşlemler.Size = new System.Drawing.Size(467, 100);
            this.groupBoxİşlemler.TabIndex = 1;
            this.groupBoxİşlemler.TabStop = false;
            this.groupBoxİşlemler.Text = "İşlemler";
            // 
            // btnGeri
            // 
            this.btnGeri.Image = global::HOTELPRO2.Properties.Resources.geri;
            this.btnGeri.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGeri.Location = new System.Drawing.Point(343, 36);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(105, 46);
            this.btnGeri.TabIndex = 3;
            this.btnGeri.Text = "Geri";
            this.btnGeri.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // btnGüncelle
            // 
            this.btnGüncelle.Image = global::HOTELPRO2.Properties.Resources.yenile;
            this.btnGüncelle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGüncelle.Location = new System.Drawing.Point(232, 36);
            this.btnGüncelle.Name = "btnGüncelle";
            this.btnGüncelle.Size = new System.Drawing.Size(105, 46);
            this.btnGüncelle.TabIndex = 2;
            this.btnGüncelle.Text = "Güncelle";
            this.btnGüncelle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGüncelle.UseVisualStyleBackColor = true;
            this.btnGüncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Image = global::HOTELPRO2.Properties.Resources.sil;
            this.btnSil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSil.Location = new System.Drawing.Point(121, 36);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(105, 46);
            this.btnSil.TabIndex = 1;
            this.btnSil.Text = "Sil";
            this.btnSil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.Image = global::HOTELPRO2.Properties.Resources.ekle;
            this.btnEkle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEkle.Location = new System.Drawing.Point(10, 36);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(105, 46);
            this.btnEkle.TabIndex = 0;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // dataGridViewOdayönetimi
            // 
            this.dataGridViewOdayönetimi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOdayönetimi.Location = new System.Drawing.Point(12, 288);
            this.dataGridViewOdayönetimi.Name = "dataGridViewOdayönetimi";
            this.dataGridViewOdayönetimi.Size = new System.Drawing.Size(468, 150);
            this.dataGridViewOdayönetimi.TabIndex = 2;
            this.dataGridViewOdayönetimi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewOdayönetimi_CellClick);
            // 
            // FrmOdayönetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(528, 450);
            this.Controls.Add(this.dataGridViewOdayönetimi);
            this.Controls.Add(this.groupBoxİşlemler);
            this.Controls.Add(this.groupBoxOdaYönetimi);
            this.Name = "FrmOdayönetimi";
            this.Text = "S";
            this.Load += new System.EventHandler(this.FrmOdayönetimi_Load);
            this.groupBoxOdaYönetimi.ResumeLayout(false);
            this.groupBoxOdaYönetimi.PerformLayout();
            this.groupBoxİşlemler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOdayönetimi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxOdaYönetimi;
        private System.Windows.Forms.GroupBox groupBoxİşlemler;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Button btnGüncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.DataGridView dataGridViewOdayönetimi;
        private System.Windows.Forms.ComboBox comboBoxDurumu;
        private System.Windows.Forms.ComboBox comboBoxOdatipi;
        private System.Windows.Forms.TextBox txtOdano;
        private System.Windows.Forms.Label lblDurumu;
        private System.Windows.Forms.Label lblOdatipi;
        private System.Windows.Forms.Label lblOdano;
    }
}