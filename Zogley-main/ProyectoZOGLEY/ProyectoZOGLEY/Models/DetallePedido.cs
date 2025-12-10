
namespace ProyectoZOGLEY.Models
{
    /// <summary>
    /// Representa el detalle de un pedido, incluyendo información del producto, cantidad y precio.
    /// </summary>
    public class DetallePedido
    {
        /// <summary>
        /// Identificador único del detalle del pedido.
        /// </summary>
        public int IdDetalle { get; set; }

        /// <summary>
        /// Identificador del pedido al que pertenece este detalle.
        /// </summary>
        public int IdPedido { get; set; }

        /// <summary>
        /// Identificador del producto incluido en el pedido.
        /// </summary>
        public int IdProducto { get; set; }

        /// <summary>
        /// Cantidad del producto solicitada en el pedido.
        /// </summary>
        public int Cantidad { get; set; }

        /// <summary>
        /// Precio unitario del producto en el momento del pedido.
        /// </summary>
        public decimal PrecioUnitario { get; set; }

        /// <summary>
        /// Talla del producto (si aplica).
        /// </summary>
        public string? Talla { get; set; }

        /// <summary>
        /// Relación con el pedido principal.
        /// </summary>
        public Pedido Pedido { get; set; } = null!;
    }
}

