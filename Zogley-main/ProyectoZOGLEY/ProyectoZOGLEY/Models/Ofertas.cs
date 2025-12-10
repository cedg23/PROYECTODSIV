namespace ProyectoZOGLEY.Models
{
    /// <summary>
    /// Representa una oferta aplicada a un producto dentro del sistema.
    /// </summary>
    public class Ofertas
    {
        /// <summary>
        /// Identificador único de la oferta.
        /// </summary>
        public int IdOferta { get; set; }

        /// <summary>
        /// Identificador del producto al que se le aplica la oferta.
        /// </summary>
        public int IdProducto { get; set; }

        /// <summary>
        /// Monto de descuento que ofrece la promoción.
        /// </summary>
        public decimal DescuentoMonto { get; set; }

        /// <summary>
        /// Indica si la oferta se encuentra activa actualmente.
        /// </summary>
        public bool Activa { get; set; }

        /// <summary>
        /// Producto en el cual la oferta se aplica.
        /// </summary>
        public ProductosRopa? Producto { get; set; }
    }
}

