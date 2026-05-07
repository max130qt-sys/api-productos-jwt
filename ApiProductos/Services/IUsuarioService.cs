using ApiProductos.Models;

namespace ApiProductos.Services
{
    public interface IUsuarioService
    {
        List<Usuario> Listar();
        void Eliminar(int id);
    }
}