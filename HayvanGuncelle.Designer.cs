namespace mirmirOtomasyon
{
    partial class HayvanGuncelle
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
            this.lblHayvanID = new System.Windows.Forms.Label();
            this.txtHayvanID = new System.Windows.Forms.TextBox();
            this.btnGetir = new System.Windows.Forms.Button();
            this.dgvHayvanlar = new System.Windows.Forms.DataGridView();
            this.lblTur = new System.Windows.Forms.Label();
            this.lblIrk = new System.Windows.Forms.Label();
            this.lblYas = new System.Windows.Forms.Label();
            this.lblCinsiyet = new System.Windows.Forms.Label();
            this.txtTur = new System.Windows.Forms.TextBox();
            this.txtIrk = new System.Windows.Forms.TextBox();
            this.txtYas = new System.Windows.Forms.TextBox();
            this.txtCinsiyet = new System.Windows.Forms.TextBox();
            this.txtHayvanAdi = new System.Windows.Forms.TextBox();
            this.lblHayvanAdi = new System.Windows.Forms.Label();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHayvanlar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHayvanID
            // 
            this.lblHayvanID.AutoSize = true;
            this.lblHayvanID.Location = new System.Drawing.Point(49, 43);
            this.lblHayvanID.Name = "lblHayvanID";
            this.lblHayvanID.Size = new System.Drawing.Size(70, 16);
            this.lblHayvanID.TabIndex = 0;
            this.lblHayvanID.Text = "Hayvan ID";
            // 
            // txtHayvanID
            // 
            this.txtHayvanID.Location = new System.Drawing.Point(231, 43);
            this.txtHayvanID.Name = "txtHayvanID";
            this.txtHayvanID.Size = new System.Drawing.Size(100, 22);
            this.txtHayvanID.TabIndex = 1;
            // 
            // btnGetir
            // 
            this.btnGetir.Location = new System.Drawing.Point(404, 39);
            this.btnGetir.Name = "btnGetir";
            this.btnGetir.Size = new System.Drawing.Size(96, 26);
            this.btnGetir.TabIndex = 2;
            this.btnGetir.Text = "Getir";
            this.btnGetir.UseVisualStyleBackColor = true;
            this.btnGetir.Click += new System.EventHandler(this.btnGetir_Click);
            // 
            // dgvHayvanlar
            // 
            this.dgvHayvanlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHayvanlar.Location = new System.Drawing.Point(2, 264);
            this.dgvHayvanlar.Name = "dgvHayvanlar";
            this.dgvHayvanlar.RowHeadersWidth = 51;
            this.dgvHayvanlar.RowTemplate.Height = 24;
            this.dgvHayvanlar.Size = new System.Drawing.Size(797, 135);
            this.dgvHayvanlar.TabIndex = 3;
            this.dgvHayvanlar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHayvanlar_CellContentClick);
            // 
            // lblTur
            // 
            this.lblTur.AutoSize = true;
            this.lblTur.Location = new System.Drawing.Point(49, 134);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(27, 16);
            this.lblTur.TabIndex = 4;
            this.lblTur.Text = "Tür";
            // 
            // lblIrk
            // 
            this.lblIrk.AutoSize = true;
            this.lblIrk.Location = new System.Drawing.Point(49, 182);
            this.lblIrk.Name = "lblIrk";
            this.lblIrk.Size = new System.Drawing.Size(21, 16);
            this.lblIrk.TabIndex = 5;
            this.lblIrk.Text = "Irk";
            // 
            // lblYas
            // 
            this.lblYas.AutoSize = true;
            this.lblYas.Location = new System.Drawing.Point(401, 131);
            this.lblYas.Name = "lblYas";
            this.lblYas.Size = new System.Drawing.Size(31, 16);
            this.lblYas.TabIndex = 7;
            this.lblYas.Text = "Yaş";
            // 
            // lblCinsiyet
            // 
            this.lblCinsiyet.AutoSize = true;
            this.lblCinsiyet.Location = new System.Drawing.Point(401, 176);
            this.lblCinsiyet.Name = "lblCinsiyet";
            this.lblCinsiyet.Size = new System.Drawing.Size(54, 16);
            this.lblCinsiyet.TabIndex = 8;
            this.lblCinsiyet.Text = "Cinsiyet";
            // 
            // txtTur
            // 
            this.txtTur.Location = new System.Drawing.Point(231, 131);
            this.txtTur.Name = "txtTur";
            this.txtTur.Size = new System.Drawing.Size(100, 22);
            this.txtTur.TabIndex = 9;
            // 
            // txtIrk
            // 
            this.txtIrk.Location = new System.Drawing.Point(231, 176);
            this.txtIrk.Name = "txtIrk";
            this.txtIrk.Size = new System.Drawing.Size(100, 22);
            this.txtIrk.TabIndex = 10;
            // 
            // txtYas
            // 
            this.txtYas.Location = new System.Drawing.Point(557, 128);
            this.txtYas.Name = "txtYas";
            this.txtYas.Size = new System.Drawing.Size(100, 22);
            this.txtYas.TabIndex = 12;
            // 
            // txtCinsiyet
            // 
            this.txtCinsiyet.Location = new System.Drawing.Point(557, 173);
            this.txtCinsiyet.Name = "txtCinsiyet";
            this.txtCinsiyet.Size = new System.Drawing.Size(100, 22);
            this.txtCinsiyet.TabIndex = 13;
            // 
            // txtHayvanAdi
            // 
            this.txtHayvanAdi.Location = new System.Drawing.Point(231, 86);
            this.txtHayvanAdi.Name = "txtHayvanAdi";
            this.txtHayvanAdi.Size = new System.Drawing.Size(100, 22);
            this.txtHayvanAdi.TabIndex = 14;
            // 
            // lblHayvanAdi
            // 
            this.lblHayvanAdi.AutoSize = true;
            this.lblHayvanAdi.Location = new System.Drawing.Point(49, 92);
            this.lblHayvanAdi.Name = "lblHayvanAdi";
            this.lblHayvanAdi.Size = new System.Drawing.Size(77, 16);
            this.lblHayvanAdi.TabIndex = 15;
            this.lblHayvanAdi.Text = "Hayvan Adı";
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(582, 415);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(75, 23);
            this.btnGuncelle.TabIndex = 16;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.Location = new System.Drawing.Point(690, 415);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(75, 23);
            this.btnKapat.TabIndex = 17;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // HayvanGuncelle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.lblHayvanAdi);
            this.Controls.Add(this.txtHayvanAdi);
            this.Controls.Add(this.txtCinsiyet);
            this.Controls.Add(this.txtYas);
            this.Controls.Add(this.txtIrk);
            this.Controls.Add(this.txtTur);
            this.Controls.Add(this.lblCinsiyet);
            this.Controls.Add(this.lblYas);
            this.Controls.Add(this.lblIrk);
            this.Controls.Add(this.lblTur);
            this.Controls.Add(this.dgvHayvanlar);
            this.Controls.Add(this.btnGetir);
            this.Controls.Add(this.txtHayvanID);
            this.Controls.Add(this.lblHayvanID);
            this.Name = "HayvanGuncelle";
            this.Text = "HayvanGuncelle";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHayvanlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHayvanID;
        private System.Windows.Forms.TextBox txtHayvanID;
        private System.Windows.Forms.Button btnGetir;
        private System.Windows.Forms.DataGridView dgvHayvanlar;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.Label lblIrk;
        private System.Windows.Forms.Label lblYas;
        private System.Windows.Forms.Label lblCinsiyet;
        private System.Windows.Forms.TextBox txtTur;
        private System.Windows.Forms.TextBox txtIrk;
        private System.Windows.Forms.TextBox txtYas;
        private System.Windows.Forms.TextBox txtCinsiyet;
        private System.Windows.Forms.TextBox txtHayvanAdi;
        private System.Windows.Forms.Label lblHayvanAdi;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnKapat;
    }
}