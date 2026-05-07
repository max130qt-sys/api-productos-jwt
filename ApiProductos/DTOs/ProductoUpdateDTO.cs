using System.ComponentModel.DataAnnotations;

namespace ApiProductos.DTOs
{
    public class ProductoUpdateDTO
    {
        [Required]
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Range(0.01, 999999)]
        public decimal Precio { get; set; }

        [Required]
        public int IdCategoria { get; set; }
    }
}