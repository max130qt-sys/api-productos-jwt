using ApiProductos.DTOs;
using ApiProductos.Helpers;
using ApiProductos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiProductos.Controllers
{
    /// <summary>
    /// 📦 Controlador para la gestión de productos
    /// </summary>
    [ApiController]
    [Route("api/productos")]
    [Produces("application/json")]

    // 🔒 TODOS necesitan login
    [Authorize]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService service;

        public ProductoController(IProductoService service)
        {
            this.service = service;
        }

        /// <summary>
        /// 📌 Obtener todos los productos
        /// </summary>
        [HttpGet]
        public IActionResult Listar()
        {
            var data = service.Listar();

            return Ok(
                ApiResponse<object>.Ok(
                    data,
                    "Lista de productos"
                )
            );
        }

        /// <summary>
        /// 🔍 Obtener producto por ID
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult Obtener(int id)
        {
            var p = service.Obtener(id);

            if (p == null)
            {
                return NotFound(
                    ApiResponse<string>.Fail(
                        "Producto no encontrado"
                    )
                );
            }

            return Ok(
                ApiResponse<object>.Ok(p)
            );
        }

        /// <summary>
        /// 🔎 Filtrar productos
        /// </summary>
        [HttpGet("filtrar")]
        public IActionResult Filtrar([FromQuery] ProductoFiltroDTO filtro)
        {
            var data = service.Filtrar(filtro);

            return Ok(
                ApiResponse<object>.Ok(
                    data,
                    "Resultado filtrado"
                )
            );
        }

        /// <summary>
        /// ➕ Registrar producto
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Registrar([FromBody] ProductoCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(
                    ApiResponse<string>.Fail(
                        "Datos inválidos",
                        errores
                    )
                );
            }

            service.Registrar(dto);

            return Ok(
                ApiResponse<string>.Ok(
                    null,
                    "Producto registrado"
                )
            );
        }

        /// <summary>
        /// ✏️ Actualizar producto
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPut]
        public IActionResult Actualizar([FromBody] ProductoUpdateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(
                    ApiResponse<string>.Fail(
                        "Datos inválidos",
                        errores
                    )
                );
            }

            var existe = service.Obtener(dto.IdProducto);

            if (existe == null)
            {
                return NotFound(
                    ApiResponse<string>.Fail(
                        "Producto no existe"
                    )
                );
            }

            service.Actualizar(dto);

            return Ok(
                ApiResponse<string>.Ok(
                    null,
                    "Producto actualizado"
                )
            );
        }

        /// <summary>
        /// ❌ Eliminar producto
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var existe = service.Obtener(id);

            if (existe == null)
            {
                return NotFound(
                    ApiResponse<string>.Fail(
                        "Producto no existe"
                    )
                );
            }

            service.Eliminar(id);

            return Ok(
                ApiResponse<string>.Ok(
                    null,
                    "Producto eliminado"
                )
            );
        }
    }
}