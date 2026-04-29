namespace SepetUygulamasi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        // Sepet Bileşenleri
        private System.Windows.Forms.DataGridView dgvSepet;
        private System.Windows.Forms.TextBox txtMusteriAdi;
        private System.Windows.Forms.ComboBox cmbSepetDurum;
        private System.Windows.Forms.Button btnSepetEkle;
        private System.Windows.Forms.Button btnSepetGuncelle;
        private System.Windows.Forms.Button btnSepetSil;

        // Ürün Bileşenleri
        private System.Windows.Forms.DataGridView dgvUrunler;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.NumericUpDown numAdet;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.Button btnUrunEkle;
        private System.Windows.Forms.Button btnUrunSil;

        private void InitializeComponent()
        {
            this.dgvSepet = new System.Windows.Forms.DataGridView();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.txtMusteriAdi = new System.Windows.Forms.TextBox();
            this.cmbSepetDurum = new System.Windows.Forms.ComboBox();
            this.btnSepetEkle = new System.Windows.Forms.Button();
            this.btnSepetGuncelle = new System.Windows.Forms.Button();
            this.btnSepetSil = new System.Windows.Forms.Button();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.numAdet = new System.Windows.Forms.NumericUpDown();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.btnUrunEkle = new System.Windows.Forms.Button();
            this.btnUrunSil = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAdet)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSepet
            // 
            this.dgvSepet.ColumnHeadersHeight = 40;
            this.dgvSepet.Location = new System.Drawing.Point(12, 61);
            this.dgvSepet.Name = "dgvSepet";
            this.dgvSepet.RowHeadersWidth = 72;
            this.dgvSepet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSepet.Size = new System.Drawing.Size(756, 395);
            this.dgvSepet.TabIndex = 0;
            this.dgvSepet.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSepet_CellClick);
            // 
            // dgvUrunler
            // 
            this.dgvUrunler.ColumnHeadersHeight = 40;
            this.dgvUrunler.Location = new System.Drawing.Point(12, 519);
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.RowHeadersWidth = 72;
            this.dgvUrunler.Size = new System.Drawing.Size(756, 521);
            this.dgvUrunler.TabIndex = 1;
            // 
            // txtMusteriAdi
            // 
            this.txtMusteriAdi.Location = new System.Drawing.Point(12, 20);
            this.txtMusteriAdi.Name = "txtMusteriAdi";
            this.txtMusteriAdi.PlaceholderText = "Müşteri Adı";
            this.txtMusteriAdi.Size = new System.Drawing.Size(215, 35);
            this.txtMusteriAdi.TabIndex = 2;
            // 
            // cmbSepetDurum
            // 
            this.cmbSepetDurum.Items.AddRange(new object[] {
            "aktif",
            "tamamlandi",
            "iptal"});
            this.cmbSepetDurum.Location = new System.Drawing.Point(233, 17);
            this.cmbSepetDurum.Name = "cmbSepetDurum";
            this.cmbSepetDurum.Size = new System.Drawing.Size(121, 38);
            this.cmbSepetDurum.TabIndex = 3;
            // 
            // btnSepetEkle
            // 
            this.btnSepetEkle.Location = new System.Drawing.Point(360, 17);
            this.btnSepetEkle.Name = "btnSepetEkle";
            this.btnSepetEkle.Size = new System.Drawing.Size(137, 38);
            this.btnSepetEkle.TabIndex = 4;
            this.btnSepetEkle.Text = "Sepet Aç";
            this.btnSepetEkle.Click += new System.EventHandler(this.btnSepetEkle_Click);
            // 
            // btnSepetGuncelle
            // 
            this.btnSepetGuncelle.Location = new System.Drawing.Point(0, 0);
            this.btnSepetGuncelle.Name = "btnSepetGuncelle";
            this.btnSepetGuncelle.Size = new System.Drawing.Size(75, 23);
            this.btnSepetGuncelle.TabIndex = 0;
            // 
            // btnSepetSil
            // 
            this.btnSepetSil.Location = new System.Drawing.Point(503, 20);
            this.btnSepetSil.Name = "btnSepetSil";
            this.btnSepetSil.Size = new System.Drawing.Size(115, 35);
            this.btnSepetSil.TabIndex = 5;
            this.btnSepetSil.Text = "Sepeti Sil";
            this.btnSepetSil.Click += new System.EventHandler(this.btnSepetSil_Click);
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Location = new System.Drawing.Point(12, 477);
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.PlaceholderText = "Ürün Adı";
            this.txtUrunAdi.Size = new System.Drawing.Size(100, 35);
            this.txtUrunAdi.TabIndex = 6;
            this.txtUrunAdi.TextChanged += new System.EventHandler(this.txtUrunAdi_TextChanged);
            // 
            // numAdet
            // 
            this.numAdet.Location = new System.Drawing.Point(118, 478);
            this.numAdet.Name = "numAdet";
            this.numAdet.Size = new System.Drawing.Size(120, 35);
            this.numAdet.TabIndex = 7;
            this.numAdet.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numAdet.ValueChanged += new System.EventHandler(this.numAdet_ValueChanged);
            // 
            // txtFiyat
            // 
            this.txtFiyat.Location = new System.Drawing.Point(244, 478);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.PlaceholderText = "Fiyat";
            this.txtFiyat.Size = new System.Drawing.Size(282, 35);
            this.txtFiyat.TabIndex = 8;
            this.txtFiyat.TextChanged += new System.EventHandler(this.txtFiyat_TextChanged);
            // 
            // btnUrunEkle
            // 
            this.btnUrunEkle.Location = new System.Drawing.Point(532, 478);
            this.btnUrunEkle.Name = "btnUrunEkle";
            this.btnUrunEkle.Size = new System.Drawing.Size(150, 36);
            this.btnUrunEkle.TabIndex = 9;
            this.btnUrunEkle.Text = "Ürün Ekle";
            this.btnUrunEkle.Click += new System.EventHandler(this.btnUrunEkle_Click);
            // 
            // btnUrunSil
            // 
            this.btnUrunSil.Location = new System.Drawing.Point(0, 0);
            this.btnUrunSil.Name = "btnUrunSil";
            this.btnUrunSil.Size = new System.Drawing.Size(75, 23);
            this.btnUrunSil.TabIndex = 0;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(777, 1054);
            this.Controls.Add(this.dgvSepet);
            this.Controls.Add(this.dgvUrunler);
            this.Controls.Add(this.txtMusteriAdi);
            this.Controls.Add(this.cmbSepetDurum);
            this.Controls.Add(this.btnSepetEkle);
            this.Controls.Add(this.btnSepetSil);
            this.Controls.Add(this.txtUrunAdi);
            this.Controls.Add(this.numAdet);
            this.Controls.Add(this.txtFiyat);
            this.Controls.Add(this.btnUrunEkle);
            this.Name = "Form1";
            this.Text = "Sepet & Ürün Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAdet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}