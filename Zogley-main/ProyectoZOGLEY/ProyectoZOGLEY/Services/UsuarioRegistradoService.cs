using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProyectoZOGLEY.Data;
using ProyectoZOGLEY.Models.DTOS;
using System.Text.Json;

namespace ProyectoZOGLEY.Services
{
    public class UsuarioRegistradoService
    {
        private readonly ApplicationDbContext _context;

        public UsuarioRegistradoService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Registra un nuevo pedido en la base de datos
        /// Convierte los productos a JSON y ejecuta el procedimiento almacenado RegistrarPedido
        /// </summary>
        public async Task<int> RegistrarPedidoAsync(RegistrarPedidoDTO dto)
        {
            // Convertimos productos en JSON incluyendo talla
            var productosJson = JsonSerializer.Serialize(dto.Productos);

            var parameters = new[]
            {
                new SqlParameter("@IdUsuario", dto.IdUsuario),
                new SqlParameter("@TipoEntrega", dto.TipoEntrega),
                new SqlParameter("@Direccion", (object?)dto.Direccion ?? DBNull.Value),
                new SqlParameter("@Provincia", (object?)dto.Provincia ?? DBNull.Value),
                new SqlParameter("@Distrito", (object?)dto.Distrito ?? DBNull.Value),
                new SqlParameter("@Referencia", (object?)dto.Referencia ?? DBNull.Value),
                new SqlParameter("@Total", dto.Total),
                new SqlParameter("@Productos", productosJson),
            };

            // Ejecutar SP
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC RegistrarPedido @IdUsuario, @TipoEntrega, @Direccion, @Provincia, @Distrito, @Referencia, @Total, @Productos",
                parameters);

            // Obtener el ID del pedido nuevo
            var idPedido = await _context.Pedidos
                .OrderByDescending(x => x.IdPedido)
                .Select(x => x.IdPedido)
                .FirstAsync();

            return idPedido;
        }

        /// <summary>
        /// Obtiene la informacion de un usuario por su ID
        /// Utilizado para rellenar campos en los pedidos y en modificar el perfil
        /// </summary>
        public async Task<InfoUsuarioFiltradoDTO> ObtenerPorIdUsuario(int id)
        {
            var usuario = await _context.DatosUsuarios
                        .Where(u => u.IdUsuario == id)
                        .Select(u => new
                        {
                            u.NombreApellido,
                            u.Email,
                            u.Contrasenia,
                            u.Telefono,
                            u.DireccionCompleta,
                            u.Provincia,
                            u.Distrito
                        })
                        .FirstOrDefaultAsync();

            if (usuario == null)
                return null;

            return new InfoUsuarioFiltradoDTO
            {
                IdUsuario = id,
                NombreApellido = usuario.NombreApellido,
                Email = usuario.Email,
                Contrasenia = usuario.Contrasenia,
                Telefono = usuario.Telefono,
                DireccionCompleta = usuario.DireccionCompleta,
                Provincia = usuario.Provincia,
                Distrito = usuario.Distrito
            };
        }

        /// <summary>
        /// Actualiza la informacion de un usuario existente
        /// Valida que el email y telefono no esten duplicados y hashea la contrasena si se proporciona
        /// </summary>
        public async Task ActualizarUsuarioAsync(UsuarioActualizarDTO model)
        {
            // Validaciones basicas
            if (model == null)
                throw new ArgumentException("Datos vacíos");
            if (model.IdUsuario <= 0)
                throw new ArgumentException("IdUsuario inválido");

            var usuarioActual = await _context.DatosUsuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == model.IdUsuario);

            if (usuarioActual == null)
                throw new InvalidOperationException("Usuario no encontrado");

            // Verificacion de email
            if (model.Email != usuarioActual.Email)
            {
                bool emailExiste = await _context.DatosUsuarios
                    .AnyAsync(u => u.Email == model.Email && u.IdUsuario != model.IdUsuario);
                if (emailExiste)
                    throw new InvalidOperationException("El correo electrónico ya está registrado por otro usuario");
            }

            // Verificacion de telefono
            if (model.Telefono != usuarioActual.Telefono)
            {
                bool telefonoExiste = await _context.DatosUsuarios
                    .AnyAsync(u => u.Telefono == model.Telefono && u.IdUsuario != model.IdUsuario);
                if (telefonoExiste)
                    throw new InvalidOperationException("El teléfono ya está registrado por otro usuario");
            }

            // Hash de contrasena
            string hashedPassword = model.Contrasenia;
            if (!string.IsNullOrWhiteSpace(model.Contrasenia))
                hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Contrasenia);

            // Llamada al SP
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_ActualizarUsuarioInfo @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7",
                model.IdUsuario,
                model.NombreApellido,
                model.Email,
                hashedPassword,
                model.Telefono,
                model.DireccionCompleta,
                model.Provincia,
                model.Distrito
            );
        }
    }
}