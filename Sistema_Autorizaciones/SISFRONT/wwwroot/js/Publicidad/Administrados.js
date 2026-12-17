

const representanteLegalSelect =
    document.getElementById("representanteLegalSelect");

let representantesLegales = [];

document.addEventListener("DOMContentLoaded", function () {

    const form = document.getElementById("formRegistrarPersona");

    if (!form) return;

    const tipoPersona = document.getElementById("tipo_persona");
    const tipoDocumento = document.getElementById("tipo_doc");

    const datosJuridicos = document.getElementById("datosPersonaJuridica");

    const datosNaturales = document.getElementById("datosPersonaNatural");
    const datosUbicacionContacto = document.getElementById("datosUbicacionContacto");
    const contenedorTipoDocumento = document.getElementById("contenedorTipoDocumento");

    const btnRegistrar = document.getElementById("btnRegistrarPersona");

    // =====================================================
    // FUNCIONES AUXILIARES
    // =====================================================

    async function consumirApi(url, opciones = {}) {

        const response = await fetch(url, opciones);

        const contenido = await response.text();

        let resultado;

        try {
            resultado = contenido ? JSON.parse(contenido) : {};
        } catch {
            throw new Error(
                `El servidor devolvió una respuesta no válida. Código HTTP: ${response.status}`
            );
        }

        if (!response.ok || resultado.exito === false) {
            throw new Error(
                resultado.mensaje || `Error HTTP ${response.status}`
            );
        }

        return resultado.data;
    }



    // =====================================================
    // LISTAR REGISTROS DE PERSONAS
    // =====================================================

    let registrosPersonas = [];
    let columnaOrdenada = -1;
    let ordenAscendente = true;

    // Obtener valores considerando camelCase o PascalCase
    function obtenerDato(objeto, propiedad) {

        if (objeto[propiedad] !== undefined && objeto[propiedad] !== null) {
            return objeto[propiedad];
        }

        const propiedadPascal =
            propiedad.charAt(0).toUpperCase() + propiedad.slice(1);

        return objeto[propiedadPascal] ?? "";
    }

    // Formatear fecha
    function formatearFecha(fecha) {

        if (!fecha) return "";

        const valor = new Date(fecha);

        if (Number.isNaN(valor.getTime())) {
            return fecha;
        }

        return valor.toLocaleString("es-PE", {
            timeZone: "America/Lima",
            day: "2-digit",
            month: "2-digit",
            year: "numeric",
            hour: "2-digit",
            minute: "2-digit",
            hour12: false
        });
    }

    // Mostrar registros en la tabla
    function mostrarRegistros(registros) {

        const tbody = document.getElementById("tbodyRegistros");
        const total = document.getElementById("totalRegistros");

        if (!tbody || !total) return;

        tbody.innerHTML = "";

        total.textContent = `Total registros: ${registros.length}`;

        if (registros.length === 0) {

            const fila = document.createElement("tr");
            const celda = document.createElement("td");

            celda.colSpan = 14;
            celda.className = "text-center text-muted py-4";
            celda.textContent = "No se encontraron registros.";

            fila.appendChild(celda);
            tbody.appendChild(fila);

            return;
        }

        registros.forEach((registro, indice) => {

            const fila = document.createElement("tr");

            const tipoDocumento = obtenerDato(registro, "tipo_doc");

            const tipoDocumentoMostrar =
                tipoDocumento?.trim().toUpperCase() === "CARNET DE EXTRANJERÍA" ||
                    tipoDocumento?.trim().toUpperCase() === "CARNÉ DE EXTRANJERÍA"
                    ? "C.E."
                    : tipoDocumento;

            const valores = [
                indice + 1,                                      // N.º
                obtenerDato(registro, "nombre"),                 // Nombre / Razón social
                tipoDocumentoMostrar,                            // Tip. docum.
                obtenerDato(registro, "nrodni"),                 // N.º docum.
                obtenerDato(registro, "tipo_persona"),           // Tip. persona
                obtenerDato(registro, "nroruc"),                 // RUC
                obtenerDato(registro, "empresa_denominacion"),   // Denominación de empresa
                obtenerDato(registro, "correo"),                 // Correo
                obtenerDato(registro, "telefono"),               // Teléfono
                obtenerDato(registro, "direccion"),              // Dirección
                obtenerDato(registro, "nropartida_e"),           // Partida electrónica
                obtenerDato(registro, "nroAsiento_sunarp"),      // Asiento SUNARP
                obtenerDato(registro, "operador"),               // Operador
                formatearFecha(obtenerDato(registro, "fecharegistro")) // Fecha de registro
            ];
            valores.forEach((valor, posicion) => {

                const celda = document.createElement("td");

                celda.textContent = valor === "" || valor === null
                    ? "-"
                    : String(valor);

                if (posicion === 0) {
                    celda.classList.add("text-center");
                }

                fila.appendChild(celda);

            });

            tbody.appendChild(fila);

        });
    }

    // Consultar registros al backend
    async function cargarRegistros() {

        const tbody = document.getElementById("tbodyRegistros");

        if (!tbody) return;

        tbody.innerHTML = `
        <tr>
            <td colspan="14" class="text-center py-4">
                <span class="spinner-border spinner-border-sm me-2"></span>
                Cargando registros...
            </td>
        </tr>
    `;

        try {

            const data = await consumirApi(
                "/Publicidad/ListarRegistros"
            );

            registrosPersonas = Array.isArray(data) ? data : [];


            mostrarRegistros(registrosPersonas);

        } catch (error) {

            console.error("Error al listar registros:", error);

            tbody.innerHTML = `
            <tr>
                <td colspan="14" class="text-center text-danger py-4">
                    No se pudieron cargar los registros.
                </td>
            </tr>
        `;

            const total = document.getElementById("totalRegistros");

            if (total) {
                total.textContent = "Total registros: 0";
            }

        }
    }



    // =====================================================
    // BUSCAR REGISTROS DESDE LA API
    // =====================================================

    async function buscarRegistros() {

        const dni = document.getElementById("buscarDni")?.value.trim() || "";
        const ruc = document.getElementById("buscarRuc")?.value.trim() || "";
        const nombrePersona = document.getElementById("buscarNombrePersona")?.value.trim() || "";
        const nombreEmpresa = document.getElementById("buscarNombreEmpresa")?.value.trim() || "";

        // Validar que se haya ingresado al menos un criterio
        if (!dni && !ruc && !nombrePersona && !nombreEmpresa) {

            mostrarToast(
                "Ingrese al menos un criterio para realizar la búsqueda.",
                "warning"
            );

            return;
        }

        const botonBuscar = document.getElementById("btnBuscarRegistros");

        const parametros = new URLSearchParams();

        if (dni) parametros.append("dni", dni);
        if (ruc) parametros.append("ruc", ruc);
        if (nombrePersona) parametros.append("nombrePersona", nombrePersona);
        if (nombreEmpresa) parametros.append("nombreEmpresa", nombreEmpresa);

        try {

            activarLoaderBoton(botonBuscar, "Buscando...");

            const data = await consumirApi(
                `/Publicidad/BuscarRegistros?${parametros.toString()}`
            );

            registrosPersonas = Array.isArray(data) ? data : [];

            // Mostrar resultados en la tabla
            mostrarRegistros(registrosPersonas);

            mostrarToast(
                registrosPersonas.length > 0
                    ? `Se encontraron ${registrosPersonas.length} registros.`
                    : "No se encontraron registros con los criterios ingresados.",
                registrosPersonas.length > 0 ? "success" : "warning"
            );

        } catch (error) {

            console.error("Error al buscar registros:", error);

            mostrarToast(
                error.message || "No se pudo realizar la búsqueda.",
                "error"
            );

        } finally {

            desactivarLoaderBoton(botonBuscar);

        }
    }

    // =====================================================
    // LIMPIAR BÚSQUEDA
    // =====================================================

    function limpiarBusqueda() {

        document.getElementById("buscarDni").value = "";
        document.getElementById("buscarRuc").value = "";
        document.getElementById("buscarNombrePersona").value = "";
        document.getElementById("buscarNombreEmpresa").value = "";

        // Volver a consultar todos los registros desde la API
        cargarRegistros();
    }



    // =====================================================
    // ORDENAMIENTO DE COLUMNAS
    // =====================================================

    function inicializarOrdenamientoTabla() {

        const tabla = document.getElementById("tablaRegistros");

        if (!tabla) return;

        const encabezados = tabla.querySelectorAll("thead th");

        const propiedades = [
            null,
            "nombre",
            "empresa_denominacion",
            "tipo_persona",
            "tipo_doc",
            "nrodni",
            "nroruc",
            "correo",
            "telefono",
            "direccion",
            "nropartida_e",
            "nroAsiento_sunarp",
            "operador",
            "fecharegistro"
        ];

        encabezados.forEach((encabezado, indice) => {

            // La primera columna corresponde al número de fila
            if (indice === 0) return;

            encabezado.addEventListener("click", function () {

                if (columnaOrdenada === indice) {
                    ordenAscendente = !ordenAscendente;
                } else {
                    columnaOrdenada = indice;
                    ordenAscendente = true;
                }

                const propiedad = propiedades[indice];

                registrosPersonas.sort((a, b) => {

                    let valorA = obtenerDato(a, propiedad);
                    let valorB = obtenerDato(b, propiedad);

                    if (propiedad === "fecharegistro") {

                        valorA = new Date(valorA).getTime() || 0;
                        valorB = new Date(valorB).getTime() || 0;

                    } else {

                        valorA = String(valorA).toLowerCase().trim();
                        valorB = String(valorB).toLowerCase().trim();

                    }

                    let comparacion;

                    if (valorA < valorB) {
                        comparacion = -1;
                    } else if (valorA > valorB) {
                        comparacion = 1;
                    } else {
                        comparacion = 0;
                    }

                    return ordenAscendente
                        ? comparacion
                        : -comparacion;

                });

                // Actualizar indicadores visuales
                encabezados.forEach(th => {
                    th.classList.remove("sort-asc", "sort-desc");
                });

                encabezado.classList.add(
                    ordenAscendente ? "sort-asc" : "sort-desc"
                );

                mostrarRegistros(registrosPersonas);

            });

        });

    }


    function establecerValor(id, valor) {

        const elemento = document.getElementById(id);

        if (elemento) {
            elemento.value = valor ?? "";
        }
    }

    function establecerRequerido(id, requerido) {

        const elemento = document.getElementById(id);

        if (elemento) {
            elemento.required = requerido;
        }
    }





    // =====================================================
    // LOADER DENTRO DEL BOTÓN
    // =====================================================

    function activarLoaderBoton(boton, texto = "Consultando...") {

        if (!boton) return;

        boton.dataset.textoOriginal = boton.innerHTML;
        boton.disabled = true;

        boton.innerHTML = `
        <span class="spinner-border spinner-border-sm me-2"
              role="status"
              aria-hidden="true"></span>
        ${texto}
    `;
    }

    function desactivarLoaderBoton(boton) {

        if (!boton) return;

        boton.disabled = false;

        if (boton.dataset.textoOriginal !== undefined) {
            boton.innerHTML = boton.dataset.textoOriginal;
            delete boton.dataset.textoOriginal;
        }
    }





    // ==========================================
    // MARCAR CAMPOS AUTOCOMPLETADOS
    // ==========================================

    function marcarAutocompletado(id) {

        const elemento = document.getElementById(id);

        if (elemento) {
            elemento.classList.add("campo-autocompletado");
        }

    }

    // ==========================================
    // LIMPIAR MARCA DE AUTOCOMPLETADO
    // ==========================================

    function quitarMarcaAutocompletado(id) {

        const elemento = document.getElementById(id);

        if (elemento) {
            elemento.classList.remove("campo-autocompletado");
        }

    }

    // ==========================================
    // LIMPIAR CAMPOS Y SUS ESTILOS
    // ==========================================

    function limpiarCampos(ids) {

        ids.forEach(id => {

            establecerValor(id, "");
            quitarMarcaAutocompletado(id);

        });

    }

    // =====================================================
    // CARGAR TIPOS DE PERSONA
    // =====================================================

    async function cargarTiposPersona() {

        try {

            const data = await consumirApi(
                "/Publicidad/ListarTipoPersona"
            );

            tipoPersona.innerHTML = '<option value="">Seleccione</option>';

            data.forEach(item => {

                const option = document.createElement("option");

                option.value = item.idTipoPersona ?? item.id_tipo_persona ?? item.id;
                option.textContent = item.descripcion ?? item.nombre ?? item.descripcion_tipo;

                tipoPersona.appendChild(option);

            });

        } catch (error) {

            console.error(error);

            mostrarToast("No se pudieron cargar los tipos de persona.", "error");
        }
    }

    // =====================================================
    // CARGAR TIPOS DE DOCUMENTO
    // =====================================================

    async function cargarTiposDocumento() {

        try {

            const data = await consumirApi(
                "/Publicidad/ListarTipoDocumento"
            );

            tipoDocumento.innerHTML = '<option value="">Seleccione</option>';

            data.forEach(item => {

                const option = document.createElement("option");

                option.value = item.idTipoDocumento ?? item.id_tipo_doc ?? item.id;
                option.textContent = item.descripcion ?? item.nombre ?? item.descripcion_tipo;

                tipoDocumento.appendChild(option);

            });

            const opcionDni = Array.from(tipoDocumento.options)
                .find(option => option.textContent.trim().toUpperCase().includes("DNI"));

            if (opcionDni) {
                tipoDocumento.value = opcionDni.value;
                tipoDocumento.dispatchEvent(new Event("change"));
            }

        } catch (error) {

            console.error(error);

            mostrarToast("No se pudieron cargar los tipos de documento.", "error");
        }
    }

    // =====================================================
    // CAMBIAR ETIQUETA SEGÚN TIPO DE DOCUMENTO
    // =====================================================


    tipoDocumento.addEventListener("change", function () {

        const opcionSeleccionada = this.options[this.selectedIndex];

        const descripcion = opcionSeleccionada
            ? opcionSeleccionada.textContent.trim().toUpperCase()
            : "";

        const etiqueta = document.getElementById("labelNumeroDocumento");
        const inputDocumento = document.getElementById("nrodni");
        const botonConsultarDni = document.getElementById("btnConsultarDni");

        if (!etiqueta || !inputDocumento) return;

        // Identificar tipo de documento
        const esDni = descripcion.includes("DNI");

        // Cambiar etiqueta y configuración
        if (esDni) {

            etiqueta.textContent = "DNI *";
            inputDocumento.placeholder = "Ingrese DNI";
            inputDocumento.maxLength = 8;

        } else if (
            descripcion.includes("EXTRANJERÍA") ||
            descripcion.includes("EXTRANJERIA")
        ) {

            etiqueta.textContent = "CE *";
            inputDocumento.placeholder = "Ingrese CE";
            inputDocumento.maxLength = 15;

        } else if (descripcion.includes("RUC")) {

            etiqueta.textContent = "RUC *";
            inputDocumento.placeholder = "Ingrese RUC";
            inputDocumento.maxLength = 11;

        } else if (descripcion.includes("PASAPORTE")) {

            etiqueta.textContent = "Pasaporte *";
            inputDocumento.placeholder = "Ingrese pasaporte";
            inputDocumento.maxLength = 15;

        } else {

            etiqueta.textContent = descripcion + " *";
            inputDocumento.placeholder = "Ingrese número de documento";
            inputDocumento.maxLength = 15;

        }

        // Mostrar consultar únicamente para DNI
        if (botonConsultarDni) {
            botonConsultarDni.hidden = !esDni;
        }

        // Limpiar datos personales cuando cambia el tipo
        limpiarCampos([
            "nrodni",
            "apellido_pat",
            "apellido_mat",
            "nombres",
            "departamento",
            "provincia",
            "distrito",
            "direccion",
            "restriccion"
        ]);

        // Limpiar estilos de restricción
        const restriccion = document.getElementById("restriccion");

        if (restriccion) {
            restriccion.classList.remove(
                "restriccion-normal",
                "restriccion-alerta"
            );
        }




        // =====================================================
        // DISTRIBUCIÓN DINÁMICA DE CAMPOS
        // =====================================================

        const colDocumento = document.getElementById("colNumeroDocumento");
        const colRestriccion = document.getElementById("colRestriccion");
        const colApellidoPaterno = document.getElementById("colApellidoPaterno");
        const colApellidoMaterno = document.getElementById("colApellidoMaterno");
        const colNombres = document.getElementById("colNombres");

        if (esDni) {

            // DNI: distribución original
            colDocumento.className = "col-md-8";
            colRestriccion.hidden = false;

            colApellidoPaterno.className = "col-md-4";
            colApellidoMaterno.className = "col-md-4";
            colNombres.className = "col-md-4";

        } else {

            // CE, RUC y PASAPORTE: distribución optimizada
            colDocumento.className = "col-md-4";
            colRestriccion.hidden = true;

            colApellidoPaterno.className = "col-md-4";
            colApellidoMaterno.className = "col-md-4";
            colNombres.className = "col-md-12";

        }



    });

    // =====================================================
    // CAMBIAR TIPO DE PERSONA
    // =====================================================

    tipoPersona.addEventListener("change", function () {

        const tipo = this.value;

        // Mostrar u ocultar secciones
        datosNaturales.hidden = tipo !== "1";
        datosJuridicos.hidden = tipo !== "2";

        datosUbicacionContacto.hidden = tipo !== "1" && tipo !== "2";

        contenedorTipoDocumento.hidden = tipo !== "1";

        // El representante legal es obligatorio para persona jurídica
        establecerRequerido(
            "representanteLegalSelect",
            tipo === "2"
        );

        // Requeridos para persona natural
        establecerRequerido("nrodni", tipo === "1");
        establecerRequerido("apellido_pat", tipo === "1");
        establecerRequerido("apellido_mat", tipo === "1");
        establecerRequerido("nombres", tipo === "1");
        establecerRequerido("tipo_doc", tipo === "1");

        // Requeridos para persona jurídica
        establecerRequerido("nroruc", tipo === "2");
        establecerRequerido("empresa_denominacion", tipo === "2");
        establecerRequerido("nropartida_e", tipo === "2");
        establecerRequerido("nroAsiento_sunarp", tipo === "2");

        // ==========================================
        // CAMBIO A PERSONA NATURAL
        // ==========================================----------------------------------------------------------------------------------------------------------------------------

        if (tipo === "1") {

            limpiarCampos([
                // Datos jurídicos
                "nroruc",
                "empresa_denominacion",
                "nropartida_e",
                "nroAsiento_sunarp",
                "nombreRepresentante",
                "desc_docide",
                "rso_nrodoc",
                "esActivo",

                // Representante
                "nrodni",
                "apellido_pat",
                "apellido_mat",
                "nombres",

                // Ubicación y contacto
                "departamento",
                "provincia",
                "distrito",
                "direccion",
                "telefono",
                "correo"
            ]);

            // Restablecer DNI como documento predeterminado
            const opcionDni = Array.from(tipoDocumento.options)
                .find(option => option.textContent.trim().toUpperCase().includes("DNI"));

            if (opcionDni) {
                tipoDocumento.value = opcionDni.value;
                tipoDocumento.dispatchEvent(new Event("change"));
            }

            // Limpiar representantes legales
            representantesLegales = [];

            const selectRepresentante = document.getElementById(
                "representanteLegalSelect"
            );

            if (selectRepresentante) {
                selectRepresentante.innerHTML =
                    '<option value="">Seleccione un representante legal</option>';
            }

        }

        // ==========================================
        // CAMBIO A PERSONA JURÍDICA
        // ==========================================

        else if (tipo === "2") {

            limpiarCampos([

                // Datos de persona natural
                "nrodni",
                "apellido_pat",
                "apellido_mat",
                "nombres",
                "restriccion",
                "ubigeo",

                // Ubicación y contacto
                "departamento",
                "provincia",
                "distrito",
                "direccion",
                "telefono",
                "correo"

            ]);

            // Restablecer tipo de documento
            tipoDocumento.value = "";

        }

        // ==========================================
        // SIN TIPO DE PERSONA
        // ==========================================

        else {

            limpiarCampos([
                "nrodni",
                "apellido_pat",
                "apellido_mat",
                "nombres",
                "nroruc",
                "empresa_denominacion",
                "nropartida_e",
                "nroAsiento_sunarp",
                "nombreRepresentante",
                "desc_docide",
                "rso_nrodoc",
                "esActivo"
            ]);

        }

    });

    // =====================================================
    // CONSULTAR DNI - RENIEC
    // =====================================================



    async function consultarDni() {

        const dni = document.getElementById("nrodni").value.trim();
        const boton = document.getElementById("btnConsultarDni");

        if (!/^\d{8}$/.test(dni)) {
            mostrarToast("Ingrese un DNI válido de 8 dígitos.", "warning");
            return;
        }

        try {

            activarLoaderBoton(boton);

            const data = await consumirApi(
                `/Publicidad/ConsultarDni?dni=${encodeURIComponent(dni)}`
            );

            establecerValor("nrodni", dni);
            establecerValor("apellido_pat", data.apPrimer);
            establecerValor("apellido_mat", data.apSegundo);
            establecerValor("nombres", data.prenombres);

            const partesUbigeo = (data.ubigeo || "").split("/");

            establecerValor("departamento", partesUbigeo[0]?.trim());
            establecerValor("provincia", partesUbigeo[1]?.trim());
            establecerValor("distrito", partesUbigeo[2]?.trim());

            establecerValor("direccion", data.direccion);

            [
                "nrodni",
                "apellido_pat",
                "apellido_mat",
                "nombres",
                "departamento",
                "provincia",
                "distrito",
                "direccion"
            ].forEach(marcarAutocompletado);

            const restriccion = document.getElementById("restriccion");

            if (restriccion) {

                restriccion.value = data.restriccion ?? "";

                restriccion.classList.remove(
                    "restriccion-normal",
                    "restriccion-alerta",
                    "campo-autocompletado"
                );

                const valorRestriccion = String(data.restriccion ?? "")
                    .trim()
                    .toUpperCase();

                if (
                    valorRestriccion === "" ||
                    valorRestriccion === "NINGUNA" ||
                    valorRestriccion === "NO" ||
                    valorRestriccion === "SIN RESTRICCION" ||
                    valorRestriccion === "SIN RESTRICCIÓN"
                ) {
                    restriccion.classList.add("restriccion-normal");
                } else {
                    restriccion.classList.add("restriccion-alerta");
                }
            }

            mostrarToast("Datos personales completados correctamente.", "success");

        } catch (error) {

            console.error(error);

            mostrarToast(
                error.message || "No se pudo consultar el DNI.",
                "error"
            );

        } finally {

            iniciarCooldownBoton(boton, 10);

        }
    }

    // =====================================================
    // CONSULTAR RUC - SUNAT
    // =====================================================




    async function consultarRuc() {

        const ruc = document.getElementById("nroruc").value.trim();
        const boton = document.getElementById("btnConsultarRuc");

        if (!/^\d{11}$/.test(ruc)) {
            mostrarToast("Ingrese un RUC válido de 11 dígitos.", "warning");
            return;
        }

        try {

            activarLoaderBoton(boton);

            const data = await consumirApi(
                `/Publicidad/ConsultarRuc?ruc=${encodeURIComponent(ruc)}`
            );

            // DATOS DE LA EMPRESA

            establecerValor("nroruc", data.ruc);
            establecerValor("empresa_denominacion", data.ddp_nombre);
            establecerValor("nropartida_e", data.des_parreg);
            establecerValor("nroAsiento_sunarp", data.des_asiento);

            [
                "nroruc",
                "empresa_denominacion",
                "nropartida_e",
                "nroAsiento_sunarp"
            ].forEach(marcarAutocompletado);

            // ESTADO ACTIVO

            const campoEstado = document.getElementById("esActivo");

            campoEstado.value = data.esActivo ? "ACTIVO" : "NO ACTIVO";

            campoEstado.classList.remove(
                "estado-activo",
                "estado-inactivo",
                "campo-autocompletado"
            );

            campoEstado.classList.add(
                data.esActivo ? "estado-activo" : "estado-inactivo"
            );

            // REPRESENTANTES LEGALES

            representantesLegales = data.representantes || [];

            const selectRepresentante = document.getElementById(
                "representanteLegalSelect"
            );

            selectRepresentante.innerHTML =
                '<option value="">Seleccione un representante legal</option>';

            representantesLegales.forEach((representante, index) => {

                const option = document.createElement("option");

                option.value = index;

                option.textContent =
                    `${representante.rso_nombre} - ${representante.rso_nrodoc}`;

                selectRepresentante.appendChild(option);

            });

            // LIMPIAR DATOS ANTERIORES

            limpiarCampos([
                "nombreRepresentante",
                "desc_docide",
                "rso_nrodoc",
                "nrodni",
                "apellido_pat",
                "apellido_mat",
                "nombres"
            ]);

            // SELECCIONAR REPRESENTANTE

            if (representantesLegales.length === 1) {

                selectRepresentante.value = "0";

                selectRepresentante.dispatchEvent(
                    new Event("change")
                );

            } else {

                selectRepresentante.value = "";

                limpiarCampos([
                    "nombreRepresentante",
                    "desc_docide",
                    "rso_nrodoc",
                    "nrodni",
                    "apellido_pat",
                    "apellido_mat",
                    "nombres"
                ]);

            }

            mostrarToast(
                representantesLegales.length > 0
                    ? `Se encontraron ${representantesLegales.length} representantes legales.`
                    : "Empresa consultada, pero no se encontraron representantes legales.",
                "success"
            );

        } catch (error) {

            console.error(error);

            mostrarToast(
                error.message || "No se pudo consultar el RUC.",
                "error"
            );

        } finally {

            iniciarCooldownBoton(boton, 10);

        }
    }




    function iniciarCooldownBoton(boton, segundos = 10) {

        if (!boton) return;

        // Recuperar el contenido original
        const contenidoOriginal = boton.dataset.textoOriginal || boton.innerHTML;

        delete boton.dataset.textoOriginal;

        let restante = segundos;

        boton.disabled = true;
        boton.innerHTML = `Espere ${restante} segundos...`;

        const intervalo = setInterval(() => {

            restante--;

            if (restante <= 0) {

                clearInterval(intervalo);

                boton.disabled = false;
                boton.innerHTML = contenidoOriginal;

                return;
            }

            boton.innerHTML = `Espere ${restante} segundos...`;

        }, 1000);
    }



    function mostrarToast(mensaje, tipo = "success") {

        const colores = {
            success: "#3bdb91",
            error: "#dc3545",
            warning: "#ffc107"
        };

        const toast = document.createElement("div");

        toast.textContent = mensaje;

        Object.assign(toast.style, {
            position: "fixed",
            top: "20px",
            right: "20px",
            zIndex: "99999",
            background: colores[tipo] || colores.success,
            color: tipo === "warning" ? "#212529" : "#fff",
            padding: "12px 20px",
            borderRadius: "6px",
            boxShadow: "0 4px 12px rgba(0,0,0,.2)",
            fontSize: "14px",
            maxWidth: "350px",
            opacity: "0",
            transition: "opacity .3s ease"
        });

        document.body.appendChild(toast);

        requestAnimationFrame(() => {
            toast.style.opacity = "1";
        });

        setTimeout(() => {

            toast.style.opacity = "0";

            setTimeout(() => toast.remove(), 300);

        }, 3000);
    }




    document.getElementById("representanteLegalSelect")
        ?.addEventListener("change", async function () {

            const indice = this.value;

            const restriccionAnterior = document.getElementById(
                "restriccionRepresentante"
            );

            restriccionAnterior.textContent = "Sin información";
            restriccionAnterior.classList.remove("bg-danger");
            restriccionAnterior.classList.add("bg-success");

            const seccionRepresentante = document.getElementById(
                "datosPersonalesRepresentante"
            );

            const etiquetaDocumento = document.getElementById(
                "labelDocumentoRepresentante"
            );

            const subtitulo = document.getElementById(
                "subtituloDatosRepresentante"
            );

            const contenedorRestriccion = document.getElementById(
                "contenedorRestriccionRepresentante"
            );

            const campoDocumento = document.getElementById("dniRepresentante");

            const campoApellidoPat = document.getElementById(
                "apellidoPatRepresentante"
            );

            const campoApellidoMat = document.getElementById(
                "apellidoMatRepresentante"
            );

            const campoNombres = document.getElementById(
                "nombresRepresentante"
            );

            // ==========================================
            // LIMPIAR DATOS ANTERIORES
            // ==========================================

            limpiarCampos([
                "dniRepresentante",
                "apellidoPatRepresentante",
                "apellidoMatRepresentante",
                "nombresRepresentante",
                "restriccionRepresentante",
                "departamento",
                "provincia",
                "distrito",
                "direccion"
            ]);

            [
                campoDocumento,
                campoApellidoPat,
                campoApellidoMat,
                campoNombres
            ].forEach(campo => {

                campo.readOnly = true;
                campo.required = false;
                campo.maxLength = 15;

            });

            quitarMarcaAutocompletado("dniRepresentante");
            quitarMarcaAutocompletado("apellidoPatRepresentante");
            quitarMarcaAutocompletado("apellidoMatRepresentante");
            quitarMarcaAutocompletado("nombresRepresentante");

            contenedorRestriccion.hidden = true;
            seccionRepresentante.hidden = true;

            // ==========================================
            // SIN REPRESENTANTE SELECCIONADO
            // ==========================================

            if (indice === "") {

                limpiarCampos([
                    "nombreRepresentante",
                    "desc_docide",
                    "rso_nrodoc"
                ]);

                return;
            }

            const representante = representantesLegales[parseInt(indice)];

            if (!representante) return;

            // ==========================================
            // DATOS GENERALES DEL REPRESENTANTE
            // ==========================================

            establecerValor(
                "nombreRepresentante",
                representante.rso_nombre
            );

            const descripcionOriginal = (representante.desc_docide || "").trim();

            // Extraer la descripción y la abreviatura del documento
            const coincidencia = descripcionOriginal.match(
                /^\s*(.*?)\s+([A-Z]{2,5})\s+\d+\s*$/
            );

            const descripcionDocumento = coincidencia
                ? `${coincidencia[1].trim()} (${coincidencia[2].trim()})`
                : descripcionOriginal;

            establecerValor("desc_docide", descripcionDocumento);

            establecerValor(
                "rso_nrodoc",
                representante.rso_nrodoc
            );

            [
                "nombreRepresentante",
                "desc_docide",
                "rso_nrodoc"
            ].forEach(marcarAutocompletado);

            // ==========================================
            // IDENTIFICAR TIPO DE DOCUMENTO
            // ==========================================

            const tipoDocumentoRepresentante =
                obtenerTipoDocumentoRepresentante(representante);

            if (!tipoDocumentoRepresentante) {

                mostrarToast(
                    "No se pudo identificar el tipo de documento del representante.",
                    "warning"
                );

                return;
            }


            const numeroDocumento = String(
                representante.rso_nrodoc || ""
            ).trim();

            // Mostrar etiqueta correspondiente
            etiquetaDocumento.textContent = descripcionDocumento + " *";

            campoDocumento.value = numeroDocumento;
            campoDocumento.maxLength = 15;
            campoDocumento.required = true;

            seccionRepresentante.hidden = false;

            // ==========================================
            // REPRESENTANTE CON DNI: CONSULTAR RENIEC
            // ==========================================

            if (tipoDocumentoRepresentante === 1) {

                subtitulo.textContent =
                    "Información obtenida mediante RENIEC";

                contenedorRestriccion.hidden = false;

                // Campos de solo lectura
                campoDocumento.readOnly = true;
                campoApellidoPat.readOnly = true;
                campoApellidoMat.readOnly = true;
                campoNombres.readOnly = true;

                campoApellidoPat.required = true;
                campoApellidoMat.required = true;
                campoNombres.required = true;

                if (!/^\d{8}$/.test(numeroDocumento)) {

                    mostrarToast(
                        "El DNI del representante no es válido.",
                        "warning"
                    );

                    return;
                }

                try {

                    const data = await consumirApi(
                        `/Publicidad/ConsultarDni?dni=${encodeURIComponent(numeroDocumento)}`
                    );

                    // DATOS PERSONALES
                    establecerValor(
                        "apellidoPatRepresentante",
                        data.apPrimer
                    );

                    establecerValor(
                        "apellidoMatRepresentante",
                        data.apSegundo
                    );

                    establecerValor(
                        "nombresRepresentante",
                        data.prenombres
                    );

                    // UBICACIÓN
                    const partesUbigeo = (data.ubigeo || "").split("/");

                    establecerValor("departamento", partesUbigeo[0]?.trim());
                    establecerValor("provincia", partesUbigeo[1]?.trim());
                    establecerValor("distrito", partesUbigeo[2]?.trim());

                    establecerValor("direccion", data.direccion);

                    const restriccion = document.getElementById("restriccionRepresentante");

                    const valorOriginal = data.restriccion ?? "";
                    const valorRestriccion = String(valorOriginal).trim().toUpperCase();

                    restriccion.textContent = valorRestriccion
                        ? String(valorOriginal).trim()
                        : "Sin información";

                    restriccion.classList.remove("bg-success", "bg-danger");

                    if (
                        valorRestriccion === "" ||
                        valorRestriccion === "NINGUNA" ||
                        valorRestriccion === "NO" ||
                        valorRestriccion === "SIN RESTRICCION" ||
                        valorRestriccion === "SIN RESTRICCIÓN"
                    ) {
                        restriccion.classList.add("bg-success");
                    } else {
                        restriccion.classList.add("bg-danger");
                    }

                    if (
                        valorRestriccion === "" ||
                        valorRestriccion === "NINGUNA" ||
                        valorRestriccion === "NO" ||
                        valorRestriccion === "SIN RESTRICCION" ||
                        valorRestriccion === "SIN RESTRICCIÓN"
                    ) {

                        restriccion.classList.add("bg-success");

                    } else {

                        restriccion.classList.add("bg-danger");

                    }

                    [
                        "dniRepresentante",
                        "apellidoPatRepresentante",
                        "apellidoMatRepresentante",
                        "nombresRepresentante",
                        "departamento",
                        "provincia",
                        "distrito",
                        "direccion"
                    ].forEach(marcarAutocompletado);

                    mostrarToast(
                        "Datos del representante completados mediante RENIEC.",
                        "success"
                    );

                } catch (error) {

                    console.error("Error consultando RENIEC:", error);

                    mostrarToast(
                        error.message || "No se pudieron completar los datos del representante.",
                        "error"
                    );

                }

            }

            // ==========================================
            // REPRESENTANTE SIN DNI: LLENADO MANUAL
            // ==========================================

            else {

                subtitulo.textContent =
                    "Complete manualmente los datos personales del representante";

                // Ocultar restricción porque no se consulta RENIEC
                contenedorRestriccion.hidden = true;

                // Habilitar edición manual
                campoDocumento.readOnly = false;
                campoApellidoPat.readOnly = false;
                campoApellidoMat.readOnly = false;
                campoNombres.readOnly = false;

                // Los cuatro campos son obligatorios
                campoDocumento.required = true;
                campoApellidoPat.required = true;
                campoApellidoMat.required = true;
                campoNombres.required = true;

                
                const datosEstimados = separarNombreRepresentante(
                    representante.rso_nombre
                );

                campoApellidoPat.value = datosEstimados.apellidoPat;
                campoApellidoMat.value = datosEstimados.apellidoMat;
                campoNombres.value = datosEstimados.nombres;

                mostrarToast(
                    `El representante tiene ${descripcionDocumento}. Complete manualmente sus datos personales.`,
                    "warning"
                );

            }

        });




    // =====================================================
    // BOTONES DE CONSULTA
    // =====================================================

    document.getElementById("btnConsultarDni")
        ?.addEventListener("click", consultarDni);

    document.getElementById("btnConsultarRuc")
        ?.addEventListener("click", consultarRuc);

    // =====================================================
    // REGISTRAR PERSONA
    // =====================================================

    form.addEventListener("submit", async function (e) {

        e.preventDefault();

        if (!form.reportValidity()) return;


        const tipo = tipoPersona.value;

        // Validar RUC de persona natural, si fue ingresado
        if (tipo === "1") {

            const rucNatural = document
                .getElementById("rucPersonaNatural")
                .value.trim();

            if (rucNatural !== "" && !/^\d{11}$/.test(rucNatural)) {

                mostrarToast(
                    "El RUC debe contener exactamente 11 dígitos.",
                    "warning"
                );

                return;
            }
        }

        let tipoDocRepresentante = null;

        if (tipo === "2") {

            const indice = representanteLegalSelect.value;

            const representante = representantesLegales[parseInt(indice)];

            if (!representante) {

                mostrarToast("Debe seleccionar un representante legal.", "warning");

                return;
            }

            tipoDocRepresentante =
                obtenerTipoDocumentoRepresentante(representante);

            const documento = document
                .getElementById("dniRepresentante")
                .value.trim();

            const apellidoPat = document
                .getElementById("apellidoPatRepresentante")
                .value.trim();

            const apellidoMat = document
                .getElementById("apellidoMatRepresentante")
                .value.trim();

            const nombres = document
                .getElementById("nombresRepresentante")
                .value.trim();

            if (!tipoDocRepresentante) {

                mostrarToast("No se pudo identificar el tipo de documento del representante.", "warning");

                return;
            }

            if (!documento || documento.length > 15) {

                mostrarToast("Ingrese un número de documento válido.", "warning");

                return;
            }

            if (
                tipoDocRepresentante === 1 &&
                !/^\d{8}$/.test(documento)
            ) {
                mostrarToast("El DNI del representante debe tener 8 dígitos.", "warning");

                return;
            }

            if (!apellidoPat || !apellidoMat || !nombres) {

                mostrarToast("Debe completar los apellidos y nombres del representante legal.", "warning");

                return;
            }
        }


        const dni = document.getElementById("nrodni").value.trim();

        const operador = localStorage.getItem("loginNombre") || "";

        const model = {

            tipo_persona: parseInt(tipo),

            operador: operador.trim(),


            nrodni: tipo === "2"
                ? document.getElementById("dniRepresentante").value.trim()
                : dni,

            apellido_pat: tipo === "2"
                ? document.getElementById("apellidoPatRepresentante").value.trim()
                : document.getElementById("apellido_pat").value.trim(),

            apellido_mat: tipo === "2"
                ? document.getElementById("apellidoMatRepresentante").value.trim()
                : document.getElementById("apellido_mat").value.trim(),

            nombres: tipo === "2"
                ? document.getElementById("nombresRepresentante").value.trim()
                : document.getElementById("nombres").value.trim(),


            nropartida_e: document.getElementById("nropartida_e").value.trim() || null,

            nroAsiento_sunarp: document.getElementById("nroAsiento_sunarp").value.trim() || null,

            nroruc: tipo === "1"
                ? (document.getElementById("rucPersonaNatural").value.trim() || null)
                : (document.getElementById("nroruc").value.trim() || null),

            empresa_denominacion: document.getElementById("empresa_denominacion").value.trim() || null,

            departamento: document.getElementById("departamento").value.trim(),

            provincia: document.getElementById("provincia").value.trim(),

            distrito: document.getElementById("distrito").value.trim(),

            direccion: document.getElementById("direccion").value.trim(),

            telefono: document.getElementById("telefono").value.trim(),

            correo: document.getElementById("correo").value.trim(),

            tipo_doc: tipo === "2"
                ? tipoDocRepresentante
                : Number(tipoDocumento.value)

        };

        try {

            btnRegistrar.disabled = true;

            btnRegistrar.innerHTML = '<span class="spinner-border spinner-border-sm"></span> Registrando...';

            const token = document.querySelector(
                'input[name="__RequestVerificationToken"]'
            )?.value;

            const response = await fetch("/Publicidad/RegistrarPersona", {

                method: "POST",

                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": token || ""
                },

                body: JSON.stringify(model)

            });

            const resultado = await response.json();

            if (!response.ok || !resultado.exito) {

                throw new Error(
                    resultado.mensaje || "No se pudo registrar la persona."
                );

            }

            mostrarToast(
                `${resultado.mensaje} ID de solicitante: ${resultado.idSolicitante}`,
                "success"
            );

            limpiarFormularioPersona();

            bootstrap.Modal.getInstance(
                document.getElementById("modalRegistrarPersona")
            )?.hide();

            // Actualizar tabla de registros
            await cargarRegistros();

        } catch (error) {

            console.error(error);

            mostrarToast(error.message, "error");

        } finally {

            btnRegistrar.disabled = false;

            btnRegistrar.innerHTML = '<i class="bi bi-save"></i> Registrar';

        }

    });

    // =====================================================
    // INICIALIZACIÓN
    // =====================================================
    // Ocultar secciones al iniciar
    datosNaturales.hidden = true;
    datosJuridicos.hidden = true;
    datosUbicacionContacto.hidden = true;
    contenedorTipoDocumento.hidden = true;

    // Cargar catálogos
    cargarTiposPersona();
    cargarTiposDocumento();


    // =====================================================
    // EVENTOS DE BÚSQUEDA
    // =====================================================

    document.getElementById("btnBuscarRegistros")
        ?.addEventListener("click", buscarRegistros);

    document.getElementById("btnLimpiarBusqueda")
        ?.addEventListener("click", limpiarBusqueda);


    // Inicializar tabla
    inicializarOrdenamientoTabla();

    // Consultar registros
    cargarRegistros();

});





function limpiarFormularioPersona() {

    // 1. Obtener formulario y restablecer valores
    const formulario = document.getElementById("formRegistrarPersona");

    if (!formulario) return;

    formulario.reset();

    // 2. Limpiar selector de representantes legales
    const representanteSelect = document.getElementById("representanteLegalSelect");

    if (representanteSelect) {
        representanteSelect.innerHTML =
            '<option value="">Seleccione un representante legal</option>';
    }

    // 3. Limpiar campos dinámicos y datos anteriores
    [
        "desc_docide",
        "rso_nrodoc",
        "dniRepresentante",
        "apellidoPatRepresentante",
        "apellidoMatRepresentante",
        "nombresRepresentante",
        "restriccionRepresentante",
        "nrodni",
        "apellido_pat",
        "apellido_mat",
        "nombres",
        "rucPersonaNatural",
        "restriccion",
        "nroruc",
        "empresa_denominacion",
        "nropartida_e",
        "nroAsiento_sunarp",
        "esActivo",
        "departamento",
        "provincia",
        "distrito",
        "direccion",
        "telefono",
        "correo"
    ].forEach(id => {
        const campo = document.getElementById(id);

        if (campo) {
            campo.value = "";
        }
    });

    // 4. Contraer todas las secciones
    [
        "datosPersonaNatural",
        "datosPersonaJuridica",
        "datosUbicacionContacto",
        "contenedorTipoDocumento",
        "datosPersonalesRepresentante"
    ].forEach(id => {
        const elemento = document.getElementById(id);

        if (elemento) {
            elemento.hidden = true;
        }
    });

    // 5. Restablecer tipo de persona
    const tipoPersona = document.getElementById("tipo_persona");

    if (tipoPersona) {
        tipoPersona.value = "";
    }

    // 6. Restablecer tipo de documento
    const tipoDocumento = document.getElementById("tipo_doc");

    if (tipoDocumento) {
        tipoDocumento.value = "";
    }

    // 7. Limpiar estados de validación de Bootstrap
    formulario.classList.remove("was-validated");

    formulario.querySelectorAll("*").forEach(campo => {
        campo.classList.remove("is-valid", "is-invalid");
        campo.removeAttribute("aria-invalid");
    });

    // 8. Restablecer estilos visuales de los campos
    formulario.querySelectorAll("input, select, textarea").forEach(campo => {

        campo.style.removeProperty("background-color");
        campo.style.removeProperty("background-image");
        campo.style.removeProperty("border-color");
        campo.style.removeProperty("box-shadow");

    });

    // 9. Limpiar mensajes de validación
    formulario.querySelectorAll(".invalid-feedback").forEach(mensaje => {
        mensaje.style.display = "";
    });

    // 10. Limpiar atributos de validación personalizados
    formulario.querySelectorAll("[aria-invalid]").forEach(campo => {
        campo.removeAttribute("aria-invalid");
    });

    // 11. Marcar formulario como recién reiniciado
    formulario.classList.add("formulario-reiniciado");
}

//////////////////////////////////////////////////////////////////////////////////////////////



// =====================================================
// IDENTIFICAR TIPO DE DOCUMENTO DEL REPRESENTANTE
// =====================================================

function obtenerTipoDocumentoRepresentante(representante) {

    const descripcion = (representante.desc_docide || "")
        .toUpperCase()
        .normalize("NFD")
        .replace(/[\u0300-\u036f]/g, "");

    if (/\bDNI\b/.test(descripcion)) return 1;

    if (
        /\bCE\b/.test(descripcion) ||
        descripcion.includes("EXTRANJERIA")
    ) return 2;

    if (descripcion.includes("PASAPORTE")) return 3;

    if (/\bRUC\b/.test(descripcion)) return 4;

    return null;
}

// =====================================================
// DESCRIPCIÓN DEL DOCUMENTO
// =====================================================

function obtenerDescripcionDocumento(tipo) {

    const documentos = {
        1: "DNI",
        2: "CARNET DE EXTRANJERIA",
        3: "PASAPORTE",
        4: "RUC"
    };

    return documentos[tipo] || "DOCUMENTO";
}



function separarNombreRepresentante(nombreCompleto) {
    const partes = (nombreCompleto || "")
        .trim()
        .replace(/\s+/g, " ")
        .split(" ");

    if (partes.length < 3) {
        return {
            apellidoPat: partes[0] || "",
            apellidoMat: "",
            nombres: partes.slice(1).join(" ")
        };
    }

    return {
        apellidoPat: partes[0],
        apellidoMat: partes[1],
        nombres: partes.slice(2).join(" ")
    };
}


