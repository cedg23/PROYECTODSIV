namespace ProyectoZOGLEY.Models.DTOS
{
    /// <summary>
    /// DTO Utilizado para obtener total de ventas de 1 mes.
    /// </summary>
    public class IngresosMesDTO
    {

        /// <summary>
        /// Utilizado para obtener el mes de las ventas.
        /// </summary>
        public string? Mes { get; set; }
        /// <summary>
        /// Utilizado para obtener el año de las ventas.
        /// </summary>
        public int Año { get; set; }
        /// <summary>
        /// Cantidad total de los procedimientos.
        /// </summary>
        public decimal IngresosTotales { get; set; }
    }
}