<%@ Page Language="C#" AutoEventWireup="true" ResponseEncoding="utf-8" EnableViewStateMac="false" %>
<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Data.SqlClient" %>

<script runat="server">
    string connStr = "Server=localhost\\FATIH;Database=SepetDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;";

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
        if (ViewState["SeciliSepetId"] == null) return;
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
</script>

<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>İstiklal Sepet Yönetimi | ASP.NET</title>
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600&display=swap" rel="stylesheet">
    <style>
        :root { --primary: #3b82f6; --secondary: #10b981; --bg: #0f172a; --glass: rgba(255, 255, 255, 0.05); --glass-border: rgba(255, 255, 255, 0.1); }
        * { box-sizing: border-box; margin: 0; padding: 0; }
        body { font-family: 'Outfit', sans-serif; background: #000000; color: #f8fafc; min-height: 100vh; display: flex; flex-direction: column; align-items: center; padding: 40px 20px; }
        .container { display: flex; gap: 30px; width: 100%; max-width: 1200px; justify-content: center; flex-wrap: wrap; }
        .panel { background: var(--glass); backdrop-filter: blur(12px); padding: 30px; border-radius: 24px; border: 1px solid var(--glass-border); flex: 1; min-width: 450px; }
        h2 { font-weight: 600; margin-bottom: 25px; font-size: 1.5rem; color: #60a5fa; border-bottom: 1px solid var(--glass-border); padding-bottom: 15px; }
        .form-group { display: flex; gap: 10px; margin-bottom: 25px; background: rgba(0,0,0,0.2); padding: 15px; border-radius: 16px; }
        input[type="text"], select { padding: 12px 16px; border: 1px solid var(--glass-border); border-radius: 12px; background: rgba(255,255,255,0.05); color: white; font-size: 0.9rem; flex: 1; }
        .btn { background: linear-gradient(135deg, var(--primary), #2563eb); color: white; cursor: pointer; border: none; font-weight: 600; padding: 12px 24px; border-radius: 12px; transition: all 0.3s; }
        .btn:hover { transform: translateY(-2px); box-shadow: 0 10px 20px rgba(59, 130, 246, 0.3); }
        .gv-style { width: 100%; border: none; margin-top: 10px; }
        .gv-style th { text-align: left; padding: 12px; color: #94a3b8; font-size: 0.8rem; text-transform: uppercase; border: none; }
        .gv-style td { padding: 14px; background: rgba(255,255,255,0.03); border-top: 1px solid var(--glass-border); color: #e2e8f0; }
        .gv-style tr:hover td { background: rgba(255,255,255,0.08); }
        .gv-style a { color: #60a5fa; text-decoration: none; margin-right: 10px; font-weight: 500; }
        .stats-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 20px; width: 100%; max-width: 1200px; margin-bottom: 30px; }
        .stat-card { background: var(--glass); padding: 20px; border-radius: 20px; border: 1px solid var(--glass-border); text-align: center; }
        .stat-value { font-size: 1.8rem; font-weight: 600; color: #60a5fa; margin: 5px 0; }
        .stat-label { color: #94a3b8; font-size: 0.8rem; text-transform: uppercase; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <header style="margin-bottom: 40px; text-align: center;">
            <h1 style="font-size: 2.5rem; font-weight: 600;">🏙️ İstiklal <span style="color: var(--primary)">Control</span> <span style="font-size: 1rem; background: #3b82f6; padding: 4px 10px; border-radius: 20px; vertical-align: middle;">PRO</span></h1>
            <p style="color: #94a3b8; margin-top: 10px;">İstiklal Veritabanı Yönetim Sistemi</p>
        </header>

        <div class="stats-grid">
            <div class="stat-card"><div class="stat-label">Aktif</div><div class="stat-value">3</div></div>
            <div class="stat-card"><div class="stat-label">Toplam Ürün</div><div class="stat-value" style="color: #10b981">12</div></div>
            <div class="stat-card"><div class="stat-label">Kasa</div><div class="stat-value" style="color: #f59e0b">168.000 ₺</div></div>
        </div>

        <div class="container">
            <div class="panel">
                <h2>📁 İstiklal Sepetleri</h2>
                <div class="form-group">
                    <asp:TextBox ID="txtMusteriAdi" runat="server" placeholder="Müşteri Adı"></asp:TextBox>
                    <asp:DropDownList ID="ddlDurum" runat="server">
                        <asp:ListItem Text="aktif" Value="aktif"></asp:ListItem>
                        <asp:ListItem Text="tamamlandi" Value="tamamlandi"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btnSepetEkle" runat="server" Text="Ekle" CssClass="btn" OnClick="btnSepetEkle_Click" />
                </div>
                <h2>🧺 İstiklal Sepet Listesi</h2>
                <asp:GridView ID="gvSepetler" runat="server" AutoGenerateColumns="False" DataKeyNames="id" OnSelectedIndexChanged="gvSepetler_SelectedIndexChanged" OnRowDeleting="gvSepetler_RowDeleting" CssClass="gv-style" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="musteri_adi" HeaderText="Müşteri" />
                        <asp:BoundField DataField="durum" HeaderText="Durum" />
                        <asp:CommandField ShowSelectButton="True" SelectText="🔍 Detay" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnSil" runat="server" CommandName="Delete" Text="🗑 Sil" ForeColor="#f87171" OnClientClick="return confirm('Sepeti silmek istediğinize emin misiniz?');" style="text-decoration:none;font-weight:bold;margin-left:10px;" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <asp:Panel ID="pnlUrunler" runat="server" CssClass="panel" Visible="false">
                <h2>📦 Detay (#<asp:Label ID="lblSeciliSepetId" runat="server"></asp:Label>)</h2>
                <div class="form-group">
                    <asp:TextBox ID="txtUrunAdi" runat="server" placeholder="Ürün"></asp:TextBox>
                    <asp:TextBox ID="txtFiyat" runat="server" placeholder="Fiyat" Width="80px"></asp:TextBox>
                    <asp:Button ID="btnUrunEkle" runat="server" Text="Ekle" CssClass="btn" style="background:var(--secondary)" OnClick="btnUrunEkle_Click" />
                </div>
                <asp:GridView ID="gvUrunler" runat="server" AutoGenerateColumns="False" DataKeyNames="id" OnRowDeleting="gvUrunler_RowDeleting" CssClass="gv-style" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="urun_adi" HeaderText="Ürün" />
                        <asp:BoundField DataField="adet" HeaderText="Adet" />
                        <asp:BoundField DataField="fiyat" HeaderText="Fiyat" DataFormatString="{0:C}" />
                        <asp:CommandField ShowDeleteButton="True" DeleteText="✕" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </div>
    </form>
</body>
</html>