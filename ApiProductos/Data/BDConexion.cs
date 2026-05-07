using Microsoft.Data.SqlClient;

namespace ApiProductos.Data
{
    public class BDConexion
    {
        static string server = @"(localdb)\MSSQLLocalDB";
        static string bd = "ApiProductosDB";

        static string cadena = $"Server={server};Database={bd};Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection obtenerConexion()
        {
            SqlConnection con = new SqlConnection(cadena);
            con.Open();
            return con;
        }
    }
}