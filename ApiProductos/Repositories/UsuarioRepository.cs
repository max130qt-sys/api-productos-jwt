using ApiProductos.Data;
using ApiProductos.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiProductos.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        public List<Usuario> Listar()
        {
            List<Usuario> lista = new();

            using (var con = BDConexion.obtenerConexion())
            {
                var cmd = new SqlCommand("sp_ListarUsuarios", con);
                cmd.CommandType = CommandType.StoredProcedure;

                var dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Usuario
                    {
                        IdUsuario = (int)dr["IdUsuario"],
                        Username = dr["Username"].ToString(),
                        Rol = dr["Rol"].ToString()
                    });
                }
            }

            return lista;
        }

        public Usuario ObtenerPorUsername(string username)
        {
            Usuario user = null;

            using (var con = BDConexion.obtenerConexion())
            {
                var cmd = new SqlCommand("sp_ObtenerUsuario", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);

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

        public void Registrar(string username, string passwordHash, string rol)
        {
            using (var con = BDConexion.obtenerConexion())
            {
                var cmd = new SqlCommand("sp_RegistrarUsuario", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                cmd.Parameters.AddWithValue("@Rol", rol);

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var con = BDConexion.obtenerConexion())
            {
                var cmd = new SqlCommand("sp_EliminarUsuario", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdUsuario", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}