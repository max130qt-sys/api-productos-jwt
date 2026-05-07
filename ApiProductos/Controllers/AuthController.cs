using ApiProductos.DTOs;
using ApiProductos.Helpers;
using ApiProductos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiProductos.Controllers
{
    /// <summary>
    /// 🔐 Controlador de autenticación
    /// Maneja login y registro de usuarios
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly AuthService auth;

        public AuthController(AuthService auth)
        {
            this.auth = auth;
        }

        /// <summary>
        /// 🔑 Iniciar sesión
        /// </summary>
        /// <remarks>
        /// Ejemplo:
        ///
        /// {
        ///   "usuario": "admin",
        ///   "password": "1234"
        /// }
        /// </remarks>
        /// <response code="200">Login exitoso</response>
        /// <response code="401">Credenciales inválidas</response>
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDTO dto)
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

            var token = auth.Login(dto.Usuario, dto.Password);

            if (token == null)
            {
                return Unauthorized(
                    ApiResponse<string>.Fail(
                        "Credenciales incorrectas"
                    )
                );
            }

            return Ok(
                ApiResponse<object>.Ok(
                    new
                    {
                        token
                    },
                    "Login exitoso"
                )
            );
        }

        /// <summary>
        /// 👤 Registrar usuario
        /// </summary>
        /// <remarks>
        /// Por defecto se crea con rol:
        /// Usuario
        /// </remarks>
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDTO dto)
        {
            try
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

                auth.Register(dto.Username, dto.Password);

                return Ok(
                    ApiResponse<string>.Ok(
                        null,
                        "Usuario registrado correctamente"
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

        /// <summary>
        /// 👑 Registrar administrador
        /// </summary>
        [HttpPost("register-admin")]
        public IActionResult RegisterAdmin([FromBody] RegisterDTO dto)
        {
            try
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

                auth.Register(dto.Username, dto.Password, "Admin");

                return Ok(
                    ApiResponse<string>.Ok(
                        null,
                        "Administrador registrado"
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