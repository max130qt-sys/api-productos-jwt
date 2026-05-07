using ApiProductos.Models;

namespace ApiProductos.Repositories
{
    public interface IAuthRepository
    {
        Usuario ObtenerPorUsername(string username);
    }
}