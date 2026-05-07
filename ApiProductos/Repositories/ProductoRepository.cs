using ApiProductos.Data;
using ApiProductos.DTOs;
using ApiProductos.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiProductos.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        public List<ProductoDTO> Listar()
        {
            List<ProductoDTO> lista = new List<ProductoDTO>();

            using (SqlConnection con = BDConexion.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarProductos", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new ProductoDTO
                    {
                        IdProducto = (int)dr["IdProducto"],
                        Nombre = dr["Nombre"].ToString(),
                        Precio = (decimal)dr["Precio"],
                        IdCategoria = (int)dr["IdCategoria"],
                        Categoria = dr["Categoria"].ToString()
                    });
                }
            }

            return lista;
        }

        public Producto Obtener(int id)
        {
            Producto p = null;

            using (SqlConnection con = BDConexion.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerProducto", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", id);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    p = new Producto
                    {
                        IdProducto = (int)dr["IdProducto"],
                        Nombre = dr["Nombre"].ToString(),
                        Precio = (decimal)dr["Precio"],
                        IdCategoria = (int)dr["IdCategoria"]
                    };
                }
            }

            return p;
        }

        public void Registrar(Producto p)
        {
            using (SqlConnection con = BDConexion.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_RegistrarProducto", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Precio", p.Precio);
                cmd.Parameters.AddWithValue("@IdCategoria", p.IdCategoria);

                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Producto p)
        {
            using (SqlConnection con = BDConexion.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ActualizarProducto", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdProducto", p.IdProducto);
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Precio", p.Precio);
                cmd.Parameters.AddWithValue("@IdCategoria", p.IdCategoria);

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection con = BDConexion.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarProducto", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdProducto", id);

                cmd.ExecuteNonQuery();
            }
        }
        public List<ProductoDTO> Filtrar(ProductoFiltroDTO filtro)
        {
            List<ProductoDTO> lista = new();

            using (var con = BDConexion.obtenerConexion())
            {
                string query = @"
        SELECT p.IdProducto, p.Nombre, p.Precio, p.IdCategoria, c.Nombre AS Categoria
        FROM Producto p
        INNER JOIN Categoria c ON p.IdCategoria = c.IdCategoria
        WHERE (@Nombre IS NULL OR p.Nombre LIKE '%' + @Nombre + '%')
        AND (@PrecioMin IS NULL OR p.Precio >= @PrecioMin)
        AND (@PrecioMax IS NULL OR p.Precio <= @PrecioMax)
        ORDER BY p.IdProducto
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Nombre", (object?)filtro.Nombre ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PrecioMin", (object?)filtro.PrecioMin ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PrecioMax", (object?)filtro.PrecioMax ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Offset", (filtro.Page - 1) * filtro.PageSize);
                cmd.Parameters.AddWithValue("@PageSize", filtro.PageSize);

                var dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new ProductoDTO
                    {
                        IdProducto = (int)dr["IdProducto"],
                        Nombre = dr["Nombre"].ToString(),
                        Precio = (decimal)dr["Precio"],
                        IdCategoria = (int)dr["IdCategoria"],
                        Categoria = dr["Categoria"].ToString()
                    });
                }
            }

            return lista;
        }
    }
}