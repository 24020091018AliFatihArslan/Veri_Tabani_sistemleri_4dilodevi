using System.Configuration;
using System.Data.SqlClient;
using System.Data;

public class VeriTabani
{
    public static string BaglantiYolu = ConfigurationManager.ConnectionStrings["VTBaglanti"].ConnectionString;

    public static void KomutCalistir(string sql, SqlParameter[] parametreler)
    {
        using (SqlConnection conn = new SqlConnection(BaglantiYolu))
        {
            SqlCommand cmd = new SqlCommand(sql, conn);
            if (parametreler != null) cmd.Parameters.AddRange(parametreler);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public static DataTable VeriGetir(string sql, SqlParameter[] parametreler = null)
    {
        using (SqlConnection conn = new SqlConnection(BaglantiYolu))
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            if (parametreler != null) da.SelectCommand.Parameters.AddRange(parametreler);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}