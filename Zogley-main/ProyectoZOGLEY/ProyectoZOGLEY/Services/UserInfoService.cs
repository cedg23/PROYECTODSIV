using Microsoft.EntityFrameworkCore;
using ProyectoZOGLEY.Custom;
using ProyectoZOGLEY.Data;
using ProyectoZOGLEY.Models;
using ProyectoZOGLEY.Models.DTOS;
using System.Text.RegularExpressions;

namespace ProyectoZOGLEY.Services
{
    public class UserInfoService
    {

        /// <summary>
        /// Constructor con inyección de dependencias
        /// El framework inyecta automáticamente el DbContext configurado en Program.cs al igual que el 
        /// Utilidades que es el que contiene la configuracion de las JWT token de seguridad
        /// </summary>
        private readonly ApplicationDbContext _context;
        private readonly Utilidades _utilidades;

        public UserInfoService(ApplicationDbContext context, Utilidades utilidades)
        {
            _context = context;
            _utilidades = utilidades;
        }


        /// <summary>
        /// Creacion del registro de usuario en la base de datos, validando el correo electronico, la contraseña,
        /// el nombre-apellido y su telefono.
        /// </summary>
        public async Task<(bool Exito, object? Resultado)> RegistrarUsuarioAsync(UserInfoDTO InfoUsuario)
        // Retornamos un exito sea true o false y el resultado del mismo.
        {

            // VERIFICACION DEL CORREO ELECTRONICO
            if (string.IsNullOrWhiteSpace(InfoUsuario.Email))
            {
                return (false, "Tiene que ingresar su correo electronico");
            }
            // VERIFICACION DE LA CONTRASEÑA
            if (string.IsNullOrWhiteSpace(InfoUsuario.Contrasenia))
            {
                return (false, "Tiene que ingresar su contraseña");
            }
            // VALIDACIÓN CONTRASEÑA EN EL QUE VERIFICAMOS LA CANTIDAD DE CARACTERES    
            if (InfoUsuario.Contrasenia.Length < 8)
            {
                return (false, new
                {
                    mensaje = "La contraseña no puede tener menos de 8 caracteres"
                });
            }
            // VERIFICACION DEL NOMBRE Y APELLIDO
            if (string.IsNullOrWhiteSpace(InfoUsuario.NombreApellido))
            {
                return (false, "Tiene que ingresar su nombre y apellido");
            }
            // VERIFICACION DEL NUMERO TELEFONICO
            if (string.IsNullOrWhiteSpace(InfoUsuario.Telefono))
            {
                return (false, "Tiene que ingresar su número de teléfono");
            }

            /* VALIDACIÓN TELÉFONO EL REGEX LO UTILIZAMOS PARA PODER CREAR EL OBJETO QUE ALMACENARA
            LA EXPRESION REGULAR DEL FORMATO DE TELÉFONO QUE DEBE TENER EL USUARIO 6XXX-XXXX
            */
            var regexTelefono = new Regex(@"^6\d{3}-\d{4}$");
            if (!regexTelefono.IsMatch(InfoUsuario.Telefono))
            {
                return (false, new
                {
                    mensaje = "Formato de teléfono inválido. Debe ser 6XXX-XXXX"
                });
            }


            /* Verificamos la existencia del email y del telefono por medio de 2 metodos */
            if (await ExisteEmail(InfoUsuario.Email))
            {
                return (false, new { mensaje = "Ya existe un correo con esta direccion" });
            }
            if (await ExisteTelefono(InfoUsuario.Telefono))
            {
                return (false, new { mensaje = "El telefono ya está registrado" });
            }

            // HASH PASSWORD UTILIZANDO Bcrypt
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(InfoUsuario.Contrasenia);
            // Con esto estamos guardando el hash en vez de la contraseña del mismo usuario es cuestion de seguridad
            /* Creacion del modelo del usuario que estaremos guardando en la base de datos
             * utilizando el modelo del Dto que recibimos en el metodo
             */
            var modeloUsuario = new UserInfo
            {
                NombreApellido = InfoUsuario.NombreApellido,
                Email = InfoUsuario.Email,
                Telefono = InfoUsuario.Telefono,
                DireccionCompleta = InfoUsuario.DireccionCompleta,
                Provincia = InfoUsuario.Provincia,
                Distrito = InfoUsuario.Distrito,
                Contrasenia = hashedPassword,
                // Rol automatico por cliente.
                Rol = "Cliente"
            };
            // GUARDAR EN BD
            _context.DatosUsuarios.Add(modeloUsuario);
            await _context.SaveChangesAsync();

            return (true, new { mensaje = "Usuario registrado exitosamente" });
        }

        // VERIFICACION DE CORREO
        public async Task<bool> ExisteEmail(string email)
        {
            return await _context.DatosUsuarios.AnyAsync(u => u.Email == email);
        }

        // VERIFICACION DE TELEFONO
        public async Task<bool> ExisteTelefono(string telefono)
        {
            return await _context.DatosUsuarios.AnyAsync(u => u.Telefono == telefono);
        }


        /// <summary>
        /// Verificacion del login del usuario por medio de su token y validando si es usuario o admnistrador, utilizando el token.
        /// </summary>
        public async Task<(bool Exito, object? Resultado)> LoginUsuariosAsync(LoginDTO loginDto)
        /*Por medio de esta tarea asincronica hacemos el login del usuario utilizando la clase LoginDto para guardar los datos temporales 
        * del usuario que ingresa al sistema, verificando si el email existe y si la contraseña es correcta */
        {
            // aqui solo verificamos el email ya que la contraseña nunca sera igual porque la que se guarda esta hasheada
            var usuario = await _context.DatosUsuarios.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
            if (usuario == null)
                return (false, new { mensaje = "Usuario no encontrado" });

            //VALIDAR CONTRASEÑA HASHED 
            bool isValid = BCrypt.Net.BCrypt.Verify(loginDto.Contrasenia, usuario.Contrasenia);
            if (!isValid)
                return (false, new { mensaje = "Contraseña incorrecta" });

            // Retornamos el mensaje de login exitoso con el token generado por el metodo generarJWT guardado en utilidades
            return (true, new
            {
                Id = usuario.IdUsuario,
                Rol = usuario.Rol,
                Mensaje = "Login exitoso",
                Token = _utilidades.generarJWT(usuario)
            });
        }
    }
}