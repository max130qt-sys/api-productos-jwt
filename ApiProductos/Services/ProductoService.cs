using ApiProductos.DTOs;
using ApiProductos.Models;
using ApiProductos.Repositories;

namespace ApiProductos.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository repo;

        public ProductoService(IProductoRepository repo)
        {
            this.repo = repo;
        }

        public List<ProductoDTO> Listar() => repo.Listar();

        public Producto Obtener(int id) => repo.Obtener(id);

        public void Registrar(ProductoCreateDTO dto)
        {
            // Mapeo DTO → Model
            Producto p = new Producto
            {
                Nombre = dto.Nombre,
                Precio = dto.Precio,
                IdCategoria = dto.IdCategoria
            };

            repo.Registrar(p);
        }

        public void Actualizar(ProductoUpdateDTO dto)
        {
            // Mapeo DTO → Model
            Producto p = new Producto
            {
                IdProducto = dto.IdProducto,
                Nombre = dto.Nombre,
                Precio = dto.Precio,
                IdCategoria = dto.IdCategoria
            };

            repo.Actualizar(p);
        }

        public void Eliminar(int id) => repo.Eliminar(id);

        public List<ProductoDTO> Filtrar(ProductoFiltroDTO filtro)
    => repo.Filtrar(filtro);
    }
}