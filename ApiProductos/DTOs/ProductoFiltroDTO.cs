namespace ApiProductos.DTOs
{
    public class ProductoFiltroDTO
    {
        public string? Nombre { get; set; }
        public decimal? PrecioMin { get; set; }
        public decimal? PrecioMax { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}