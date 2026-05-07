using ApiProductos.DTOs;
using ApiProductos.Models;

namespace ApiProductos.Services
{
    public interface IProductoService
    {
        List<ProductoDTO> Listar();
        Producto Obtener(int id);
        void Registrar(ProductoCreateDTO dto);
        void Actualizar(ProductoUpdateDTO dto);
        void Eliminar(int id);
        List<ProductoDTO> Filtrar(ProductoFiltroDTO filtro);
    }
}