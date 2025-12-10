
// VARIABLE GLOBAL
const API_URL = "https://localhost:7216/api";


// INICIAR SESION
async function iniciarsesion() {
    const datos = {
        email: document.getElementById("Useremail").value,
        contrasenia: document.getElementById("password").value  
    };

    try {
        const response = await fetch(`${API_URL}/UserInfo/Login`, {  
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(datos),
        });

        const resultado = await response.json();

        if (!response.ok) {
            return { exito: false, resultado };
        }

        // Guardar token y rol en localStorage
        localStorage.setItem("tokenseguridad", resultado.token);
        localStorage.setItem("idUsuarioLogeado",resultado.id);

        return { exito: true, resultado };

    } catch (error) {
        console.error('Error al iniciar sesión:', error);
        throw error;
    }
}


// REGISTRAR USUARIO
async function RegistrarUsuario() {

    console.log("Inicio del registro...");

    const datos = {
        nombreApellido: document.getElementById("Username").value,
        email: document.getElementById("Useremail").value,
        telefono: document.getElementById("phone").value,
        direccionCompleta : document.getElementById("direccionCompleta").value,
        provincia: document.getElementById("provincia").value,
        distrito : document.getElementById("distrito").value,
        contrasenia:document.getElementById('password').value,
    };

    console.log("Datos enviados a la API:", datos);
    try {
        const response = await fetch(`${API_URL}/UserInfo/RegistrarUsuario`, {  
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(datos),
        });

        const resultado = await response.json();

        if (!response.ok) {
            return { exito: false, resultado };
        }

        return { exito: true, resultado };
    } catch (error) {
        console.error('Error al registrar usuario:', error);
        throw error;
    }
}


// ACTUALIZAR INFORMACION DE USUARIO
async function ActualizarInformacionUsuario(usuarioActualizado){
    const token = localStorage.getItem("tokenseguridad"); 
    try{
        const res = await fetch(`${API_URL}/UsuarioRegistrado/ActualizarInformacionUsuario`, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json',
                        'Authorization': `Bearer ${token}`,
             },
            body: JSON.stringify(usuarioActualizado)
        });

        // Intentar leer como JSON, si falla leer como texto
        let data;
        const contentType = res.headers.get("content-type");
        
        const texto = await res.text();
        data = { mensaje: texto };

        console.log('Respuesta API:', data);

        // Si el servidor devuelve un error (400, 500, etc)
        if(!res.ok) {
            return {
                exito: false,
                mensaje: data.mensaje || data || "Error en la API"
            };
        }

        return data;

    } catch (error) {
        console.error('Error en la actualizacion:', error);
        return {
            exito: false,
            mensaje: "Error de conexión"
        };
    }
}


// CONSULTA TODOS LOS PRODUCTOS NUEVOS POR GENERO
async function ProductosNuevosPorGenero() {
    let genero = localStorage.getItem("genero");
    console.log("Género que se enviará a la API:", genero);  
    if (!genero) {
        console.error("No hay género seleccionado en localStorage");
        return [];
    }

    try {
        const response = await fetch(`${API_URL}/ProductoRopa/ProductosNuevosPorGenero?genero=${genero}`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
            },
            
        });
        console.log("URL enviada:", response);              
        console.log('Se han recibido los productos:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const productos = await response.json();
        console.log('Productos obtenidos:', productos);
        return productos;

    } catch (error) {
        console.error('Error en la consulta de productos nuevos:', error);
        throw error;
    }
}


// CONSULTA TODOS LOS PRODUCTOS POR GENERO
async function ProductosPorGenero() {
    let genero = localStorage.getItem("genero");
    console.log("Género que se enviará a la API:", genero);  
    if (!genero) {
        console.error("No hay género seleccionado en localStorage");
        return [];
    }

    try {
        const response = await fetch(`${API_URL}/ProductoRopa/GetProductosRopaGenero?genero=${genero}`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
            },
            
        });
        console.log("URL enviada:", response);              
        console.log('Se han recibido los productos:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const productos = await response.json();
        console.log('Productos obtenidos:', productos);
        return productos;

    } catch (error) {
        console.error('Error en la consulta de productos nuevos:', error);
        throw error;
    }
}


// CONSULTA TODOS LOS PRODUCTOS POR GENERO Y CATEGORIA
async function ProductosPorGeneroCategoria() {
    let genero = localStorage.getItem("genero");
    let categoria = localStorage.getItem("categoria");
    console.log("Género que se enviará a la API:", genero);
    console.log("Categoría que se enviará a la API:", categoria);  
    if (!genero || !categoria) {
        console.error("No hay género o categoría seleccionado en localStorage");
        return [];
    }

    try {
        const response = await fetch(`${API_URL}/ProductoRopa/GetProductosRopaCategoriaYgenero?genero=${genero}&categoria=${categoria}`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
            },
            
        });
        console.log("URL enviada:", response);              
        console.log('Se han recibido los productos:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const productos = await response.json();
        console.log('Productos obtenidos:', productos);
        return productos;

    } catch (error) {
        console.error('Error en la consulta de productos nuevos:', error);
        throw error;
    }
}


// PRODUCTOS MAS BARATOS - EN OFERTA
async function ProductosEconomicos() {
    let genero = localStorage.getItem("genero");
    console.log("Género que se enviará a la API:", genero);
    try {
        const response = await fetch(`${API_URL}/ProductoRopa/ListaMasBaratosGenero?genero=${genero}`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
            },
            
        });
        console.log("URL enviada:", response);              
        console.log('Se han recibido los productos:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const productos = await response.json();
        console.log('Productos obtenidos:', productos);
        return productos;

    } catch (error) {
        console.error('Error en la consulta de productos nuevos:', error);
        throw error;
    }
}


// PRODUCTOS MAS COMPRADOS
async function ProductosMasComprados() {
    let genero = localStorage.getItem("genero");
    console.log("Género que se enviará a la API:", genero);
    try {
        const response = await fetch(`${API_URL}/ProductoRopa/ListaMasCompradosGenero?genero=${genero}`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
            },
            
        });
        console.log("URL enviada:", response);              
        console.log('Se han recibido los productos:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const productos = await response.json();
        console.log('Productos obtenidos:', productos);
        return productos;

    } catch (error) {
        console.error('Error en la consulta de productos nuevos:', error);
        throw error;
    }
}


// USUARIO INFORMACION
async function InformacionDeUsuarios() {
    const tokenSeguridad = localStorage.getItem("tokenseguridad"); // Token guardado
    const id= localStorage.getItem("idUsuarioLogeado");
    if(!id){
        console.error("No hay ID seleccionado en el localStorage");
        return [];
    }

    try {
        const response = await fetch(`${API_URL}/UsuarioRegistrado/InformacionUsuario/?id=${id}`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${tokenSeguridad}`,
            },
        });

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const informacionUsuarios = await response.json();
        return informacionUsuarios;

    } catch (error) {
        console.error('Error en la consulta de los usuarios:', error);
        throw error;
    }
}


// REGISTRAR COMPRA 
async function RegistrarPedido(pedido) {
    const token = localStorage.getItem("tokenseguridad");

    if (pedido.TipoEntrega === "Tienda") {
        pedido.Direccion = pedido.Direccion || "Recogida en tienda";
        pedido.Provincia = pedido.Provincia || "N/A";
        pedido.Distrito = pedido.Distrito || "N/A";
        pedido.Referencia = pedido.Referencia || "N/A";
    }

    if (!pedido.Productos || pedido.Productos.length === 0) {
        console.error("Pedido sin productos, se cancela");
        return;
    }

    console.log("Enviando pedido:", pedido);

    try {
        const response = await fetch(`${API_URL}/UsuarioRegistrado/RegistrarCompra`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify(pedido)
        });

        const resultado = await response.json();

        if (!response.ok) {
            console.error("Error API:", resultado);
            return { exito: false, resultado };
        }

        console.log("Pedido registrado:", resultado);
        return { exito: true, resultado };

    } catch (error) {
        console.error("Error de red:", error);
        throw error;
    }
}


// CONSULTAS DEL ADMINISTRADOR

// VENTAS DEL DIA
async function VentasDelDia() {
    const token = localStorage.getItem("tokenseguridad");

    try {
        const response = await fetch(`${API_URL}/Administrador/GetVentasDelDia`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`,
            },
        });
        console.log("URL enviada:", response.url);              
        console.log('Estado de la respuesta:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const ventasDelDia = await response.json();
        console.log('Total de ventas por dia:', ventasDelDia);
        return ventasDelDia;

    } catch (error) {
        console.error('Error en la consulta las ventas del dia:', error);
        throw error;
    }
}


// INGRESOS DEL MES
async function IngresosMesActual() {
    const token = localStorage.getItem("tokenseguridad");

    try {
        const response = await fetch(`${API_URL}/Administrador/GetIngresosDelMes`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`,
            },
        });
        console.log("URL enviada:", response.url);              
        console.log('Estado de la respuesta:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const ventasDelDia = await response.json();
        console.log('Total de ingresos por mes:', ventasDelDia);
        return ventasDelDia;

    } catch (error) {
        console.error('Error en la consulta las ventas del mes:', error);
        throw error;
    }
}


// USUARIOS REGISTRADOS TOTALES
async function TotalUsuariosRegistrados() {
    const token = localStorage.getItem("tokenseguridad");

    try {
        const response = await fetch(`${API_URL}/Administrador/GetTodosLosRegistros`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`,
            },
        });
        console.log("URL enviada:", response.url);              
        console.log('Estado de la respuesta:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const registros = await response.json();
        console.log('Total de usuarios:', registros);
        return registros;

    } catch (error) {
        console.error('Error en la consulta de los usuarios:', error);
        throw error;
    }
}


// PRODUCTOS TOTALES
async function ProductosTotales() {
    const token = localStorage.getItem("tokenseguridad"); 

    try {
        const response = await fetch(`${API_URL}/Administrador/ProductosTotales`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`,
            },
        });

        console.log("URL enviada:", response.url);              
        console.log('Estado de la respuesta:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const productos = await response.json();
        console.log('Productos obtenidos:', productos);
        return productos;

    } catch (error) {
        console.error('Error en la consulta de productos totales:', error);
        throw error;
    }
}


// VENTAS TOTALES
async function VentasTotales() {
    const token = localStorage.getItem("tokenseguridad");
     try {
        const response = await fetch(`${API_URL}/Administrador/VentasAgrupadasTotales`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`,
            },
        });

        console.log("URL enviada:", response.url);              
        console.log('Estado de la respuesta:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const ventas = await response.json();
        console.log('Ventas obtenidos:', ventas);
        return ventas;

    } catch (error) {
        console.error('Error en la consulta de ventas totales:', error);
        throw error;
    }
}


// USUARIOS TOTALES
async function UsuariosTotales() {
    const token = localStorage.getItem("tokenseguridad");
     try {
        const response = await fetch(`${API_URL}/Administrador/UsuariosTotales`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`,
            },
        });

        console.log("URL enviada:", response.url);              
        console.log('Estado de la respuesta:', response.status);

        if (!response.ok) {
            throw new Error(`Error en la solicitud: ${response.status}`);
        }

        const usuarios = await response.json();
        console.log('Usuarios obtenidos:', usuarios);
        return usuarios;

    } catch (error) {
        console.error('Error en la consulta de usuarios totales:', error);
        throw error;
    }
}