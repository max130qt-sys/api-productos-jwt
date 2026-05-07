using ApiProductos.Data;
using ApiProductos.Models;
using Microsoft.Data.SqlClient;

namespace ApiProductos.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        public Usuario ObtenerPorUsername(string username)
        {
            Usuario user = null;

            using (var con = BDConexion.obtenerConexion())
            {
                var cmd = new SqlCommand("SELECT * FROM Usuario WHERE Username=@u", con);
                cmd.Parameters.AddWithValue("@u", username);

                var dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    user = new Usuario
                    {
                        IdUsuario = (int)dr["IdUsuario"],
                        Username = dr["Username"].ToString(),
                        PasswordHash = dr["PasswordHash"].ToString(),
                        Rol = dr["Rol"].ToString()
                    };
                }
            }

            return user;
        }
    }
}