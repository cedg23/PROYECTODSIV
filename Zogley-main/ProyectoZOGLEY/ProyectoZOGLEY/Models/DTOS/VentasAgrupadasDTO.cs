
namespace ProyectoZOGLEY.Models.DTOS
{
    /// <summary>
    /// DTO que representa las ventas agrupadas por producto.
    /// </summary>
    public class VentasAgrupadasDTO
    {
        /// <summary>
        /// Identificador del producto.
        /// </summary>
        public int IdProducto { get; set; }

        /// <summary>
        /// Nombre del producto vendido.
        /// </summary>
        public string NombreProducto { get; set; }

        /// <summary>
        /// Género asociado al producto (por ejemplo: masculino, femenino).
        /// </summary>
        public string Genero { get; set; }

        /// <summary>
        /// Cantidad total vendida del producto.
        /// </summary>
        public int CantidadTotal { get; set; }

        /// <summary>
        /// Precio individual del producto.
        /// </summary>
        public decimal PrecioIndividual { get; set; }

        /// <summary>
        /// Total generado por las ventas del producto.
        /// </summary>
        public decimal TotalGenerado { get; set; }
    }
}
