namespace ApiProductos.Helpers
{
    public class ApiResponse<T>
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public T Data { get; set; }
        public List<string> Errores { get; set; }

        public static ApiResponse<T> Ok(T data, string mensaje = "Operación exitosa")
        {
            return new ApiResponse<T>
            {
                Exito = true,
                Mensaje = mensaje,
                Data = data,
                Errores = null
            };
        }

        public static ApiResponse<T> Fail(string mensaje, List<string> errores = null)
        {
            return new ApiResponse<T>
            {
                Exito = false,
                Mensaje = mensaje,
                Data = default,
                Errores = errores
            };
        }
    }
}