
namespace ProyectoZOGLEY.Models.DTOS
{
    /// <summary>
    /// DTO utilizado para registrar el detalle de un pedido, incluyendo información del producto, cantidad y precio.
    /// </summary>
    public class RegistrarDetallePedidoDTO
    {
        /// <summary>
        /// Identificador del producto que se incluye en el pedido.
        /// </summary>
        public int IdProducto { get; set; }

        /// <summary>
        /// Cantidad del producto solicitada.
        /// </summary>
        public int Cantidad { get; set; }

        /// <summary>
        /// Precio unitario del producto.
        /// </summary>
        public decimal PrecioUnitario { get; set; }

        /// <summary>
        /// Talla del producto (opcional).
        /// </summary>
        public string? Talla { get; set; }
    }
}

