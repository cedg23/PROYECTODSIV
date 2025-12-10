namespace ProyectoZOGLEY.Models.DTOS
{
    /// <summary>
    /// DTO utilizado para registrar un usuario nuevo en el sistema.
    /// </summary>
    public class UserInfoDTO
    {
        /// <summary>
        /// Nombre completo del usuario.
        /// </summary>
        public required string  NombreApellido { get; set; }

        /// <summary>
        /// Correo electrónico del usuario.
        /// </summary>
        public required string Email { get; set; }

        /// <summary>
        /// Número de teléfono del usuario.
        /// </summary>
        public required string Telefono { get; set; }

        /// <summary>
        /// Contraseña en texto plano que será encriptada antes de ser almacenada.
        /// </summary>
        public required string Contrasenia { get; set; }

        /// <summary>
        /// Direccion completa del usuario ejemp: La 24 de diciembre, calle veraguas, casa 123.
        /// </summary>
        public required string DireccionCompleta { get; set; }

        /// <summary>
        /// Provincia del usuario.
        /// </summary>
        public required string Provincia { get; set; }
        /// <summary>
        /// Distrito del usuario.
        /// </summary> 
        public required string Distrito { get; set; }
    }
}
