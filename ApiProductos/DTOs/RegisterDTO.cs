using System.ComponentModel.DataAnnotations;

namespace ApiProductos.DTOs
{
    public class RegisterDTO
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}