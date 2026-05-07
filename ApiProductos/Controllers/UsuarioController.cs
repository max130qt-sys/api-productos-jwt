using ApiProductos.Helpers;
using ApiProductos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiProductos.Controllers
{
    /// <summary>
    /// 👤 Gestión de usuarios
    /// </summary>
    [ApiController]
    [Route("api/usuarios")]
    [Produces("application/json")]

    // 🔒 SOLO ADMIN
    [Authorize(Roles = "Admin")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService service;

        public UsuarioController(IUsuarioService service)
        {
            this.service = service;
        }

        /// <summary>
        /// 📋 Listar usuarios
        /// </summary>
        /// <response code="200">Lista obtenida</response>
        /// <response code="401">No autorizado</response>
        /// <response code="403">Acceso denegado</response>
        [HttpGet]
        public IActionResult Listar()
        {
            var lista = service.Listar();

            return Ok(
                ApiResponse<object>.Ok(
                    lista,
                    "Lista de usuarios"
                )
            );
        }

        /// <summary>
        /// ❌ Eliminar usuario
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <response code="200">Usuario eliminado</response>
        /// <response code="404">Usuario no encontrado</response>
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            try
            {
                service.Eliminar(id);

                return Ok(
                    ApiResponse<string>.Ok(
                        null,
                        "Usuario eliminado correctamente"
                    )
                );
            }
            catch (Exception ex)
            {
                return BadRequest(
                    ApiResponse<string>.Fail(ex.Message)
                );
            }
        }
    }
}