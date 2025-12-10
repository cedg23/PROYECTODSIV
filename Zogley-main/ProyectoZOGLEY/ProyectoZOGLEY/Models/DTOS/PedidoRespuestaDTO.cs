
namespace ProyectoZOGLEY.Models.DTOS
{
    /// <summary>
    /// DTO utilizado para devolver la respuesta al registrar un pedido,
    /// incluyendo el identificador del pedido y un mensaje de confirmación.
    /// </summary>
    public class PedidoRespuestaDTO
    {
        /// <summary>
        /// Identificador único del pedido registrado.
        /// </summary>
        public int IdPedido { get; set; }

        /// <summary>
        /// Mensaje de confirmación para el cliente.
        /// </summary>
        public string Mensaje { get; set; } = "Pedido registrado correctamente";
    }
}

