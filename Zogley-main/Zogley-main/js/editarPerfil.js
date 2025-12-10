// DATOS DE DISTRITOS
const distritosPorProvincia = {
    "Panamá": ["Panamá", "San Miguelito", "Balboa", "Chepo", "Chimán", "Taboga"],
    "Panamá Oeste": ["Arraiján", "Capira", "Chame", "La Chorrera", "San Carlos"],
    "Colon": ["Colón", "Chagres", "Donoso", "Portobelo", "Santa Isabel"],
    "Chiriqui": ["David", "Alanje", "Boquerón", "Boquete", "Bugaba", "Dolega", "Gualaca", "Remedios", "Renacimiento", "San Félix", "San Lorenzo", "Tolé", "Barú"],
    "Veraguas": ["Santiago", "Atalaya", "Calobre", "Cañazas", "La Mesa", "Las Palmas", "Montijo", "Río de Jesús", "San Francisco", "Santa Fe", "Soná", "Mariato"],
    "Herrera": ["Chitré", "Las Minas", "Los Pozos", "Ocú", "Parita", "Pesé", "Santa María"],
    "Los Santos": ["Las Tablas", "Guararé", "Los Santos", "Macaracas", "Pedasí", "Pocrí", "Tonosí"],
    "Cocle": ["Penonomé", "Aguadulce", "Antón", "La Pintada", "Natá", "Olá"],
    "Bocas del Toro": ["Bocas del Toro", "Changuinola", "Chiriquí Grande", "Almirante"],
    "Darien": ["La Palma", "Chepigana", "Pinogana"]
};

// CARGAR DATOS INICIALES
document.addEventListener("DOMContentLoaded", async () => {
    const infoUsuario = await InformacionDeUsuarios(); 

    generarHead(infoUsuario);
    generarForm(infoUsuario);
});

// HEAD USUARIO
function generarHead(usuario) {
    const contenedor = document.getElementById("infoHead");
    contenedor.innerHTML = `
        <div class="info-usuario"> 
            <h1 id="nombre-usuario">${usuario.nombreApellido}</h1> 
            <p id="email-usuario">${usuario.email}</p> 
        </div>`;
}

// FORMULARIO PERFIL
function generarForm(usuario) {
    const contenedor = document.getElementById("usuarioInformacion");
    contenedor.innerHTML = `
        <form id="form-editar-perfil">
            <div class="input-group">
                <label>Nombre Completo</label>
                <input type="text" id="nombre" value="${usuario.nombreApellido}">
                <div class="error" style="color: red;"></div>
            </div>

            <div class="input-group">
                <label>Email</label>
                <input type="email" id="email" value="${usuario.email}">
                <div class="error" id="error-email" style="color: red;"></div>
            </div>

            <div class="input-group">
                <label>Telefono</label>
                <input type="telefono" id="telefono" value="${usuario.telefono}">
                <div class="error" id="error-phone" style="color: red;"></div>
            </div>

            <div class="input-group">
                <label>Direccion completa</label>
                <input type="direccion" id="direccionCompleta" value="${usuario.direccionCompleta}">
                <div class="error" style="color: red;"></div>
            </div> 

            <div class="input-group">
                <label>Contraseña</label>
                <input type="password" id="contrasenia" placeholder="Nueva contraseña" autocomplete="new-password">
                <div class="error" style="color: red;"></div>
            </div>

            <div class="input-group">
                <label>Confirmar contraseña</label>
                <input type="password" id="contrasenia1" placeholder="Confirmar" autocomplete="new-password">
                <div class="error" style="color: red;"></div>
            </div>

            <div class="campo">
                <label for="provincia">Provincia:</label>
                <select id="provincia" name="provincia">
                    <option value="">Seleccione una provincia</option>
                    <option value="Panamá">Panamá</option>
                    <option value="Panamá Oeste">Panamá Oeste</option>
                    <option value="Colon">Colón</option>
                    <option value="Chiriqui">Chiriquí</option>
                    <option value="Veraguas">Veraguas</option>
                    <option value="Herrera">Herrera</option>
                    <option value="Los Santos">Los Santos</option>
                    <option value="Cocle">Coclé</option>
                    <option value="Bocas del Toro">Bocas del Toro</option>
                    <option value="Darien">Darién</option>
                </select>
            </div>

            <div class="campo">
                <label for="distrito">Distrito:</label>
                <select id="distrito" name="distrito">
                    <option value="">Seleccione un distrito</option>
                </select>
            </div>

            <div class="botones">
                <button type="submit" class="btn-guardar" id="guardarRegistro">Guardar Cambios</button>
                <button type="button" class="btn-cancelar" onclick="window.history.back()">Cancelar</button>
            </div>
        </form>
    `;

    // Configurar combo de provincias y distritos
    const provinciaSelect = document.getElementById("provincia");
    const distritoSelect = document.getElementById("distrito");

    provinciaSelect.addEventListener("change", function () {
        const provincia = this.value;

        distritoSelect.innerHTML = `<option value="">Seleccione un distrito</option>`;

        if (!provincia || !distritosPorProvincia[provincia]) return;

        distritosPorProvincia[provincia].forEach(d => {
            const opt = document.createElement("option");
            opt.value = d;
            opt.textContent = d;
            distritoSelect.appendChild(opt);
        });
    });

    provinciaSelect.value = usuario.provincia || "";
    provinciaSelect.dispatchEvent(new Event("change"));
    distritoSelect.value = usuario.distrito || "";

    // Capturar inputs una vez creado el HTML
    const form = document.getElementById("form-editar-perfil");
    const userName = document.getElementById("nombre");
    const email = document.getElementById("email");
    const password = document.getElementById("contrasenia");
    const password2 = document.getElementById("contrasenia1");
    const phone = document.getElementById("telefono");
    const direccionCompleta = document.getElementById("direccionCompleta");

    // EVENT SUBMIT
    form.addEventListener("submit", async (e) => {
        e.preventDefault();

        if (!validateInputs()) {
            console.log("Errores en validación");
            return;
        }

        // Si el usuario NO cambió la contraseña, no mandamos la propiedad
        let nuevaContrasenia = password.value.trim();
        if (nuevaContrasenia === "") nuevaContrasenia = null;

        // Obtenemos el id guardado del usuario
        const idUsuario = parseInt(localStorage.getItem("idUsuarioLogeado")); 

        const usuarioActualizado = {
            idUsuario : idUsuario,
            nombreApellido: userName.value.trim(),
            email: email.value.trim(),
            contrasenia: nuevaContrasenia,
            telefono: phone.value.trim(),
            direccionCompleta: direccionCompleta.value.trim(),
            provincia: provinciaSelect.value.trim() || null,
            distrito: distritoSelect.value.trim() || null,
        };

        console.log("Datos enviados:", usuarioActualizado);
        
        try {
            const res = await ActualizarInformacionUsuario(usuarioActualizado);
            
            if (res.exito === false) {
                // Si no retorna una respuesta coloca error desconocido, sino toma el error que se envia
                const mensaje = res.resultado?.mensaje || res.mensaje || "Error desconocido";

                console.error("Error del servidor:", mensaje);

                // Vacia los divs antes de volver a llenarlos
                document.getElementById("error-email").textContent = "";
                document.getElementById("error-phone").textContent = "";

                // Verifica si en la respuesta json que nos devuelve la api existe la palabra correo y muestra el mensaje
                if (mensaje.toLowerCase().includes("correo")) {
                    document.getElementById("error-email").textContent = "El correo electrónico ya está registrado.";
                } else if (mensaje.toLowerCase().includes("teléfono") || mensaje.toLowerCase().includes("telefono")) {
                    document.getElementById("error-phone").textContent = "El número telefónico ya está registrado.";
                }
                return; 
            }
            
            alert("Datos actualizados correctamente");
        } catch(error) {
            console.error("Error en la petición:", error);
            alert("Error al actualizar");
        }
    });

    // FUNCIONES DE VALIDACION
    // Establece un mensaje de error en el elemento
    const setError = (element, message) => {
        const inputControl = element.parentElement;
        const errorDisplay = inputControl.querySelector(".error");
        errorDisplay.innerText = message;
        inputControl.classList.add("error");
        inputControl.classList.remove("success");
    };

    // Marca el elemento como valido
    const setSuccess = (element) => {
        const inputControl = element.parentElement;
        const errorDisplay = inputControl.querySelector(".error");
        errorDisplay.innerText = "";
        inputControl.classList.add("success");
        inputControl.classList.remove("error");
    };

    // Valida formato de email
    const isValidEmail = email => {
        const re = /^(([^<>()[\]\\.,;:\s@"]+(\.[^<>()[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
        return re.test(String(email).toLowerCase());
    };

    // Valida formato de nombre
    const isValidNombre = userName => {
        const re = /^([A-Za-zÑñÁáÉéÍíÓóÚú]+['\-]{0,1}[A-Za-zÑñÁáÉéÍíÓóÚú]+)(\s+([A-Za-zÑñÁáÉéÍíÓóÚú]+['\-]{0,1}[A-Za-zÑñÁáÉéÍíÓóÚú]+))*$/;
        return re.test(String(userName));
    };

    // Valida todos los campos del formulario
    const validateInputs = () => {
        let valido = true;

        const userNameValue = userName.value.trim();
        const emailValue = email.value.trim();
        const passwordValue = password.value.trim();
        const password2Value = password2.value.trim();
        const phoneValue = phone.value.trim();

        if (userNameValue === '') {
            setError(userName, 'El nombre de usuario es obligatorio');
            valido = false;
        } else if (!isValidNombre(userNameValue)) {
            setError(userName, 'El nombre de usuario no es válido');
            valido = false;
        } else {
            setSuccess(userName);
        }

        if (emailValue === '') {
            setError(email, 'El correo electrónico es obligatorio');
            valido = false;
        } else if (!isValidEmail(emailValue)) {
            setError(email, 'El correo electrónico no es válido');
            valido = false;
        } else {
            setSuccess(email);
        }

        // Solo validar contraseña si el usuario la ingresa
        if (passwordValue !== "" || password2Value !== "") {
            if (passwordValue === '') {
                setError(password, 'La contraseña es obligatoria');
                valido = false;
            } else if (passwordValue.length < 8) {
                setError(password, 'Debe tener al menos 8 caracteres');
                valido = false;
            } else {
                setSuccess(password);
            }

            if (password2Value === '') {
                setError(password2, 'Por favor confirma tu contraseña');
                valido = false;
            } else if (password2Value !== passwordValue) {
                setError(password2, 'Las contraseñas no coinciden');
                valido = false;
            } else {
                setSuccess(password2);
            }
        }

        if (phoneValue === '') {
            setError(phone, 'Ingrese un número telefónico');
            valido = false;
        } else if (!/^(6|2)\d{3}-\d{4}$/.test(phoneValue)) {
            setError(phone, 'El número telefónico no es válido');
            valido = false;
        } else {
            setSuccess(phone);
        }

        return valido;
    };
}

// LOGOUT - Cierra sesion y redirige al login
function cerrarSesion() {
    localStorage.removeItem("tokenseguridad");
    window.location.href = "login.html";
}