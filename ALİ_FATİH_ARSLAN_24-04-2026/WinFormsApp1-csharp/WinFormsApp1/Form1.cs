using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace SepetUygulamasi
{
    public partial class Form1 : Form
    {
        string connStr = "Server=localhost\\FATIH;Database=SepetDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;";
        int selectedSepetId = -1;

        public Form1()
        {
            InitializeComponent();
            styleUI();
            SepetleriGetir();
        }

        private void styleUI()
        {
            this.Text = "🏙️ İstiklal Enterprise Yönetim | WinForms";
            this.BackColor = System.Drawing.Color.Black;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;

            ConfigureGrid(dgvSepet);
            ConfigureGrid(dgvUrunler);

            btnSepetEkle.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            btnSepetEkle.FlatStyle = FlatStyle.Flat;
            btnSepetEkle.Text = "İstiklal Sepet Ekle";

            btnUrunEkle.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            btnUrunEkle.FlatStyle = FlatStyle.Flat;
            btnUrunEkle.Text = "Ürün Ekle";

            btnUrunSil.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            btnUrunSil.FlatStyle = FlatStyle.Flat;
            btnUrunSil.Text = "Sil";
            btnUrunSil.Size = new System.Drawing.Size(60, 35);
            btnUrunSil.Location = new System.Drawing.Point(690, 478);
            if (!this.Controls.Contains(btnUrunSil)) this.Controls.Add(btnUrunSil);
            btnUrunSil.Click += (s, e) => {
                if (dgvUrunler.SelectedRows.Count > 0) {
                    int id = Convert.ToInt32(dgvUrunler.SelectedRows[0].Cells["id"].Value);
                    using (SqlConnection conn = new SqlConnection(connStr)) {
                        SqlCommand cmd = new SqlCommand("DELETE FROM sepet_urun WHERE id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    UrunleriGetir(selectedSepetId);
                }
            };

            btnSepetSil.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            btnSepetSil.FlatStyle = FlatStyle.Flat;
            btnSepetSil.Text = "İstiklal Sepeti Sil";
            btnSepetSil.Size = new System.Drawing.Size(120, 35);
            btnSepetSil.Location = new System.Drawing.Point(620, 20);
        }

        private void ConfigureGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = System.Drawing.Color.FromArgb(20, 20, 20);
            dgv.BorderStyle = BorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            dgv.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Black;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
        }

        private void SepetleriGetir()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT id, musteri_adi, durum FROM sepet", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSepet.DataSource = dt;
            }
        }

        private void UrunleriGetir(int sepetId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT id, urun_adi, fiyat FROM sepet_urun WHERE sepet_id = " + sepetId, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUrunler.DataSource = dt;
            }
        }

        private void btnSepetEkle_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO sepet (musteri_adi, durum) VALUES (@ad, 'aktif')", conn);
                cmd.Parameters.AddWithValue("@ad", txtMusteriAdi.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            SepetleriGetir();
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            if (selectedSepetId == -1) return;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO sepet_urun (sepet_id, urun_adi, adet, fiyat) VALUES (@sid, @ad, 1, @fiyat)", conn);
                cmd.Parameters.AddWithValue("@sid", selectedSepetId);
                cmd.Parameters.AddWithValue("@ad", txtUrunAdi.Text);
                cmd.Parameters.AddWithValue("@fiyat", txtFiyat.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            UrunleriGetir(selectedSepetId);
        }

        private void dgvSepet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedSepetId = Convert.ToInt32(dgvSepet.Rows[e.RowIndex].Cells["id"].Value);
                UrunleriGetir(selectedSepetId);
            }
        }

        private void btnSepetSil_Click(object sender, EventArgs e)
        {
            if (dgvSepet.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvSepet.SelectedRows[0].Cells["id"].Value);
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM sepet WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                SepetleriGetir();
            }
        }

        private void txtUrunAdi_TextChanged(object sender, EventArgs e) { }
        private void numAdet_ValueChanged(object sender, EventArgs e) { }
        private void txtFiyat_TextChanged(object sender, EventArgs e) { }
    }
}