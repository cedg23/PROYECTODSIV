

namespace ProyectoZOGLEY.Models.DTOS
{
    /// <summary>
    /// DTO utilizado para registrar un nuevo pedido, incluyendo datos de entrega y productos asociados.
    /// </summary>
    public class RegistrarPedidoDTO
    {
        /// <summary>
        /// Identificador del usuario que realiza el pedido.
        /// </summary>
        public int IdUsuario { get; set; }

        /// <summary>
        /// Tipo de entrega seleccionada (por ejemplo: domicilio, retiro en tienda).
        /// </summary>
        public string TipoEntrega { get; set; } = null!;

        /// <summary>
        /// Dirección de entrega (opcional).
        /// </summary>
        public string? Direccion { get; set; }

        /// <summary>
        /// Provincia donde se entregará el pedido (opcional).
        /// </summary>
        public string? Provincia { get; set; }

        /// <summary>
        /// Distrito donde se entregará el pedido (opcional).
        /// </summary>
        public string? Distrito { get; set; }

        /// <summary>
        /// Referencia adicional para ubicar la dirección (opcional).
        /// </summary>
        public string? Referencia { get; set; }

        /// <summary>
        /// Monto total del pedido.
        /// </summary>
        public decimal Total { get; set; }

        /// <summary>
        /// Lista de productos que forman parte del pedido.
        /// </summary>
        public List<RegistrarDetallePedidoDTO> Productos { get; set; } = new();
    }
}
