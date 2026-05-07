using ApiProductos.Models;

namespace ApiProductos.Repositories
{
    public interface IUsuarioRepository
    {
        List<Usuario> Listar();
        Usuario ObtenerPorUsername(string username);
        void Registrar(string username, string passwordHash, string rol);
        void Eliminar(int id);
    }
}