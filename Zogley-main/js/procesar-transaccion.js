// CLASE PROCESADOR DE TRANSACCIONES
class ProcesadorTransaccion {
  constructor() {
    // Cargar carrito desde localStorage o inicializar vacío
    this.carrito = JSON.parse(localStorage.getItem("carritoZogley")) || [];
    this.tipoEntrega = "recoger"; // Valor por defecto de entrega
    this.init(); // Inicializa la clase
  }

  // INICIALIZA LA CLASE
  init() {
    // Si el carrito está vacío, redirige al inicio
    if (this.carrito.length === 0) {
      alert("Tu carrito está vacío. Serás redirigido al inicio.");
      window.location.href = "index.html";
      return;
    }

    this.cargarProductos(); // Mostrar productos en la página
    this.actualizarTotales(); // Calcular totales iniciales
    this.configurarEventos(); // Configurar eventos de la UI
  }

  // EXTRAE PRECIO NUMERICO DE STRING
  extraerPrecioNumerico(precioStr) {
    const match = precioStr?.match(/\d+\.?\d*/); // Buscar números con o sin decimales
    return match ? parseFloat(match[0]) : 0;
  }

  // CARGA PRODUCTOS EN LA VISTA
  cargarProductos() {
    const listaProductos = document.getElementById("lista-productos");
    listaProductos.innerHTML = "";

    this.carrito.forEach((producto) => {
      const precioNum = this.extraerPrecioNumerico(producto.precio);
      const subtotal = precioNum * (producto.cantidad || 1);

      // HTML de cada producto en el carrito
      const productoHTML = `
        <div class="producto-item">
          <img src="${producto.imagen || "Recursos/imagenes/placeholder.jpg"}" 
               alt="${producto.nombre}" 
               class="producto-imagen"
               onerror="this.src='Recursos/imagenes/placeholder.jpg'">
          <div class="producto-info">
            <div class="producto-nombre">${producto.nombre}</div>
            <div class="producto-detalles">Talla: ${producto.talla || "Única"}</div>
            <div class="producto-precio-cantidad">
              <span class="producto-cantidad">Cantidad: ${producto.cantidad || 1}</span>
              <span class="producto-precio">$${subtotal.toFixed(2)}</span>
            </div>
          </div>
        </div>
      `;

      listaProductos.innerHTML += productoHTML;
    });
  }

  // ACTUALIZA LOS TOTALES DE LA COMPRA
  actualizarTotales() {
    // Sumar precios de todos los productos
    const subtotal = this.carrito.reduce((total, item) => {
      const precioNum = this.extraerPrecioNumerico(item.precio);
      return total + precioNum * (item.cantidad || 1);
    }, 0);

    const costoEnvio = this.tipoEntrega === "envio" ? 5.0 : 0; // Costo de envío
    const itbms = subtotal * 0.07; // 7% de impuesto
    const total = subtotal + costoEnvio + itbms;

    // Actualizar valores en la página
    document.getElementById("subtotal-valor").textContent = `${subtotal.toFixed(2)}`;
    document.getElementById("envio-valor").textContent = costoEnvio > 0 ? `${costoEnvio.toFixed(2)}` : "Gratis";
    document.getElementById("itbms-valor").textContent = `${itbms.toFixed(2)}`;
    document.getElementById("total-valor").textContent = `${total.toFixed(2)}`;
  }

  // CONFIGURA EVENTOS DE LA PAGINA
  configurarEventos() {
    // Cambio de tipo de entrega (radio buttons)
    const opcionesEntrega = document.querySelectorAll('.opcion-entrega input[type="radio"]');
    opcionesEntrega.forEach((radio) => {
      radio.addEventListener("change", (e) => {
        // Actualizar clases activas
        document.querySelectorAll(".opcion-entrega").forEach((opt) => {
          opt.classList.remove("active");
        });
        e.target.closest(".opcion-entrega").classList.add("active");

        // Mostrar/ocultar sección de dirección según tipo de entrega
        const seccionDireccion = document.getElementById("seccion-direccion");
        this.tipoEntrega = e.target.value;
        seccionDireccion.style.display = this.tipoEntrega === "envio" ? "block" : "none";

        this.actualizarTotales(); // Recalcular totales
      });
    });

    // Botón editar productos
    document.getElementById("btn-editar").addEventListener("click", () => {
      this.abrirModalEdicion();
    });

    // Botón confirmar pedido
    document.getElementById("btn-confirmar").addEventListener("click", () => {
      this.confirmarPedido();
    });

    // Cerrar modal
    const btnsCerrar = document.querySelectorAll(".btn-cerrar-modal");
    btnsCerrar.forEach((btn) => {
      btn.addEventListener("click", () => {
        this.cerrarModal("modal-editar");
      });
    });

    // Cerrar modal al hacer clic fuera
    document.querySelectorAll(".modal").forEach((modal) => {
      modal.addEventListener("click", (e) => {
        if (e.target === modal) {
          this.cerrarModal(modal.id);
        }
      });
    });
  }

  // ABRE MODAL DE EDICION DE PRODUCTOS
  abrirModalEdicion() {
    const modal = document.getElementById("modal-editar");
    const productosEditables = document.getElementById("productos-editables");

    productosEditables.innerHTML = "";

    this.carrito.forEach((producto, index) => {
      const precioNum = this.extraerPrecioNumerico(producto.precio);
      const subtotal = precioNum * (producto.cantidad || 1);
      
      // HTML de cada producto editable
      const productoHTML = `
        <div class="producto-editable" data-index="${index}">
          <img src="${producto.imagen || "Recursos/imagenes/placeholder.jpg"}" 
               alt="${producto.nombre}" 
               class="producto-editable-imagen"
               onerror="this.src='Recursos/imagenes/placeholder.jpg'">
          <div class="producto-editable-info">
            <div class="producto-editable-nombre">${producto.nombre}</div>
            <div class="producto-editable-detalles">
              Talla: ${producto.talla || "Única"} | 
              Precio unitario: ${producto.precio} | 
              Subtotal: $${subtotal.toFixed(2)}
            </div>
            <div class="producto-editable-controles">
              <div class="control-cantidad">
                <label>Cantidad:</label>
                <button class="btn-cantidad-modal btn-menos" data-index="${index}">-</button>
                <input type="number" 
                       class="cantidad-input" 
                       value="${producto.cantidad || 1}" 
                       min="1" 
                       data-index="${index}">
                <button class="btn-cantidad-modal btn-mas" data-index="${index}">+</button>
              </div>
              <button class="btn-eliminar-modal" data-index="${index}">Eliminar</button>
            </div>
          </div>
        </div>
      `;

      productosEditables.innerHTML += productoHTML;
    });

    // Configurar eventos dentro del modal
    this.configurarEventosModal();
    modal.classList.add("show"); // Mostrar modal
  }

  // CONFIGURA EVENTOS DEL MODAL DE EDICION
  configurarEventosModal() {
    // Botones de cantidad
    document.querySelectorAll(".btn-menos").forEach((btn) => {
      btn.addEventListener("click", (e) => {
        const index = parseInt(e.target.getAttribute("data-index"));
        const input = document.querySelector(`.cantidad-input[data-index="${index}"]`);
        const nuevaCantidad = Math.max(1, parseInt(input.value) - 1);
        input.value = nuevaCantidad;
        this.actualizarSubtotalModal(index, nuevaCantidad);
      });
    });

    document.querySelectorAll(".btn-mas").forEach((btn) => {
      btn.addEventListener("click", (e) => {
        const index = parseInt(e.target.getAttribute("data-index"));
        const input = document.querySelector(`.cantidad-input[data-index="${index}"]`);
        const nuevaCantidad = parseInt(input.value) + 1;
        input.value = nuevaCantidad;
        this.actualizarSubtotalModal(index, nuevaCantidad);
      });
    });

    // Inputs de cantidad manual
    document.querySelectorAll(".cantidad-input").forEach((input) => {
      input.addEventListener("change", (e) => {
        const index = parseInt(e.target.getAttribute("data-index"));
        const nuevaCantidad = Math.max(1, parseInt(e.target.value) || 1);
        e.target.value = nuevaCantidad;
        this.actualizarSubtotalModal(index, nuevaCantidad);
      });
    });

    // Botones eliminar producto
    document.querySelectorAll(".btn-eliminar-modal").forEach((btn) => {
      btn.addEventListener("click", (e) => {
        const index = parseInt(e.target.getAttribute("data-index"));
        if (confirm("¿Eliminar este producto del carrito?")) {
          this.carrito.splice(index, 1);
          
          if (this.carrito.length === 0) {
            alert("Tu carrito está vacío. Serás redirigido al inicio.");
            localStorage.setItem("carritoZogley", JSON.stringify(this.carrito));
            window.location.href = "index.html";
            return;
          }
          
          this.abrirModalEdicion(); // Recargar modal
        }
      });
    });

    // Guardar cambios de cantidades
    document.querySelector(".btn-guardar-cambios").addEventListener("click", () => {
      document.querySelectorAll(".cantidad-input").forEach((input) => {
        const index = parseInt(input.getAttribute("data-index"));
        const cantidad = parseInt(input.value);
        if (this.carrito[index]) {
          this.carrito[index].cantidad = cantidad;
        }
      });

      // Guardar en localStorage y actualizar vista
      localStorage.setItem("carritoZogley", JSON.stringify(this.carrito));
      this.cargarProductos();
      this.actualizarTotales();
      this.cerrarModal("modal-editar");
    });
  }

  // ACTUALIZA SUBTOTAL EN MODAL
  actualizarSubtotalModal(index, nuevaCantidad) {
    const producto = this.carrito[index];
    if (producto) {
      const precioNum = this.extraerPrecioNumerico(producto.precio);
      const subtotal = precioNum * nuevaCantidad;
      const detallesElement = document.querySelector(
        `.producto-editable[data-index="${index}"] .producto-editable-detalles`
      );
      if (detallesElement) {
        detallesElement.innerHTML = `
          Talla: ${producto.talla || "Única"} | 
          Precio unitario: ${producto.precio} | 
          Subtotal: $${subtotal.toFixed(2)}
        `;
      }
    }
  }

  // CIERRA MODAL
  cerrarModal(modalId) {
    const modal = document.getElementById(modalId);
    modal.classList.remove("show");
  }

  // VALIDA FORMULARIO DE PEDIDO
  validarFormulario() {
    const nombre = document.getElementById("nombre").value.trim();
    const email = document.getElementById("email").value.trim();
    const telefono = document.getElementById("telefono").value.trim();

    if (!nombre || !email || !telefono) {
      alert("Por favor completa todos los campos obligatorios del formulario.");
      return false;
    }

    // Validar email
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(email)) {
      alert("Por favor ingresa un correo electrónico válido.");
      return false;
    }

    // Si es envío, validar dirección
    if (this.tipoEntrega === "envio") {
      const direccion = document.getElementById("direccion").value.trim();
      const provincia = document.getElementById("provincia").value.trim();
      const distrito = document.getElementById("distrito").value.trim();

      if (!direccion || !provincia || !distrito) {
        alert("Por favor completa todos los campos de dirección de envío.");
        return false;
      }
    }

    return true;
  }

  // CONFIRMA Y REGISTRA EL PEDIDO
  async confirmarPedido() {
    if (!this.validarFormulario()) return;

    const idUsuario = parseInt(localStorage.getItem("idUsuarioLogeado")); 
    const total = parseFloat(document.getElementById("total-valor").textContent.replace('$','')) || 0;

    const esEnvio = this.tipoEntrega === "envio";

    const pedidoDTO = {
        IdUsuario: idUsuario,
        TipoEntrega: this.tipoEntrega,
        Direccion: esEnvio ? document.getElementById("direccion")?.value || null : null,
        Provincia: esEnvio ? document.getElementById("provincia")?.value || null : null,
        Distrito: esEnvio ? document.getElementById("distrito")?.value || null : null,
        Referencia: esEnvio ? document.getElementById("referencia")?.value || null : null,
        Total: total,
        Productos: this.carrito.map(producto => ({
            IdProducto: producto.idProducto,
            Cantidad: producto.cantidad,
            PrecioUnitario: this.extraerPrecioNumerico(producto.precio),
            Talla: producto.talla || producto.Talla || null
        }))
    };

    console.log("Pedido enviado: ", pedidoDTO);

    const resultado = await RegistrarPedido(pedidoDTO);

    if (resultado.exito) {
        localStorage.removeItem("carritoZogley");
        document.getElementById("numero-pedido").textContent = "ZG" + Date.now().toString().slice(-8);
        document.getElementById("modal-confirmacion").classList.add("show");
    } else {
        alert("Error al registrar el pedido: " + (resultado.error || JSON.stringify(resultado.resultado)));
    }
  }
}

// INICIALIZA CUANDO EL DOM ESTA LISTO
document.addEventListener("DOMContentLoaded", () => {
  new ProcesadorTransaccion(); // Inicializar carrito y totales
  cargarDatosUsuario(); // Cargar información del usuario
});

// CARGA DATOS DE USUARIO
async function cargarDatosUsuario() {
  const infoUsuario = await InformacionDeUsuarios(); // Llamada API o SP
  generarForm(infoUsuario); // Generar formulario
}

// GENERA FORMULARIO CON DATOS DE USUARIO
function generarForm(usuario){
  const contenedor = document.getElementById("usuarioInformacion");
  contenedor.innerHTML = "";

  // Formulario de datos básicos
  const usuarioInfoHTML = `
      <form id="form-usuario">
        <div class="form-group">
          <label for="nombre">Nombre Completo *</label>
          <input type="text" id="nombre" value="${usuario.nombreApellido}" readonly required placeholder="Tu nombre">
        </div>

        <div class="form-group">
          <label for="email">Correo Electrónico *</label>
          <input type="email" id="email" value="${usuario.email}" readonly required placeholder="tu@email.com">
        </div>

        <div class="form-group">
          <label for="telefono">Teléfono *</label>
          <input type="tel" id="telefono" value="${usuario.telefono}" readonly required placeholder="+507 1234-5678">
        </div>
      </form>
    `;
  contenedor.innerHTML += usuarioInfoHTML;

  // Formulario de dirección de envío
  const contenedor2 = document.getElementById("informacionDireccion");
  contenedor2.innerHTML="";
  const usuarioDireccionesHTML=`
    <h3>Dirección de Envío</h3>
    <div class="form-group">
        <label for="direccion">Dirección Completa *</label>
        <input type="text" id="direccion" placeholder="Calle, número, edificio"value="${usuario.direccionCompleta}">
    </div>
    
    <div class="form-row">
        <div class="form-group">
            <label for="provincia">Provincia *</label>
            <input type="text" id="provincia" placeholder="Panamá" value="${usuario.provincia}">
        </div>
        
        <div class="form-group">
            <label for="distrito">Distrito *</label>
            <input type="text" id="distrito" placeholder="San Miguelito" value="${usuario.distrito}">
        </div>
    </div>
    
    <div class="form-group">
        <label for="referencia">Referencias</label>
        <textarea id="referencia" rows="2" placeholder="Casa blanca, portón negro..."></textarea>
    </div>`;
  contenedor2.innerHTML += usuarioDireccionesHTML;
}
