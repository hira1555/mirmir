namespace mirmirOtomasyon
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnHayvanlar = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnSahiplendirme = new System.Windows.Forms.Button();
            this.btnBagislar = new System.Windows.Forms.Button();
            this.btnVeteriner = new System.Windows.Forms.Button();
            this.btnMesajlar = new System.Windows.Forms.Button();
            this.dgvListe = new System.Windows.Forms.DataGridView();
            this.btnKullanicilar = new System.Windows.Forms.Button();
            this.btnKampanyalar = new System.Windows.Forms.Button();
            this.btnHayvanFotograflari = new System.Windows.Forms.Button();
            this.btnHayvanGuncellemeleri = new System.Windows.Forms.Button();
            this.btnKullaniciAdresleri = new System.Windows.Forms.Button();
            this.btnPetTaksi = new System.Windows.Forms.Button();
            this.btnSaglikDurumu = new System.Windows.Forms.Button();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.btnHayvanEkle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtBilgi = new System.Windows.Forms.TextBox();
            this.txtSil = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListe)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Ravie", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(82)))), ((int)(((byte)(118)))));
            this.label1.Location = new System.Drawing.Point(120, 100);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(829, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "mırmır Hayvan Sahiplendirme Sistemi";
            // 
            // btnHayvanlar
            // 
            this.btnHayvanlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(201)))), ((int)(((byte)(216)))));
            this.btnHayvanlar.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHayvanlar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnHayvanlar.Location = new System.Drawing.Point(20, 200);
            this.btnHayvanlar.Margin = new System.Windows.Forms.Padding(4);
            this.btnHayvanlar.Name = "btnHayvanlar";
            this.btnHayvanlar.Size = new System.Drawing.Size(225, 56);
            this.btnHayvanlar.TabIndex = 1;
            this.btnHayvanlar.Text = "Hayvanlar";
            this.btnHayvanlar.UseVisualStyleBackColor = false;
            this.btnHayvanlar.Click += new System.EventHandler(this.btnHayvanlar_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(166)))), ((int)(((byte)(193)))));
            this.btnCikis.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCikis.ForeColor = System.Drawing.SystemColors.Window;
            this.btnCikis.Location = new System.Drawing.Point(989, 73);
            this.btnCikis.Margin = new System.Windows.Forms.Padding(4);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(140, 56);
            this.btnCikis.TabIndex = 2;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnSahiplendirme
            // 
            this.btnSahiplendirme.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(221)))), ((int)(((byte)(187)))));
            this.btnSahiplendirme.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSahiplendirme.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnSahiplendirme.Location = new System.Drawing.Point(20, 265);
            this.btnSahiplendirme.Margin = new System.Windows.Forms.Padding(4);
            this.btnSahiplendirme.Name = "btnSahiplendirme";
            this.btnSahiplendirme.Size = new System.Drawing.Size(225, 56);
            this.btnSahiplendirme.TabIndex = 3;
            this.btnSahiplendirme.Text = "Sahiplendirme Talepleri";
            this.btnSahiplendirme.UseVisualStyleBackColor = false;
            this.btnSahiplendirme.Click += new System.EventHandler(this.btnSahiplendirme_Click);
            // 
            // btnBagislar
            // 
            this.btnBagislar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(230)))), ((int)(((byte)(169)))));
            this.btnBagislar.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBagislar.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnBagislar.Location = new System.Drawing.Point(20, 460);
            this.btnBagislar.Margin = new System.Windows.Forms.Padding(4);
            this.btnBagislar.Name = "btnBagislar";
            this.btnBagislar.Size = new System.Drawing.Size(225, 56);
            this.btnBagislar.TabIndex = 4;
            this.btnBagislar.Text = "Bağışlar";
            this.btnBagislar.UseVisualStyleBackColor = false;
            this.btnBagislar.Click += new System.EventHandler(this.btnBagislar_Click);
            // 
            // btnVeteriner
            // 
            this.btnVeteriner.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnVeteriner.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVeteriner.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnVeteriner.Location = new System.Drawing.Point(250, 525);
            this.btnVeteriner.Margin = new System.Windows.Forms.Padding(4);
            this.btnVeteriner.Name = "btnVeteriner";
            this.btnVeteriner.Size = new System.Drawing.Size(225, 56);
            this.btnVeteriner.TabIndex = 5;
            this.btnVeteriner.Text = "Veteriner Kayıtları";
            this.btnVeteriner.UseVisualStyleBackColor = false;
            this.btnVeteriner.Click += new System.EventHandler(this.btnVeteriner_Click);
            // 
            // btnMesajlar
            // 
            this.btnMesajlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(232)))), ((int)(((byte)(224)))));
            this.btnMesajlar.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMesajlar.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnMesajlar.Location = new System.Drawing.Point(250, 265);
            this.btnMesajlar.Margin = new System.Windows.Forms.Padding(4);
            this.btnMesajlar.Name = "btnMesajlar";
            this.btnMesajlar.Size = new System.Drawing.Size(225, 56);
            this.btnMesajlar.TabIndex = 6;
            this.btnMesajlar.Text = "Mesajlar";
            this.btnMesajlar.UseVisualStyleBackColor = false;
            this.btnMesajlar.Click += new System.EventHandler(this.btnMesajlar_Click);
            // 
            // dgvListe
            // 
            this.dgvListe.AllowUserToAddRows = false;
            this.dgvListe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvListe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvListe.BackgroundColor = System.Drawing.SystemColors.Info;
            this.dgvListe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListe.Location = new System.Drawing.Point(519, 202);
            this.dgvListe.Margin = new System.Windows.Forms.Padding(4);
            this.dgvListe.MultiSelect = false;
            this.dgvListe.Name = "dgvListe";
            this.dgvListe.ReadOnly = true;
            this.dgvListe.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvListe.RowHeadersVisible = false;
            this.dgvListe.RowHeadersWidth = 51;
            this.dgvListe.RowTemplate.Height = 24;
            this.dgvListe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListe.Size = new System.Drawing.Size(600, 400);
            this.dgvListe.TabIndex = 7;
            // 
            // btnKullanicilar
            // 
            this.btnKullanicilar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(208)))), ((int)(((byte)(244)))));
            this.btnKullanicilar.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKullanicilar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnKullanicilar.Location = new System.Drawing.Point(250, 200);
            this.btnKullanicilar.Margin = new System.Windows.Forms.Padding(4);
            this.btnKullanicilar.Name = "btnKullanicilar";
            this.btnKullanicilar.Size = new System.Drawing.Size(225, 56);
            this.btnKullanicilar.TabIndex = 8;
            this.btnKullanicilar.Text = "Kullanıcılar";
            this.btnKullanicilar.UseVisualStyleBackColor = false;
            this.btnKullanicilar.Click += new System.EventHandler(this.btnKullanicilar_Click);
            // 
            // btnKampanyalar
            // 
            this.btnKampanyalar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(237)))), ((int)(((byte)(185)))));
            this.btnKampanyalar.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKampanyalar.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnKampanyalar.Location = new System.Drawing.Point(250, 460);
            this.btnKampanyalar.Margin = new System.Windows.Forms.Padding(4);
            this.btnKampanyalar.Name = "btnKampanyalar";
            this.btnKampanyalar.Size = new System.Drawing.Size(225, 56);
            this.btnKampanyalar.TabIndex = 9;
            this.btnKampanyalar.Text = "Yardım Kampanyaları";
            this.btnKampanyalar.UseVisualStyleBackColor = false;
            this.btnKampanyalar.Click += new System.EventHandler(this.btnKampanyalar_Click);
            // 
            // btnHayvanFotograflari
            // 
            this.btnHayvanFotograflari.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(213)))), ((int)(((byte)(203)))));
            this.btnHayvanFotograflari.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHayvanFotograflari.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnHayvanFotograflari.Location = new System.Drawing.Point(20, 330);
            this.btnHayvanFotograflari.Margin = new System.Windows.Forms.Padding(4);
            this.btnHayvanFotograflari.Name = "btnHayvanFotograflari";
            this.btnHayvanFotograflari.Size = new System.Drawing.Size(225, 56);
            this.btnHayvanFotograflari.TabIndex = 10;
            this.btnHayvanFotograflari.Text = "Hayvan Fotoğraflari";
            this.btnHayvanFotograflari.UseVisualStyleBackColor = false;
            this.btnHayvanFotograflari.Click += new System.EventHandler(this.btnHayvanFotograflari_Click);
            // 
            // btnHayvanGuncellemeleri
            // 
            this.btnHayvanGuncellemeleri.BackColor = System.Drawing.Color.SteelBlue;
            this.btnHayvanGuncellemeleri.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHayvanGuncellemeleri.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnHayvanGuncellemeleri.Location = new System.Drawing.Point(20, 395);
            this.btnHayvanGuncellemeleri.Margin = new System.Windows.Forms.Padding(4);
            this.btnHayvanGuncellemeleri.Name = "btnHayvanGuncellemeleri";
            this.btnHayvanGuncellemeleri.Size = new System.Drawing.Size(225, 56);
            this.btnHayvanGuncellemeleri.TabIndex = 11;
            this.btnHayvanGuncellemeleri.Text = "Hayvan Güncellemeleri";
            this.btnHayvanGuncellemeleri.UseVisualStyleBackColor = false;
            this.btnHayvanGuncellemeleri.Click += new System.EventHandler(this.btnHayvanGuncellemeleri_Click);
            // 
            // btnKullaniciAdresleri
            // 
            this.btnKullaniciAdresleri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(237)))), ((int)(((byte)(235)))));
            this.btnKullaniciAdresleri.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKullaniciAdresleri.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnKullaniciAdresleri.Location = new System.Drawing.Point(250, 395);
            this.btnKullaniciAdresleri.Margin = new System.Windows.Forms.Padding(4);
            this.btnKullaniciAdresleri.Name = "btnKullaniciAdresleri";
            this.btnKullaniciAdresleri.Size = new System.Drawing.Size(225, 56);
            this.btnKullaniciAdresleri.TabIndex = 12;
            this.btnKullaniciAdresleri.Text = "Kullanıcı Adresleri";
            this.btnKullaniciAdresleri.UseVisualStyleBackColor = false;
            this.btnKullaniciAdresleri.Click += new System.EventHandler(this.btnKullaniciAdresleri_Click);
            // 
            // btnPetTaksi
            // 
            this.btnPetTaksi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(226)))), ((int)(((byte)(248)))));
            this.btnPetTaksi.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPetTaksi.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnPetTaksi.Location = new System.Drawing.Point(20, 525);
            this.btnPetTaksi.Margin = new System.Windows.Forms.Padding(4);
            this.btnPetTaksi.Name = "btnPetTaksi";
            this.btnPetTaksi.Size = new System.Drawing.Size(225, 56);
            this.btnPetTaksi.TabIndex = 13;
            this.btnPetTaksi.Text = "Pet Taksi";
            this.btnPetTaksi.UseVisualStyleBackColor = false;
            this.btnPetTaksi.Click += new System.EventHandler(this.btnPetTaksi_Click);
            // 
            // btnSaglikDurumu
            // 
            this.btnSaglikDurumu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(213)))), ((int)(((byte)(245)))));
            this.btnSaglikDurumu.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaglikDurumu.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnSaglikDurumu.Location = new System.Drawing.Point(250, 330);
            this.btnSaglikDurumu.Margin = new System.Windows.Forms.Padding(4);
            this.btnSaglikDurumu.Name = "btnSaglikDurumu";
            this.btnSaglikDurumu.Size = new System.Drawing.Size(225, 56);
            this.btnSaglikDurumu.TabIndex = 14;
            this.btnSaglikDurumu.Text = "Sağlık Durumu";
            this.btnSaglikDurumu.UseVisualStyleBackColor = false;
            this.btnSaglikDurumu.Click += new System.EventHandler(this.btnSaglikDurumu_Click);
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Poor Richard", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAciklama.ForeColor = System.Drawing.Color.LightCoral;
            this.lblAciklama.Location = new System.Drawing.Point(385, 140);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(245, 23);
            this.lblAciklama.TabIndex = 15;
            this.lblAciklama.Text = "Her can dosta sıcak bir yuva";
            this.lblAciklama.Click += new System.EventHandler(this.lblAciklama_Click);
            // 
            // btnHayvanEkle
            // 
            this.btnHayvanEkle.BackColor = System.Drawing.Color.LightPink;
            this.btnHayvanEkle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnHayvanEkle.Location = new System.Drawing.Point(1009, 609);
            this.btnHayvanEkle.Name = "btnHayvanEkle";
            this.btnHayvanEkle.Size = new System.Drawing.Size(92, 60);
            this.btnHayvanEkle.TabIndex = 16;
            this.btnHayvanEkle.Text = "Hayvan Ekle";
            this.btnHayvanEkle.UseVisualStyleBackColor = false;
            this.btnHayvanEkle.Click += new System.EventHandler(this.btnHayvanEkle_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.Plum;
            this.btnEkle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnEkle.Location = new System.Drawing.Point(20, 588);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(136, 27);
            this.btnEkle.TabIndex = 17;
            this.btnEkle.Text = "Yeni Kayıt Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.Thistle;
            this.btnGuncelle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnGuncelle.Location = new System.Drawing.Point(20, 621);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(136, 29);
            this.btnGuncelle.TabIndex = 18;
            this.btnGuncelle.Text = "Kaydı Guncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.LightCyan;
            this.btnSil.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSil.Location = new System.Drawing.Point(20, 653);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(136, 26);
            this.btnSil.TabIndex = 19;
            this.btnSil.Text = "Kaydı Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(274, 609);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(100, 27);
            this.txtID.TabIndex = 20;
            // 
            // txtBilgi
            // 
            this.txtBilgi.Location = new System.Drawing.Point(274, 588);
            this.txtBilgi.Name = "txtBilgi";
            this.txtBilgi.Size = new System.Drawing.Size(100, 27);
            this.txtBilgi.TabIndex = 22;
            // 
            // txtSil
            // 
            this.txtSil.Location = new System.Drawing.Point(274, 642);
            this.txtSil.Name = "txtSil";
            this.txtSil.Size = new System.Drawing.Size(100, 27);
            this.txtSil.TabIndex = 23;
            this.txtSil.Text = "ID Giriniz";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(1132, 681);
            this.Controls.Add(this.txtSil);
            this.Controls.Add(this.txtBilgi);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.btnHayvanEkle);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.btnSaglikDurumu);
            this.Controls.Add(this.btnPetTaksi);
            this.Controls.Add(this.btnKullaniciAdresleri);
            this.Controls.Add(this.btnHayvanGuncellemeleri);
            this.Controls.Add(this.btnHayvanFotograflari);
            this.Controls.Add(this.btnKampanyalar);
            this.Controls.Add(this.btnKullanicilar);
            this.Controls.Add(this.dgvListe);
            this.Controls.Add(this.btnMesajlar);
            this.Controls.Add(this.btnVeteriner);
            this.Controls.Add(this.btnBagislar);
            this.Controls.Add(this.btnSahiplendirme);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnHayvanlar);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Poor Richard", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "mırmır - Hayvan Sahiplendirme Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnHayvanlar;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnSahiplendirme;
        private System.Windows.Forms.Button btnBagislar;
        private System.Windows.Forms.Button btnVeteriner;
        private System.Windows.Forms.Button btnMesajlar;
        private System.Windows.Forms.DataGridView dgvListe;
        private System.Windows.Forms.Button btnKullanicilar;
        private System.Windows.Forms.Button btnKampanyalar;
        private System.Windows.Forms.Button btnHayvanFotograflari;
        private System.Windows.Forms.Button btnHayvanGuncellemeleri;
        private System.Windows.Forms.Button btnKullaniciAdresleri;
        private System.Windows.Forms.Button btnPetTaksi;
        private System.Windows.Forms.Button btnSaglikDurumu;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Button btnHayvanEkle;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtBilgi;
        private System.Windows.Forms.TextBox txtSil;
    }
}

