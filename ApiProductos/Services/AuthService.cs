using ApiProductos.Helpers;
using ApiProductos.Models;
using ApiProductos.Repositories;

using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ApiProductos.Services
{
    public class AuthService
    {
        private readonly IUsuarioRepository repo;

        // Clave JWT
        private readonly string secretKey =
            "MI_CLAVE_SUPER_SEGURA_2026_API_PRODUCTOS_123456";

        public AuthService(IUsuarioRepository repo)
        {
            this.repo = repo;
        }

        // ==========================================
        // Login
        // ==========================================
        public string Login(string username, string password)
        {
            var user = repo.ObtenerPorUsername(username);

            if (user == null)
                return null;

            string hash = HashPassword(password);

            if (user.PasswordHash != hash)
                return null;

            return GenerarToken(user);
        }

        // ==========================================
        // Registrar
        // ==========================================
        public void Register(
            string username,
            string password,
            string rol = "Usuario")
        {
            var existe =
                repo.ObtenerPorUsername(username);

            if (existe != null)
                throw new Exception(
                    "El usuario ya existe");

            // Validar rol
            if (rol != "Admin" &&
                rol != "Usuario")
            {
                throw new Exception(
                    "Rol inválido");
            }

            string hash =
                HashPassword(password);

            repo.Registrar(
                username,
                hash,
                rol);
        }

        // ==========================================
        // Hash password SHA256
        // ==========================================
        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes =
                    Encoding.UTF8.GetBytes(password);

                byte[] hash =
                    sha.ComputeHash(bytes);

                return Convert.ToHexString(hash);
            }
        }

        // ==========================================
        // Generar JWT
        // ==========================================
        private string GenerarToken(Usuario user)
        {
            var key =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(secretKey));

            var creds =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            // Claims
            var claims = new[]
            {
                new Claim(
                    ClaimTypes.Name,
                    user.Username),

                new Claim(
                    ClaimTypes.Role,
                    user.Rol),

                new Claim(
                    "IdUsuario",
                    user.IdUsuario.ToString())
            };

            var token =
                new JwtSecurityToken(
                    claims: claims,

                    expires:
                        DateTime.Now.AddHours(2),

                    signingCredentials: creds
                );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}