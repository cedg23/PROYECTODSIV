
namespace ProyectoZOGLEY.Models
{
    /// <summary>
    /// Representa un pedido realizado por un usuario, incluyendo detalles de entrega y relación con los productos.
    /// </summary>
    public class Pedido
    {
        /// <summary>
        /// Identificador único del pedido.
        /// </summary>
        public int IdPedido { get; set; }

        /// <summary>
        /// Identificador del usuario que realizó el pedido.
        /// </summary>
        public int IdUsuario { get; set; }

        /// <summary>
        /// Tipo de entrega seleccionada (por ejemplo: domicilio, retiro en tienda).
        /// </summary>
        public string TipoEntrega { get; set; } = null!;

        /// <summary>
        /// Dirección de entrega del pedido (si aplica).
        /// </summary>
        public string? Direccion { get; set; }

        /// <summary>
        /// Provincia donde se entregará el pedido.
        /// </summary>
        public string? Provincia { get; set; }

        /// <summary>
        /// Distrito donde se entregará el pedido.
        /// </summary>
        public string? Distrito { get; set; }

        /// <summary>
        /// Referencia adicional para ubicar la dirección.
        /// </summary>
        public string? Referencia { get; set; }

        /// <summary>
        /// Monto total del pedido.
        /// </summary>
        public decimal Total { get; set; }

        /// <summary>
        /// Fecha en que se realizó el pedido.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Colección de detalles asociados al pedido (productos, cantidades, precios).
        /// </summary>
        public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    }
}
