document.addEventListener("DOMContentLoaded", () => {
    cargarVentasTotalesDelDia();
    cargarVentasTotalesDelMes();
    cargarUsuariosRegistrados();
});



// Esta función muestra los productos en el HTML mediante un innerHTML - Ventas del dia
function mostrarVentas(lista) {
    const contenedor = document.getElementById("contenedor-estadistica");
    contenedor.innerHTML = ""; // Limpiamos antes de mostrar

    lista.forEach(ventas => {
        const item = document.createElement("div"); // Creamos el div
        if(ventas.totales>20){
        item.classList.add("contenido"); // Clase para estilos
        item.innerHTML = `
            <p class="numero-estadistica">Prendas vendidas: ${ventas.totales}+</p>
            <p class="cambio-estadistica aumento"></p>
            <div class="mini-grafica">
            <img src="Recursos/imagenes/iconos-admin/grafico.png" alt="grafica">
            </div>
        `;
        }else{
            item.classList.add("contenido"); // Clase para estilos
             item.innerHTML = `
            <p class="numero-estadistica">${ventas.totales}+</p>
            <p class="cambio-estadistica aumento"></p>
            <div class="mini-grafica">
            <img src="Recursos/imagenes/iconos-admin/image.png" alt="grafica">
            </div>
        `;
        }
        contenedor.appendChild(item);
    });
}

// Funcion para mostrar el encabezado de acuerdo a los meses de nuestra base de datos
function mostrarVentasPorMes(lista) {
    const contenedor = document.getElementById("contenedor-encabezado");
    const contenedor1 = document.getElementById("contenedor-estadistica1");

    contenedor.innerHTML = "";
    contenedor1.innerHTML = "";

    lista.forEach(ventasDelMes => {
        // Encabezado
        const encabezado = document.createElement("div");
        encabezado.classList.add("encabezado-estadistica");
        encabezado.innerHTML = `
            <h3>Ingresos de ${ventasDelMes.mes} del ${ventasDelMes.año}</h3>
            <span class="icono-estadistica"></span>
        `;
        contenedor.appendChild(encabezado);

        // Contenido
        const contenido = document.createElement("div");
        contenido.classList.add("contenido");
        contenido.innerHTML = `
            <p class="numero-estadistica">$${ventasDelMes.ingresosTotales.toFixed(2)}</p>
            <div class="mini-grafica">
                <img src="Recursos/imagenes/iconos-admin/informe-grafico.png" alt="grafica"/>
            </div>
        `;
        contenedor1.appendChild(contenido);
    });
}

// Esta función muestra los productos en el HTML mediante un innerHTML - Ventas del dia
function mostrarRegistrosUsuarios(lista) {
    const contenedor = document.getElementById("contenedor-estadistica2");
    contenedor.innerHTML = ""; // Limpiamos antes de mostrar

    lista.forEach(usuarios => {
        const item = document.createElement("div"); // Creamos el div
        item.classList.add("contenido1");
        item.innerHTML = `
             <p class="numero-estadistica">${usuarios.totales}</p>
             <p class="cambio-estadistica aumento">+</p>
             <div class="mini-grafica">
             <img src="Recursos/imagenes/iconos-admin/User.png" alt="grafica">
             </div>
        `;
        contenedor.appendChild(item);
    });
}


//Funcion que carga las ventas del dia
async function cargarVentasTotalesDelDia() {
    try {
        const ventasDelDia = await VentasDelDia();
        if (ventasDelDia && ventasDelDia.length > 0) {
            mostrarVentas(ventasDelDia);
        } else {
            console.log("No se encontraron ventas para el día de hoy.");
        }
    } catch (error) {
        console.error("Error al cargar las ventas totales:", error);
    }
}

//Funcion que cargan las ventas del mes
async function cargarVentasTotalesDelMes() {
    try {
        const ventasDelMes = await IngresosMesActual();
        if (ventasDelMes && ventasDelMes.length > 0) {
            mostrarVentasPorMes(ventasDelMes);
        } else {
            console.log("No se encontraron ventas en este mes.");
        }
    } catch (error) {
        console.error("Error al cargar las ventas totales:", error);
    }
}

//Funcion que carga los usuarios registrados
async function cargarUsuariosRegistrados() {
    try {
        const registrosUsuarios = await TotalUsuariosRegistrados();
        if (registrosUsuarios && registrosUsuarios.length > 0) {
            mostrarRegistrosUsuarios(registrosUsuarios);
        } else {
            console.log("No se encontraron usuarios registrados.");
        }
    } catch (error) {
        console.error("Error al cargar los registros de usuarios:", error);
    }
}


//FUNCIONES DE LAS TABLAS

function TablaSeleccionada(selectedCategory) {
	if (selectedCategory === 'ventas') {
    cargarTablaVentas();
	}else if (selectedCategory==='usuarios'){
    cargarTablaUsuarios();
    }else if (selectedCategory==='productos'){
     cargarTablaProductos();
    }
}


// MOSTRAR TABLA VENTAS
function mostrarTablaVentas(lista) {
    const contenedor = document.getElementById("contenido-tablas");
    contenedor.innerHTML = ""; // Limpiar contenido anterior

    // Crear contenedor para la tabla (tarjeta)
    const divTabla = document.createElement("div");
    divTabla.classList.add("contenido-tabla"); // aquí se aplica el CSS

    // Crear tabla
    const tabla = document.createElement("table");
    tabla.innerHTML = `
        <caption>VENTAS</caption>
        <thead>
            <tr>
                <th>ID</th>
                <th>Producto</th>
                <th>Género</th>
                <th>Cantidad Total</th>
                <th>Precio Individual</th>
                <th>Total Generado</th>
            </tr>
        </thead>
        <tbody></tbody>
    `;

    const tbody = tabla.querySelector("tbody");

    // Agregar filas dinámicamente
    lista.forEach(venta => {
        const fila = document.createElement("tr");
        fila.innerHTML = `
            <td>${venta.idProducto}</td>
            <td>${venta.nombreProducto}</td>
            <td>${venta.genero}</td>
            <td>${venta.cantidadTotal}</td>
            <td>€${venta.precioIndividual.toFixed(2)}</td>
            <td>€${venta.totalGenerado.toFixed(2)}</td>
        `;
        tbody.appendChild(fila);
    });

    // Añadir la tabla dentro del div
    divTabla.appendChild(tabla);

    // Añadir el div al contenedor principal
    contenedor.appendChild(divTabla);
}



// MOSTRAR TABLA USUARIO
function mostrarTablaUsuarios(lista) {
    const contenedor = document.getElementById("contenido-tablas");
    contenedor.innerHTML = ""; // Limpiar contenido anterior

    // Crear contenedor para la tabla (tarjeta)
    const divTabla = document.createElement("div");
    divTabla.classList.add("contenido-tabla"); // aquí se aplica el CSS

    // Crear tabla
    const tabla = document.createElement("table");
    tabla.innerHTML = `
        <caption>USUARIOS</caption>
        <thead>
            <tr>
                <th>Nombre completo</th>
                <th>Email</th>
                <th>Telefono</th>
                <th>Rol</th>
            </tr>
        </thead>
        <tbody></tbody>
    `;

    const tbody = tabla.querySelector("tbody");

    // Agregar filas dinámicamente
    lista.forEach(usuario => {
        const fila = document.createElement("tr");
        fila.innerHTML = `
            <td>${usuario.nombreApellido}</td>
            <td>${usuario.email}</td>
            <td>${usuario.telefono}</td>
            <td>${usuario.rol}</td>

        `;
        tbody.appendChild(fila);
    });

    // Añadir la tabla dentro del div
    divTabla.appendChild(tabla);

    // Añadir el div al contenedor principal
    contenedor.appendChild(divTabla);
}


// MOSTRAR TABLA DE PRODUCTOS
function mostrarTablaProductos(lista) {
    const contenedor = document.getElementById("contenido-tablas");
    contenedor.innerHTML = ""; // Limpiar contenido anterior

    // Crear contenedor para la tabla (tarjeta)
    const divTabla = document.createElement("div");
    divTabla.classList.add("contenido-tabla"); // aquí se aplica el CSS

    // Crear tabla
    const tabla = document.createElement("table");
    tabla.innerHTML = `
        <caption>PRODUCTOS</caption>
        <thead>
            <tr>
                <th>ID</th>
                <th>Nombre producto</th>
                <th>Genero</th>
                <th>Categoria</th>
                <th>Precio</th>
                <th>Imagen</th>
            </tr>
        </thead>
        <tbody></tbody>
    `;

    const tbody = tabla.querySelector("tbody");

    // Agregar filas dinámicamente
    lista.forEach(productos => {
        const fila = document.createElement("tr");
        fila.innerHTML = `
            <td>${productos.idProducto}</td>
            <td>${productos.nombreProducto}</td>
            <td>${productos.genero}</td>
            <td>${productos.categoria}</td>
            <td>€${productos.precio.toFixed(2)}</td>
            <td><div class="imagen-producto1" style="background-image: url('${productos.enlaceIMG}')"></td>
        `;
        tbody.appendChild(fila);
    });

    // Añadir la tabla dentro del div
    divTabla.appendChild(tabla);

    // Añadir el div al contenedor principal
    contenedor.appendChild(divTabla);
}


//Funcion que carga todas las ventas
async function cargarTablaVentas() {
    try {
        const ventasTotales = await VentasTotales();
        if (ventasTotales && ventasTotales.length > 0) {
            mostrarTablaVentas(ventasTotales)
        } else {
            console.log("No se encontraron los datos de la tabla de ventas.");
        }
    } catch (error) {
        console.error("Error al cargar:", error);
    }
}


//Funcion que carga todos los usuarios
async function cargarTablaUsuarios() {
    try {
        const usuariosTot = await UsuariosTotales();
        if (usuariosTot && usuariosTot.length > 0) {
            mostrarTablaUsuarios(usuariosTot)
        } else {
            console.log("No se encontraron los datos de la tabla de usuarios.");
        }
    } catch (error) {
        console.error("Error al cargar:", error);
    }
}


//Funcion que carga todos los productos
async function cargarTablaProductos() {
    try {
        const productosTot = await ProductosTotales();
        if (productosTot && productosTot.length > 0) {
            mostrarTablaProductos(productosTot)
        } else {
            console.log("No se encontraron los datos de la tabla de productos.");
        }
    } catch (error) {
        console.error("Error al cargar:", error);
    }
}