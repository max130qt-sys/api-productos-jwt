using ApiProductos.DTOs;
using ApiProductos.Models;

namespace ApiProductos.Repositories
{
    public interface IProductoRepository
    {
        List<ProductoDTO> Listar();
        Producto Obtener(int id);
        void Registrar(Producto p);
        void Actualizar(Producto p);
        void Eliminar(int id);
        List<ProductoDTO> Filtrar(ProductoFiltroDTO filtro);
    }
}