using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication3
{
    public partial class SepetYonetimi : System.Web.UI.Page
    {
        // SQL Bağlantı dizesini kendine göre güncelle
        string connStr = "Server=localhost\\FATIH;Database=SepetDB;Trusted_Connection=True;TrustServerCertificate=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SepetleriYukle();
            }
        }

        private void SepetleriYukle()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM sepet ORDER BY id DESC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvSepetler.DataSource = dt;
                gvSepetler.DataBind();
            }
        }

        private void UrunleriYukle(int sepetId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM sepet_urun WHERE sepet_id = @sepet_id", conn);
                cmd.Parameters.AddWithValue("@sepet_id", sepetId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvUrunler.DataSource = dt;
                gvUrunler.DataBind();
                lblSeciliSepetId.Text = sepetId.ToString();
                pnlUrunler.Visible = true;
            }
        }

        protected void btnSepetEkle_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO sepet (musteri_adi, durum) VALUES (@ad, @durum)", conn);
                cmd.Parameters.AddWithValue("@ad", txtMusteriAdi.Text);
                cmd.Parameters.AddWithValue("@durum", ddlDurum.SelectedValue);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            txtMusteriAdi.Text = "";
            SepetleriYukle();
        }

        protected void gvSepetler_SelectedIndexChanged(object sender, EventArgs e)
        {
            int sepetId = Convert.ToInt32(gvSepetler.SelectedDataKey.Value);
            ViewState["SeciliSepetId"] = sepetId;
            UrunleriYukle(sepetId);
        }

        protected void btnUrunEkle_Click(object sender, EventArgs e)
        {
            int sepetId = (int)ViewState["SeciliSepetId"];
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO sepet_urun (sepet_id, urun_adi, adet, fiyat) VALUES (@sid, @ad, 1, @fiyat)", conn);
                cmd.Parameters.AddWithValue("@sid", sepetId);
                cmd.Parameters.AddWithValue("@ad", txtUrunAdi.Text);
                cmd.Parameters.AddWithValue("@fiyat", Convert.ToDecimal(txtFiyat.Text));
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            UrunleriYukle(sepetId);
        }

        protected void gvSepetler_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvSepetler.DataKeys[e.RowIndex].Value);
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM sepet WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            SepetleriYukle();
            pnlUrunler.Visible = false;
        }

        protected void gvUrunler_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvUrunler.DataKeys[e.RowIndex].Value);
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM sepet_urun WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            UrunleriYukle((int)ViewState["SeciliSepetId"]);
        }
    }
}