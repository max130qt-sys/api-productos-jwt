using ApiProductos.Models;
using ApiProductos.Repositories;

namespace ApiProductos.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository repo;

        public UsuarioService(IUsuarioRepository repo)
        {
            this.repo = repo;
        }

        public List<Usuario> Listar() => repo.Listar();

        public void Eliminar(int id) => repo.Eliminar(id);
    }
}