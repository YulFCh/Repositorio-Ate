
document.addEventListener("DOMContentLoaded", function () {

    // =====================================================
    // ELEMENTOS DEL DOM
    // =====================================================



    const contenedorTablaSolicitudes = document.getElementById("contenedorTablaSolicitudes");
    const contenedorDetalleSolicitud = document.getElementById("contenedorDetalleSolicitud");

    const btnVolverListado = document.getElementById("btnVolverListado");
    const btnImprimirDetalle = document.getElementById("btnImprimirDetalle");




    const tbodySolicitudes = document.getElementById("tbodySolicitudes");
    const totalSolicitudes = document.getElementById("totalSolicitudes");

    const buscarNumeroSolicitud = document.getElementById("buscarNumeroSolicitud");
    const buscarNumeroExpediente = document.getElementById("buscarNumeroExpediente");
    const buscarDocumentoSolicitante = document.getElementById("buscarDocumentoSolicitante");
    const buscarNombreSolicitante = document.getElementById("buscarNombreSolicitante");
    const filtroAnioRegistro = document.getElementById("filtroAnioRegistro");
    const filtroEstadoSolicitud = document.getElementById("filtroEstadoSolicitud");
    const btnBuscar = document.getElementById("btnBuscarSolicitudes");
    const btnLimpiar = document.getElementById("btnLimpiarBusquedaSolicitudes");

    // BOTONES DE EXPORTACIÓN
    const btnExportarExcel = document.getElementById(
        "btnExportarExcelSolicitudes"
    );

    const btnExportarPdf = document.getElementById(
        "btnExportarPdfSolicitudes"
    );

    const modalDetalleSolicitud = document.getElementById("modalDetalleSolicitud");

    // Guardar ubicación original del modal
    // Guardar ubicación original del modal
    const padreOriginalModal = modalDetalleSolicitud.parentNode;
    const siguienteElementoModal = modalDetalleSolicitud.nextSibling;

    // Controlar el movimiento del modal durante la impresión
    let impresionEnProceso = false;

    window.addEventListener("beforeprint", function () {

        if (impresionEnProceso) return;

        impresionEnProceso = true;

        document.body.appendChild(modalDetalleSolicitud);

    });

    window.addEventListener("afterprint", function () {

        if (!impresionEnProceso) return;

        impresionEnProceso = false;

        if (siguienteElementoModal &&
            siguienteElementoModal.parentNode === padreOriginalModal) {

            padreOriginalModal.insertBefore(
                modalDetalleSolicitud,
                siguienteElementoModal
            );

        } else {

            padreOriginalModal.appendChild(modalDetalleSolicitud);

        }

    });


    const instanciaModalDetalle = bootstrap.Modal.getOrCreateInstance(
        modalDetalleSolicitud
    );

    // =====================================================
    // VARIABLES
    // =====================================================

    let solicitudesOriginales = [];

    // =====================================================
    // PROTECCIÓN DE TEXTO HTML
    // =====================================================

    function escaparHTML(valor) {

        if (valor === null || valor === undefined) {
            return "";
        }

        return String(valor)
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#039;");
    }

    // =====================================================
    // OBTENER PROPIEDAD
    // Permite trabajar con nombres PascalCase o camelCase
    // =====================================================

    function obtenerPropiedad(objeto, propiedad) {

        if (!objeto) {
            return null;
        }

        const propiedadEncontrada = Object.keys(objeto)
            .find(key => key.toLowerCase() === propiedad.toLowerCase());

        return propiedadEncontrada
            ? objeto[propiedadEncontrada]
            : null;
    }

    // =====================================================
    // FORMATEAR FECHAS
    // =====================================================

    function formatearFecha(fecha) {

        if (!fecha) {
            return "—";
        }

        const textoFecha = String(fecha);

        // Evitar cambios de día por diferencias de zona horaria
        const coincidencia = textoFecha.match(/^(\d{4})-(\d{2})-(\d{2})/);

        if (coincidencia) {
            return `${coincidencia[3]}/${coincidencia[2]}/${coincidencia[1]}`;
        }

        const fechaConvertida = new Date(fecha);

        if (isNaN(fechaConvertida.getTime())) {
            return "—";
        }

        return fechaConvertida.toLocaleDateString("es-PE");
    }


    function formatearFechaHora(fecha) {

        if (!fecha) return "";

        const valor = new Date(fecha);

        if (isNaN(valor.getTime())) return "";

        return valor.toLocaleString("es-PE", {
            day: "2-digit",
            month: "2-digit",
            year: "numeric",
            hour: "2-digit",
            minute: "2-digit",
            second: "2-digit",
            hour12: false
        });
    }



    function cargarAniosRegistro(lista) {

        if (!filtroAnioRegistro) return;

        const anioActual = new Date().getFullYear();

        const anios = [...new Set(
            lista
                .map(solicitud => {

                    const fecha = obtenerPropiedad(
                        solicitud,
                        "fechaRegistroPub"
                    );

                    if (!fecha) return null;

                    const coincidencia = String(fecha).match(/^(\d{4})-/);

                    if (coincidencia) {
                        return Number(coincidencia[1]);
                    }

                    const fechaObj = new Date(fecha);

                    return isNaN(fechaObj.getTime())
                        ? null
                        : fechaObj.getFullYear();
                })
                .filter(anio => anio !== null)
        )].sort((a, b) => b - a);

        filtroAnioRegistro.innerHTML = `
        <option value="">Todos los años</option>
    `;

        anios.forEach(anio => {

            const opcion = document.createElement("option");

            opcion.value = anio;
            opcion.textContent = anio;

            filtroAnioRegistro.appendChild(opcion);
        });

        // Seleccionar automáticamente el año actual
        if (anios.includes(anioActual)) {
            filtroAnioRegistro.value = String(anioActual);
        } else {
            filtroAnioRegistro.value = "";
        }
    }

    // =====================================================
    // FORMATEAR TIPO DE PERSONA
    // =====================================================

    function obtenerTipoPersona(tipoPersona) {

        if (tipoPersona === null || tipoPersona === undefined || tipoPersona === "") {
            return "—";
        }

        const tipo = String(tipoPersona).trim().toLowerCase();

        if (tipo === "1" || tipo === "natural" || tipo === "persona natural") {
            return "Persona natural";
        }

        if (tipo === "2" || tipo === "juridica" ||
            tipo === "jurídica" || tipo === "persona jurídica") {
            return "Persona jurídica";
        }

        return String(tipoPersona);
    }

    // =====================================================
    // NORMALIZAR TEXTO PARA BÚSQUEDA
    // =====================================================

    function normalizarTexto(texto) {

        return String(texto ?? "")
            .toLowerCase()
            .normalize("NFD")
            .replace(/[\u0300-\u036f]/g, "")
            .trim();
    }


    function establecerTexto(id, valor) {
        const elemento = document.getElementById(id);

        if (elemento) {
            elemento.textContent =
                valor !== null && valor !== undefined && String(valor).trim() !== ""
                    ? valor
                    : "—";
        }
    }

    function mostrarDetalleSolicitud(solicitud) {

        // Fecha y hora en que se visualiza la constancia
        const elementoFecha = document.getElementById(
            "detalleFechaImpresion"
        );

        if (elementoFecha) {
            elementoFecha.textContent = new Date().toLocaleString("es-PE");
        }

        // Usuario que visualiza la constancia
        const elementoUsuario = document.getElementById(
            "detalleUsuarioImpresion"
        );

        if (elementoUsuario) {
            elementoUsuario.textContent =
                window.usuarioImpresion || "Usuario no identificado";
        }

        const campo = (nombre) => obtenerPropiedad(solicitud, nombre);

        establecerTexto("detalleNumeroSolicitud", campo("numeroSolicitudPub"));

        establecerTexto(
            "detalleFechaRegistro",
            formatearFechaHora(solicitud.fechaRegistroPub)
        );

        establecerTexto(
            "detalleNumeroExpediente",
            solicitud.numeroExpedientePub
        );

        establecerTexto(
            "detalleFechaExpediente",
            formatearFecha(solicitud.fechaExpedientePub)
        );

        establecerTexto(
            "detalleTipoPersona",
            obtenerTipoPersona(solicitud.tipoPersona)
        );

        establecerTexto(
            "detalleNombreSolicitante",
            solicitud.nombreSolicitante
        );

        establecerTexto("detalleDni", solicitud.dni);
        establecerTexto("detalleRuc", solicitud.ruc);
        establecerTexto("detalleTelefono", solicitud.telefono);
        establecerTexto("detalleCorreo", solicitud.correo);

        establecerTexto(
            "detalleEmpresa",
            solicitud.empresaDenominacion || solicitud.denominacion
        );

        establecerTexto(
            "detalleDireccion",
            solicitud.direccionSolicitante
        );

        establecerTexto(
            "detalleUbicacionFisica",
            solicitud.descripcionUbicacionOtrosPub
                ? `${solicitud.ubicacionFisicaPub} - ${solicitud.descripcionUbicacionOtrosPub}`
                : solicitud.ubicacionFisicaPub
        );

        establecerTexto(
            "detalleTipologia",
            solicitud.descripcionTipologiaOtrosPub
                ? `${solicitud.tipologiaPublicidadPub} - ${solicitud.descripcionTipologiaOtrosPub}`
                : solicitud.tipologiaPublicidadPub
        );

        establecerTexto(
            "detalleClasificacion",
            solicitud.descripcionClasificacionOtrosPub
                ? `${solicitud.clasificacionTecnicaPub} - ${solicitud.descripcionClasificacionOtrosPub}`
                : solicitud.clasificacionTecnicaPub
        );

        establecerTexto(
            "detalleEstructura",
            solicitud.descripcionEstructuraOtrosPub
                ? `${solicitud.estructuraMarcoPub} - ${solicitud.descripcionEstructuraOtrosPub}`
                : solicitud.estructuraMarcoPub
        );

        establecerTexto(
            "detalleMaterial",
            solicitud.descripcionMaterialOtrosPub
                ? `${solicitud.materialPredominantePub} - ${solicitud.descripcionMaterialOtrosPub}`
                : solicitud.materialPredominantePub
        );

        establecerTexto("detalleDireccionGeografica", solicitud.direccionGeograficaPub);
        establecerTexto("detalleCoordenadas", solicitud.coordenadasPub);
        establecerTexto("detalleLeyenda", solicitud.leyendaPub);
        establecerTexto("detalleZonaUrbana", solicitud.zonaUrbanaPub);
        establecerTexto("detalleZonificacion", solicitud.zonificacionPub);

        establecerTexto(
            "detalleMedidaBase",
            solicitud.medidaBasePub != null
                ? `${solicitud.medidaBasePub} m`
                : null
        );

        establecerTexto(
            "detalleMedidaAltura",
            solicitud.medidaAlturaPub != null
                ? `${solicitud.medidaAlturaPub} m`
                : null
        );

        establecerTexto(
            "detalleMedidaArea",
            solicitud.medidaAreaPub != null
                ? `${solicitud.medidaAreaPub} m²`
                : null
        );

        establecerTexto("detalleNumeroCaras", solicitud.numeroCarasPub);

        establecerTexto("detalleTemporalidad", solicitud.tipoTemporalidadPub);

        establecerTexto(
            "detalleFechaInicio",
            formatearFecha(solicitud.fechaInicioTemporalidadPub)
        );

        establecerTexto(
            "detalleFechaFinal",
            formatearFecha(solicitud.fechaFinalTemporalidadPub)
        );

        establecerTexto(
            "detalleHorario",
            solicitud.horarioFuncionamientoPub
        );

        instanciaModalDetalle.show();
    }




    async function consultarDetalleSolicitud(idSolicitudPub) {

        try {

            const respuesta = await fetch(
                `/Publicidad/VerSolicitud/ObtenerSolicitud/${encodeURIComponent(idSolicitudPub)}`,
                {
                    method: "GET",
                    headers: {
                        "Accept": "application/json"
                    },
                    credentials: "same-origin"
                }
            );

            const resultado = await respuesta.json();

            if (!respuesta.ok || resultado.exito === false) {
                throw new Error(
                    resultado.mensaje || "No se pudo consultar el detalle de la solicitud."
                );
            }

            const solicitud = obtenerPropiedad(resultado, "datos");

            if (!solicitud) {
                throw new Error("No se encontraron los datos de la solicitud.");
            }

            Swal.close();

            mostrarDetalleSolicitud(solicitud);

        }
        catch (error) {

            console.error("Error al consultar el detalle:", error);

            Swal.fire({
                icon: "error",
                title: "Error al consultar",
                text: error.message
            });

        }
    }

    // =====================================================
    // CARGAR SOLICITUDES DESDE EL BACKEND
    // =====================================================

    async function cargarSolicitudes() {

        tbodySolicitudes.innerHTML = `
            <tr>
                <td colspan="20" class="text-center py-4">
                    <div class="spinner-border spinner-border-sm text-primary me-2"
                         role="status">
                    </div>
                    Cargando solicitudes...
                </td>
            </tr>
        `;

        try {

            const respuesta = await fetch(
                "/Publicidad/VerSolicitud/ObtenerSolicitudes",
                {
                    method: "GET",
                    headers: {
                        "Accept": "application/json"
                    },
                    credentials: "same-origin"
                }
            );

            const resultado = await respuesta.json();

            if (!respuesta.ok) {

                throw new Error(
                    resultado.mensaje ||
                    "No se pudieron obtener las solicitudes."
                );
            }

            if (resultado.exito === false) {

                throw new Error(
                    resultado.mensaje ||
                    "Ocurrió un error al consultar las solicitudes."
                );
            }

            const datos = obtenerPropiedad(resultado, "datos");

            solicitudesOriginales = Array.isArray(datos)
                ? datos
                : [];

            cargarAniosRegistro(solicitudesOriginales);

            // Mostrar las solicitudes del año actual
            buscarSolicitudes();

        }
        catch (error) {

            console.error("Error al cargar solicitudes:", error);

            tbodySolicitudes.innerHTML = `
                <tr>
                    <td colspan="20" class="text-center text-danger py-4">
                        <i class="bi bi-exclamation-triangle me-2"></i>
                        ${escaparHTML(error.message)}
                    </td>
                </tr>
            `;

            totalSolicitudes.textContent = "Total solicitudes: 0";

            Swal.fire({
                icon: "error",
                title: "Error al cargar solicitudes",
                text: error.message
            });
        }
    }


    // =====================================================
    // ACTUALIZAR LOS DATOS DE UNA SOLICITUD DESDE EL BACKEND
    // =====================================================
    window.actualizarDatosSolicitud = async function (idSolicitudPub) {

        try {

            const respuesta = await fetch(
                "/Publicidad/VerSolicitud/ObtenerSolicitudes",
                {
                    method: "GET",
                    headers: {
                        "Accept": "application/json"
                    },
                    credentials: "same-origin"
                }
            );

            const resultado = await respuesta.json();

            if (!respuesta.ok || resultado.exito === false) {
                throw new Error(
                    resultado.mensaje ||
                    "No se pudieron actualizar los datos de la solicitud."
                );
            }

            const datos = obtenerPropiedad(resultado, "datos");

            if (!Array.isArray(datos)) {
                throw new Error(
                    "La respuesta no contiene una lista válida de solicitudes."
                );
            }

            // Actualizar la lista original con los datos del backend.
            solicitudesOriginales = datos;

            // Verificar que la solicitud actualizada exista.
            const solicitudActualizada = solicitudesOriginales.find(
                item =>
                    String(obtenerPropiedad(item, "idSolicitudPub")) ===
                    String(idSolicitudPub)
            );

            if (!solicitudActualizada) {
                throw new Error(
                    "No se encontró la solicitud actualizada."
                );
            }

            // Volver a dibujar la tabla respetando los filtros actuales.
            buscarSolicitudes();

            return solicitudActualizada;

        } catch (error) {

            console.error(
                "Error al actualizar los datos de la solicitud:",
                error
            );

            throw error;
        }
    };


    const FERIADOS_PERU = new Set([

        // =====================================================
        // FERIADOS NACIONALES 2026
        // =====================================================

        "2026-01-01",
        "2026-04-02",
        "2026-04-03",
        "2026-05-01",
        "2026-06-07",
        "2026-06-29",
        "2026-07-23",
        "2026-07-28",
        "2026-07-29",
        "2026-08-06",
        "2026-08-30",
        "2026-10-08",
        "2026-11-01",
        "2026-12-08",
        "2026-12-09",
        "2026-12-25",

        // =====================================================
        // FERIADOS NACIONALES 2027
        // =====================================================

        "2027-01-01",
        "2027-03-25",
        "2027-03-26",
        "2027-05-01",
        "2027-06-07",
        "2027-06-29",
        "2027-07-23",
        "2027-07-28",
        "2027-07-29",
        "2027-08-06",
        "2027-08-30",
        "2027-10-08",
        "2027-11-01",
        "2027-12-08",
        "2027-12-09",
        "2027-12-25"

    ]);

    // Obtener fecha sin problemas de conversión de zona horaria.
    function obtenerFechaLocal(valor) {

        if (!valor) return null;

        const texto = String(valor).trim();

        // Formato YYYY-MM-DD o fecha ISO.
        const iso = texto.match(/^(\d{4})-(\d{2})-(\d{2})/);

        if (iso) {
            return new Date(
                Number(iso[1]),
                Number(iso[2]) - 1,
                Number(iso[3])
            );
        }

        // Formato DD/MM/YYYY.
        const peruano = texto.match(/^(\d{2})\/(\d{2})\/(\d{4})/);

        if (peruano) {
            return new Date(
                Number(peruano[3]),
                Number(peruano[2]) - 1,
                Number(peruano[1])
            );
        }

        return null;
    }

    // Verificar si una fecha es día hábil.
    function esDiaHabil(fecha) {

        const dia = fecha.getDay();

        if (dia === 0 || dia === 6) {
            return false;
        }

        const clave =
            `${fecha.getFullYear()}-${String(fecha.getMonth() + 1).padStart(2, "0")}-${String(fecha.getDate()).padStart(2, "0")}`;

        return !FERIADOS_PERU.has(clave);
    }

    // Calcular el semáforo de una solicitud.
    function obtenerSemaforoPlazo(fechaRegistro) {

        const fechaInicio = obtenerFechaLocal(fechaRegistro);

        if (!fechaInicio || isNaN(fechaInicio.getTime())) {
            return `
            <span class="badge bg-secondary">
                SIN FECHA
            </span>
        `;
        }

        const fechaActual = new Date();

        const hoy = new Date(
            fechaActual.getFullYear(),
            fechaActual.getMonth(),
            fechaActual.getDate()
        );

        let fechaEvaluada = new Date(
            fechaInicio.getFullYear(),
            fechaInicio.getMonth(),
            fechaInicio.getDate()
        );

        let diasHabiles = 0;

        // El conteo comienza el día siguiente al registro.
        while (diasHabiles < 15) {

            fechaEvaluada.setDate(fechaEvaluada.getDate() + 1);

            if (esDiaHabil(fechaEvaluada)) {
                diasHabiles++;
            }
        }

        const fechaVencimiento = new Date(fechaEvaluada);

        // Si hoy ya pasó la fecha límite, está vencido.
        if (hoy > fechaVencimiento) {

            let diasRetraso = 0;
            const fechaConteo = new Date(fechaVencimiento);

            while (fechaConteo < hoy) {

                fechaConteo.setDate(fechaConteo.getDate() + 1);

                if (fechaConteo <= hoy && esDiaHabil(fechaConteo)) {
                    diasRetraso++;
                }
            }

            return `
            <span class="badge bg-danger">
                <i class="bi bi-exclamation-circle me-1"></i>
                VENCIDO
            </span>
            <div class="small text-danger mt-1">
                ${diasRetraso} día(s) hábil(es) de retraso
            </div>
        `;
        }

        // Calcular días hábiles restantes.
        let diasRestantes = 0;
        const fechaConteo = new Date(hoy);

        while (fechaConteo < fechaVencimiento) {

            fechaConteo.setDate(fechaConteo.getDate() + 1);

            if (
                fechaConteo <= fechaVencimiento &&
                esDiaHabil(fechaConteo)
            ) {
                diasRestantes++;
            }
        }

        if (diasRestantes <= 2) {

            return `
            <span class="badge bg-warning text-dark">
                <i class="bi bi-clock-history me-1"></i>
                POR VENCER
            </span>
            <div class="small text-warning-emphasis mt-1">
                ${diasRestantes} día(s) hábil(es) restante(s)
            </div>
        `;
        }

        return `
        <span class="badge bg-success">
            <i class="bi bi-check-circle me-1"></i>
            EN PLAZO
        </span>
        <div class="small text-success mt-1">
            ${diasRestantes} días hábiles restantes
        </div>
    `;
    }

    // =====================================================
    // MOSTRAR SOLICITUDES EN LA TABLA
    // =====================================================

    function mostrarSolicitudes(lista) {

        tbodySolicitudes.innerHTML = "";

        if (!lista || lista.length === 0) {

            tbodySolicitudes.innerHTML = `
                <tr>
                    <td colspan="20" class="text-center py-4 text-muted">
                        <i class="bi bi-inbox me-2"></i>
                        No se encontraron solicitudes registradas.
                    </td>
                </tr>
            `;

            totalSolicitudes.textContent = "Total solicitudes: 0";

            return;
        }

        const fragmento = document.createDocumentFragment();


        lista.forEach((solicitud, indice) => {

            const idSolicitud = obtenerPropiedad(
                solicitud,
                "idSolicitudPub"
            );

            const numeroSolicitud = obtenerPropiedad(
                solicitud,
                "numeroSolicitudPub"
            );

            const numeroExpediente = obtenerPropiedad(
                solicitud,
                "numeroExpedientePub"
            );

            const fechaExpediente = obtenerPropiedad(
                solicitud,
                "fechaExpedientePub"
            );

            const fechaRegistro = obtenerPropiedad(
                solicitud,
                "fechaRegistroPub"
            );

            const nombreSolicitante = obtenerPropiedad(
                solicitud,
                "nombreSolicitante"
            );

            const tipoPersona = obtenerPropiedad(
                solicitud,
                "tipoPersona"
            );

            const dni = obtenerPropiedad(
                solicitud,
                "dni"
            );

            const ruc = obtenerPropiedad(
                solicitud,
                "ruc"
            );

            const telefono = obtenerPropiedad(
                solicitud,
                "telefono"
            );

            const estadoSolicitud = String(
                obtenerPropiedad(solicitud, "EstadoSolicitudPub") || "REGISTRADA"
            ).trim().toUpperCase();

            const estadoResolucion = String(
                obtenerPropiedad(solicitud, "EstadoResolucionPub") || "PENDIENTE"
            ).trim().toUpperCase();

            const usuarioRegistro = obtenerPropiedad(
                solicitud,
                "UsuarioRegistraPub"
            );

            const numeroInformeEspecialista = obtenerPropiedad(
                solicitud,
                "NumeroInformeEspecialistaPub"
            );

            const fechaInformeEspecialista = obtenerPropiedad(
                solicitud,
                "FechaInformeEspecialistaPub"
            );

            const numeroResolucion = obtenerPropiedad(
                solicitud,
                "NumeroResolucionPub"
            );

            const fechaResolucion = obtenerPropiedad(
                solicitud,
                "FechaResolucionPub"
            );

            const tipoResolucion = obtenerPropiedad(
                solicitud,
                "TipoResolucionPub"
            );

            const numeroAutorizacion = obtenerPropiedad(
                solicitud,
                "NumeroAutorizacionPub"
            );

            const fechaEmisionSistema = formatearFechaHora(
                obtenerPropiedad(
                    solicitud,
                    "fechaEmisionSistemaPub"
                )
            );

            const fila = document.createElement("tr");

            fila.innerHTML = `
    <!-- N.º -->
    <td class="text-center">${indice + 1}</td>

    <!-- ACCIONES -->
    <td class="text-center">
        <div class="contenedor-acciones-solicitud">

            <!-- VER SOLICITUD -->
            <button type="button"
                    class="btn btn-accion-solicitud btn-accion-ver btn-ver-solicitud"
                    data-id="${escaparHTML(idSolicitud)}"
                    title="Ver solicitud"
                    aria-label="Ver solicitud">
                <i class="bi bi-eye"></i>
            </button>

            ${estadoResolucion === "EN PROCESO"
                    ? `
                    <!-- MODIFICAR -->
                    <button type="button"
                            class="btn btn-accion-solicitud btn-accion-modificar btn-atender-resolucion"
                            data-id="${escaparHTML(idSolicitud)}"
                            title="Modificar resolución"
                            aria-label="Modificar resolución">
                        <i class="bi bi-pencil-square"></i>
                    </button>

                    <!-- SUBIR PDF -->
                    <button type="button"
                            class="btn btn-accion-solicitud btn-accion-subir btn-adjuntar-pdf-resolucion"
                            data-id="${escaparHTML(idSolicitud)}"
                            title="Subir resolución"
                            aria-label="Subir resolución">
                        <i class="bi bi-file-earmark-arrow-up"></i>
                    </button>
                `
                    : estadoResolucion === "ATENDIDO"
                        ? `
                        <!-- VER RESOLUCIÓN -->
                        <button type="button"
        class="btn btn-accion-solicitud btn-accion-resolucion btn-ver-resolucion"
        data-id="${escaparHTML(idSolicitud)}"
        data-numero-resolucion="${escaparHTML(numeroResolucion || "")}"
        title="Ver resolución firmada"
        aria-label="Ver resolución firmada">
    <i class="bi bi-file-earmark-pdf"></i>
</button>
                    `
                        : estadoResolucion === "ANULADO"
                            ? `
                            <!-- ANULADA -->
                            <button type="button"
                                    class="btn btn-accion-solicitud btn-accion-anulada"
                                    disabled
                                    title="Resolución anulada"
                                    aria-label="Resolución anulada">
                                <i class="bi bi-ban"></i>
                            </button>
                        `
                            : `
                            <!-- ATENDER -->
                            <button type="button"
                                    class="btn btn-accion-solicitud btn-accion-atender btn-atender-resolucion"
                                    data-id="${escaparHTML(idSolicitud)}"
                                    title="Atender solicitud"
                                    aria-label="Atender solicitud">
                                <i class="bi bi-file-earmark-word-fill"></i>
                            </button>
                        `
                }

            ${estadoSolicitud !== "ANULADO"
                    ? `
                    <!-- ANULAR TRÁMITE -->
                    <button type="button"
                            class="btn btn-accion-solicitud btn-accion-anular btn-anular-tramite"
                            data-id="${escaparHTML(idSolicitud)}"
                            title="Anular trámite"
                            aria-label="Anular trámite">
                        <i class="bi bi-x-circle"></i>
                    </button>
                `
                    : ""
                }

        </div>
    </td>

    <!-- N.º SOLICITUD -->
    <td class="fw-semibold">
        ${escaparHTML(numeroSolicitud || "—")}
    </td>

                <td>
                    ${escaparHTML(numeroExpediente || "—")}
                </td>

                <td class="text-center">
                    ${formatearFecha(fechaExpediente)}
                </td>

                <!-- FECHA REGISTRO -->
<td class="text-center">
    ${formatearFechaHora(fechaRegistro)}
</td>


<!-- ESTADO Y PLAZO DE ATENCIÓN -->
<td class="text-center">

    <!-- ESTADO DE LA RESOLUCIÓN -->
    <span class="badge badge-estado-resolucion ${
                estadoResolucion === "ATENDIDO"
                    ? "bg-success-subtle text-success-emphasis border border-success-subtle"
                    : estadoResolucion === "ANULADO"
                        ? "bg-danger"
                        : estadoResolucion === "PENDIENTE"
                            ? "bg-warning text-dark"
                            : "bg-info text-dark"
                }">
        ${escaparHTML(estadoResolucion)}
    </span>

    ${estadoResolucion !== "ATENDIDO" &&
                    estadoResolucion !== "ANULADO"
                    ? `<div class="mt-2">
                    ${obtenerSemaforoPlazo(fechaRegistro)}
               </div>`
                    : ""
    }

</td>


<!-- SOLICITANTE -->
<td>
    ${escaparHTML(nombreSolicitante || "—")}
</td>

                <td class="text-center">
                    ${escaparHTML(obtenerTipoPersona(tipoPersona))}
                </td>

                <td class="text-center">
                    ${escaparHTML(dni || "—")}
                </td>

                <td class="text-center">
                    ${escaparHTML(ruc || "—")}
                </td>

                <td class="text-center">
                    ${escaparHTML(telefono || "—")}
                </td>


<td class="text-center">
    ${escaparHTML(numeroInformeEspecialista || "—")}
</td>

<td class="text-center">
    ${formatearFecha(fechaInformeEspecialista)}
</td>

<td class="text-center">
    ${escaparHTML(numeroResolucion || "—")}
</td>

<td class="text-center">
    ${formatearFecha(fechaResolucion)}
</td>

<td class="text-center">
    <span class="badge ${
                String(tipoResolucion || "").trim().toUpperCase() === "PROCEDENTE"
                    ? "bg-primary"
                    : String(tipoResolucion || "").trim().toUpperCase() === "IMPROCEDENTE"
                        ? "bg-danger"
                        : "bg-secondary"
                }">
        ${escaparHTML(tipoResolucion || "—")}
    </span>
</td>

<td class="text-center">
    ${escaparHTML(numeroAutorizacion || "—")}
</td>

<td class="text-center">
    ${escaparHTML(fechaEmisionSistema || "—")}
</td>
<td class="text-center">
    ${escaparHTML(usuarioRegistro || "—")}
</td>




            `;

            fragmento.appendChild(fila);

        });

        tbodySolicitudes.appendChild(fragmento);

        totalSolicitudes.textContent =
            `Total solicitudes: ${lista.length}`;


        // =====================================================
        // ACTUALIZAR ESTADO DE RESOLUCIÓN SIN RECARGAR LA PÁGINA
        // =====================================================

        window.actualizarEstadoResolucionSolicitud = function (
            idSolicitudPub,
            nuevoEstado,
            datosActualizados = {}
        ) {

            const idBuscado = String(idSolicitudPub);

            const estado = String(nuevoEstado || "")
                .trim()
                .toUpperCase();

            // =====================================================
            // 1. ACTUALIZAR LOS DATOS EN LA LISTA INTERNA
            // =====================================================

            const solicitud = solicitudesOriginales.find(item =>
                String(obtenerPropiedad(item, "idSolicitudPub")) === idBuscado
            );

            if (solicitud) {

                const actualizarPropiedad = (nombre, valor) => {

                    const propiedad = Object.keys(solicitud).find(
                        key => key.toLowerCase() === nombre.toLowerCase()
                    );

                    if (propiedad) {
                        solicitud[propiedad] = valor;
                    } else {
                        solicitud[nombre] = valor;
                    }
                };

                actualizarPropiedad("EstadoResolucionPub", estado);

                Object.entries(datosActualizados).forEach(([nombre, valor]) => {
                    if (valor !== undefined) {
                        actualizarPropiedad(nombre, valor);
                    }
                });
            }

            // =====================================================
            // 2. BUSCAR LA FILA DE LA SOLICITUD
            // =====================================================

            const fila = Array.from(
                tbodySolicitudes.querySelectorAll("tr")
            ).find(fila => {

                const boton = fila.querySelector(
                    `[data-id="${CSS.escape(idBuscado)}"]`
                );

                return Boolean(boton);
            });

            if (!fila) {
                console.warn(
                    "No se encontró la fila de la solicitud:",
                    idBuscado
                );
                return;
            }



            // =====================================================
            // FUNCIÓN PARA ACTUALIZAR UNA CELDA DE LA TABLA
            // =====================================================

            const actualizarCelda = (indice, valor, tipo = "") => {

                const celda = fila.cells[indice];

                if (!celda || valor === undefined) {
                    return;
                }

                let contenido = valor;

                if (tipo === "fecha") {
                    contenido = formatearFecha(valor);
                }
                else if (tipo === "fechaHora") {
                    contenido = formatearFechaHora(valor);
                }

                celda.textContent =
                    contenido !== null && contenido !== ""
                        ? contenido
                        : "—";
            };


            // =====================================================
            // 3. ACTUALIZAR EL ESTADO
            // =====================================================



            const celdaEstado = fila.cells[6];

            if (celdaEstado) {

                const claseEstado =
                    estado === "ATENDIDO"
                        ? "bg-success-subtle text-success-emphasis border border-success-subtle"
                        : estado === "ANULADO"
                            ? "bg-danger"
                            : estado === "PENDIENTE"
                                ? "bg-warning text-dark"
                                : "bg-info text-dark";

                celdaEstado.innerHTML = `
        <span class="badge badge-estado-resolucion ${claseEstado}">
            ${escaparHTML(estado)}
        </span>

        ${estado !== "ATENDIDO" && estado !== "ANULADO"
                        ? `<div class="mt-2">
                    ${obtenerSemaforoPlazo(
                        obtenerPropiedad(solicitud, "fechaRegistroPub") ||
                        fila.cells[5]?.textContent
                        )}
                   </div>`
                        : ""
                    }
    `;
            }

            // =====================================================
            // 4. ACTUALIZAR LAS CELDAS DE LOS DATOS
            // =====================================================

            // N.º Resolución: índice 14
            actualizarCelda(
                14,
                datosActualizados.NumeroResolucionPub
            );

            // Fecha de resolución: índice 15
            actualizarCelda(
                15,
                datosActualizados.FechaResolucionPub,
                "fecha"
            );

            // Tipo de resolución: índice 16
            if (datosActualizados.TipoResolucionPub !== undefined) {

                const celdaTipoResolucion = fila.cells[16];

                if (celdaTipoResolucion) {

                    const tipo = String(
                        datosActualizados.TipoResolucionPub || ""
                    ).trim().toUpperCase();

                    const etiqueta = document.createElement("span");

                    etiqueta.className = "badge " +
                        (tipo === "PROCEDENTE"
                            ? "bg-primary"
                            : tipo === "IMPROCEDENTE"
                                ? "bg-danger"
                                : "bg-secondary");

                    etiqueta.textContent =
                        datosActualizados.TipoResolucionPub || "—";

                    celdaTipoResolucion.innerHTML = "";
                    celdaTipoResolucion.appendChild(etiqueta);
                }
            }

            // N.º Autorización: índice 17
            actualizarCelda(
                17,
                datosActualizados.NumeroAutorizacionPub
            );

            // Fecha de autorización: índice 18
            actualizarCelda(
                18,
                datosActualizados.FechaEmisionSistemaPub ??
                datosActualizados.fechaEmisionSistemaPub,
                "fechaHora"
            );


            // =====================================================
            // 5. ACTUALIZAR LOS BOTONES SEGÚN EL ESTADO
            // =====================================================

            const contenedor = fila.querySelector(
                ".contenedor-acciones-solicitud"
            );

            if (!contenedor) {
                console.warn(
                    "No se encontró el contenedor de acciones."
                );
                return;
            }

            if (estado === "EN PROCESO") {

                contenedor.innerHTML = `
            <button type="button"
                    class="btn btn-accion-solicitud btn-accion-ver btn-ver-solicitud"
                    data-id="${escaparHTML(idBuscado)}"
                    title="Ver solicitud"
                    aria-label="Ver solicitud">
                <i class="bi bi-eye"></i>
            </button>

            <button type="button"
                    class="btn btn-accion-solicitud btn-accion-modificar btn-atender-resolucion"
                    data-id="${escaparHTML(idBuscado)}"
                    title="Modificar resolución"
                    aria-label="Modificar resolución">
                <i class="bi bi-pencil-square"></i>
            </button>

            <button type="button"
                    class="btn btn-accion-solicitud btn-accion-subir btn-adjuntar-pdf-resolucion"
                    data-id="${escaparHTML(idBuscado)}"
                    title="Subir resolución"
                    aria-label="Subir resolución">
                <i class="bi bi-file-earmark-arrow-up"></i>
            </button>

            <button type="button"
                    class="btn btn-accion-solicitud btn-accion-anular btn-anular-tramite"
                    data-id="${escaparHTML(idBuscado)}"
                    title="Anular trámite"
                    aria-label="Anular trámite">
                <i class="bi bi-x-circle"></i>
            </button>
        `;

            } else if (estado === "ATENDIDO") {

                contenedor.innerHTML = `
            <button type="button"
                    class="btn btn-accion-solicitud btn-accion-ver btn-ver-solicitud"
                    data-id="${escaparHTML(idBuscado)}"
                    title="Ver solicitud"
                    aria-label="Ver solicitud">
                <i class="bi bi-eye"></i>
            </button>

            <button type="button"
        class="btn btn-accion-solicitud btn-accion-resolucion btn-ver-resolucion"
        data-id="${escaparHTML(idBuscado)}"
        data-numero-resolucion="${escaparHTML(
            datosActualizados.NumeroResolucionPub ??
            obtenerPropiedad(solicitud, "NumeroResolucionPub") ??
            ""
        )}"
        title="Ver resolución firmada"
        aria-label="Ver resolución firmada">
    <i class="bi bi-file-earmark-pdf"></i>
</button>

            <button type="button"
                    class="btn btn-accion-solicitud btn-accion-anular btn-anular-tramite"
                    data-id="${escaparHTML(idBuscado)}"
                    title="Anular trámite"
                    aria-label="Anular trámite">
                <i class="bi bi-x-circle"></i>
            </button>
        `;

            } else if (estado === "ANULADO") {

                contenedor.innerHTML = `
            <button type="button"
                    class="btn btn-secondary"
                    disabled
                    title="Resolución anulada">
                <i class="bi bi-x-circle-fill me-1"></i>
                ANULADO
            </button>
        `;
            }
        };



    }


    // =====================================================
    // OBTENER DATOS VISIBLES DE LA TABLA PARA EXPORTAR
    // =====================================================

    function obtenerDatosTablaExportacion() {
        const tabla = document.getElementById("tablaSolicitudes");

        if (!tabla) {
            console.error("No se encontró la tabla de solicitudes.");
            return { encabezados: [], datos: [] };
        }

        const encabezados = Array.from(tabla.querySelectorAll("thead th"))
            .filter((th, indice) => indice !== 1)
            .map(th => th.textContent.trim());

        const filas = Array.from(tabla.querySelectorAll("tbody tr"));

        const datos = filas
            .filter(fila => fila.querySelector(".btn-ver-solicitud"))
            .map(fila =>
                Array.from(fila.querySelectorAll("td"))
                    .filter((celda, indice) => indice !== 1)
                    .map(celda => celda.textContent.trim())
            );

        return { encabezados, datos };
    }

    // =====================================================
    // EXPORTAR SOLICITUDES A EXCEL
    // =====================================================


    function exportarSolicitudesExcel() {

        const { encabezados, datos } = obtenerDatosTablaExportacion();

        if (datos.length === 0) {
            Swal.fire({
                icon: "warning",
                title: "Sin registros",
                text: "No hay solicitudes para exportar."
            });
            return;
        }

        if (typeof XLSX === "undefined") {
            Swal.fire({
                icon: "error",
                title: "Librería no disponible",
                text: "No se pudo cargar la librería para generar Excel."
            });
            return;
        }

        // Crear contenido del Excel
        const contenidoExcel = [
            ["REPORTE DE SOLICITUDES DE PUBLICIDAD EXTERIOR"],
            [`Fecha de exportación: ${new Date().toLocaleString("es-PE")}`],
            [],
            encabezados,
            ...datos
        ];

        const hoja = XLSX.utils.aoa_to_sheet(contenidoExcel);

        // Ajustar ancho de las 16 columnas


        hoja["!cols"] = [
            { wch: 6 },   // N.º
            { wch: 18 },  // N.º solicitud
            { wch: 15 },  // N.º Exp.
            { wch: 13 },  // Fech. Exp.
            { wch: 18 },  // Fecha de registro
            { wch: 16 },  // Estado
            { wch: 30 },  // Solicitante
            { wch: 15 },  // Tip. persona
            { wch: 13 },  // DNI
            { wch: 15 },  // RUC
            { wch: 15 },  // Teléfono
            { wch: 25 },  // N.º Informe
            { wch: 18 },  // Fech. Informe
            { wch: 20 },  // N.º Resol.
            { wch: 18 },  // Fech. Resol.
            { wch: 20 },  // Tipo Resol.
            { wch: 20 },  // N.º Autorización
            { wch: 20 },  // Fech. Autoriza.
            { wch: 20 }   // Operador
        ];



        // Combinar título y fecha sobre las 16 columnas
        hoja["!merges"] = [
            {
                s: { r: 0, c: 0 },
                e: { r: 0, c: 18 }
            },
            {
                s: { r: 1, c: 0 },
                e: { r: 1, c: 18 }
            }
        ];

        const libro = XLSX.utils.book_new();

        XLSX.utils.book_append_sheet(
            libro,
            hoja,
            "Solicitudes"
        );

        const fechaArchivo = new Date()
            .toISOString()
            .slice(0, 10);

        XLSX.writeFile(
            libro,
            `Solicitudes_Publicidad_${fechaArchivo}.xlsx`
        );
    }


    // =====================================================
    // EXPORTAR SOLICITUDES A PDF
    // =====================================================

    function exportarSolicitudesPdf() {

        const { encabezados, datos } = obtenerDatosTablaExportacion();

        if (datos.length === 0) {

            Swal.fire({
                icon: "warning",
                title: "Sin registros",
                text: "No hay solicitudes para exportar."
            });

            return;
        }

        if (
            typeof window.jspdf === "undefined" ||
            typeof window.jspdf.jsPDF !== "function"
        ) {

            Swal.fire({
                icon: "error",
                title: "Librería no disponible",
                text: "No se pudo cargar la librería para generar PDF."
            });

            return;
        }

        const { jsPDF } = window.jspdf;

        const documento = new jsPDF({
            orientation: "landscape",
            unit: "mm",
            format: "a3"
        });

        if (typeof documento.autoTable !== "function") {

            Swal.fire({
                icon: "error",
                title: "Librería no disponible",
                text: "No se pudo cargar el complemento para generar la tabla PDF."
            });

            return;
        }

        // TÍTULO
        documento.setFontSize(15);
        documento.setFont("helvetica", "bold");

        documento.text(
            "REPORTE DE SOLICITUDES DE PUBLICIDAD EXTERIOR",
            14,
            15
        );

        // FECHA
        documento.setFontSize(9);
        documento.setFont("helvetica", "normal");

        documento.text(
            `Fecha de exportación: ${new Date().toLocaleString("es-PE")}`,
            14,
            22
        );

        documento.text(
            `Total de registros: ${datos.length}`,
            14,
            27
        );

        // GENERAR TABLA

        documento.autoTable({

            head: [encabezados],

            body: datos,

            startY: 32,

            theme: "grid",

            tableWidth: "auto",

            styles: {
                font: "helvetica",
                fontSize: 6,
                cellPadding: 1.5,
                overflow: "linebreak",
                valign: "middle",
                halign: "center",
                minCellHeight: 8
            },

            headStyles: {
                fillColor: [33, 37, 41],
                textColor: 255,
                fontStyle: "bold",
                halign: "center",
                valign: "middle",
                fontSize: 6
            },

            bodyStyles: {
                fontSize: 6,
                valign: "middle"
            },



            columnStyles: {
                0: { cellWidth: 9 },   // N.º
                1: { cellWidth: 18 },  // N.º solicitud
                2: { cellWidth: 15 },  // N.º Exp.
                3: { cellWidth: 14 },  // Fech. Exp.
                4: { cellWidth: 19 },  // Fecha de registro
                5: { cellWidth: 15 },  // Estado
                6: { cellWidth: 32 },  // Solicitante
                7: { cellWidth: 16 },  // Tip. persona
                8: { cellWidth: 12 },  // DNI
                9: { cellWidth: 14 },  // RUC
                10: { cellWidth: 14 }, // Teléfono
                11: { cellWidth: 23 }, // N.º Informe
                12: { cellWidth: 18 }, // Fech. Informe
                13: { cellWidth: 19 }, // N.º Resol.
                14: { cellWidth: 17 }, // Fech. Resol.
                15: { cellWidth: 17 }, // Tipo Resol.
                16: { cellWidth: 20 }, // N.º Autorización
                17: { cellWidth: 20 }, // Fech. Autoriza.
                18: { cellWidth: 17 }  // Operador
            },



            margin: {
                left: 8,
                right: 8
            },

            horizontalPageBreak: true,

            horizontalPageBreakRepeat: [0, 1, 5],

            didDrawPage: function () {

                const numeroPagina =
                    documento.internal.getNumberOfPages();

                documento.setFontSize(8);

                documento.text(
                    `Página ${numeroPagina}`,
                    documento.internal.pageSize.getWidth() - 25,
                    documento.internal.pageSize.getHeight() - 8
                );
            }

        });


        const fechaArchivo = new Date()
            .toISOString()
            .slice(0, 10);

        documento.save(
            `Solicitudes_Publicidad_${fechaArchivo}.pdf`
        );
    }

    // =====================================================
    // BUSCAR SOLICITUDES
    // =====================================================



    function buscarSolicitudes() {

        const numeroSolicitud = normalizarTexto(
            buscarNumeroSolicitud.value
        );

        const numeroExpediente = normalizarTexto(
            buscarNumeroExpediente.value
        );

        const documento = normalizarTexto(
            buscarDocumentoSolicitante.value
        );

        const nombre = normalizarTexto(
            buscarNombreSolicitante.value
        );

        const anioSeleccionado = filtroAnioRegistro
            ? filtroAnioRegistro.value
            : "";

        const estadoSeleccionado = filtroEstadoSolicitud
            ? filtroEstadoSolicitud.value
            : "";

        const hayBusquedaPorTexto =
            numeroSolicitud !== "" ||
            numeroExpediente !== "" ||
            documento !== "" ||
            nombre !== "";

        const resultados = solicitudesOriginales.filter(solicitud => {

            const numero = normalizarTexto(
                obtenerPropiedad(solicitud, "numeroSolicitudPub")
            );

            const expediente = normalizarTexto(
                obtenerPropiedad(solicitud, "numeroExpedientePub")
            );

            const dni = normalizarTexto(
                obtenerPropiedad(solicitud, "dni")
            );

            const ruc = normalizarTexto(
                obtenerPropiedad(solicitud, "ruc")
            );

            const solicitante = normalizarTexto(
                obtenerPropiedad(solicitud, "nombreSolicitante")
            );

            // ESTADO PRINCIPAL DE LA SOLICITUD
            const estadoSolicitud = String(
                obtenerPropiedad(solicitud, "EstadoSolicitudPub") || ""
            ).trim().toUpperCase();

            // ESTADO DE LA RESOLUCIÓN
            const estadoResolucion = String(
                obtenerPropiedad(solicitud, "EstadoResolucionPub") || "PENDIENTE"
            ).trim().toUpperCase();

            // FECHA DE REGISTRO
            const fechaRegistro = obtenerPropiedad(
                solicitud,
                "fechaRegistroPub"
            );

            let anioRegistro = "";

            if (fechaRegistro) {

                const coincidencia = String(fechaRegistro).match(/^(\d{4})-/);

                if (coincidencia) {
                    anioRegistro = coincidencia[1];
                } else {
                    const fecha = new Date(fechaRegistro);

                    if (!isNaN(fecha.getTime())) {
                        anioRegistro = String(fecha.getFullYear());
                    }
                }
            }

            // COINCIDENCIA DE LOS CAMPOS DE TEXTO
            const coincideTexto =
                numero.includes(numeroSolicitud) &&
                expediente.includes(numeroExpediente) &&
                (
                    dni.includes(documento) ||
                    ruc.includes(documento)
                ) &&
                solicitante.includes(nombre);

            // COINCIDENCIA DEL AÑO
            const coincideAnio =
                anioSeleccionado === "" ||
                anioRegistro === anioSeleccionado;

            // COINCIDENCIA DEL ESTADO
            let coincideEstado = true;

            // Si NO hay búsqueda por texto, aplicar el filtro de estado
            if (!hayBusquedaPorTexto) {

                if (estadoSeleccionado === "ANULADO") {

                    coincideEstado = estadoSolicitud === "ANULADO";

                } else if (estadoSeleccionado !== "") {

                    coincideEstado =
                        estadoSolicitud !== "ANULADO" &&
                        estadoResolucion === estadoSeleccionado;

                } else {

                    coincideEstado =
                        estadoSolicitud !== "ANULADO" &&
                        ["EN PROCESO", "PENDIENTE", "ATENDIDO"]
                            .includes(estadoResolucion);
                }
            }

            return coincideTexto &&
                (hayBusquedaPorTexto || coincideAnio) &&
                coincideEstado;

        });

        // ACTUALIZAR EL SELECTOR DE AÑO CUANDO SE BUSCA POR TEXTO
        if (hayBusquedaPorTexto && resultados.length > 0) {

            const aniosEncontrados = [...new Set(
                resultados.map(solicitud => {

                    const fecha = obtenerPropiedad(
                        solicitud,
                        "fechaRegistroPub"
                    );

                    if (!fecha) return null;

                    const coincidencia = String(fecha).match(/^(\d{4})-/);

                    if (coincidencia) {
                        return coincidencia[1];
                    }

                    const fechaObj = new Date(fecha);

                    return isNaN(fechaObj.getTime())
                        ? null
                        : String(fechaObj.getFullYear());

                }).filter(anio => anio !== null)
            )];

            if (aniosEncontrados.length === 1) {
                filtroAnioRegistro.value = aniosEncontrados[0];
            } else if (aniosEncontrados.length > 1) {
                filtroAnioRegistro.value = "";
            }
        }

        // ACTUALIZAR EL SELECTOR DE ESTADO CUANDO SE BUSCA POR TEXTO
        if (hayBusquedaPorTexto && resultados.length > 0) {

            if (resultados.length === 1) {

                const solicitudEncontrada = resultados[0];

                const estadoSolicitud = String(
                    obtenerPropiedad(
                        solicitudEncontrada,
                        "EstadoSolicitudPub"
                    ) || ""
                ).trim().toUpperCase();

                const estadoResolucion = String(
                    obtenerPropiedad(
                        solicitudEncontrada,
                        "EstadoResolucionPub"
                    ) || "PENDIENTE"
                ).trim().toUpperCase();

                filtroEstadoSolicitud.value =
                    estadoSolicitud === "ANULADO"
                        ? "ANULADO"
                        : estadoResolucion;

            } else {

                filtroEstadoSolicitud.value = "";

            }
        }

        mostrarSolicitudes(resultados);
    }



    // =====================================================
    // LIMPIAR FILTROS
    // =====================================================

    function limpiarBusqueda() {

        // Limpiar campos de búsqueda
        buscarNumeroSolicitud.value = "";
        buscarNumeroExpediente.value = "";
        buscarDocumentoSolicitante.value = "";
        buscarNombreSolicitante.value = "";

        // Restablecer filtro de año
        if (filtroAnioRegistro) {
            filtroAnioRegistro.value = "";
        }

        // Restablecer filtro de estado
        if (filtroEstadoSolicitud) {
            filtroEstadoSolicitud.value = "";
        }

        // Mostrar nuevamente los registros
        mostrarSolicitudes(solicitudesOriginales);
    }

    // =====================================================
    // EVENTOS
    // =====================================================


    // =====================================================
    // EVENTO: EXPORTAR A EXCEL
    // =====================================================

    btnExportarExcel.addEventListener("click", function () {

        exportarSolicitudesExcel();

    });

    // =====================================================
    // EVENTO: EXPORTAR A PDF
    // =====================================================

    btnExportarPdf.addEventListener("click", function () {

        exportarSolicitudesPdf();

    });


    btnBuscar.addEventListener("click", buscarSolicitudes);

    btnLimpiar.addEventListener("click", limpiarBusqueda);

    // =====================================================
    // EVENTO: FILTRAR POR AÑO DE REGISTRO
    // =====================================================

    // =====================================================
    // EVENTO: FILTRAR POR AÑO DE REGISTRO
    // =====================================================

    if (filtroAnioRegistro) {

        filtroAnioRegistro.addEventListener("change", function () {

            // Limpiar los campos de búsqueda de texto
            buscarNumeroSolicitud.value = "";
            buscarNumeroExpediente.value = "";
            buscarDocumentoSolicitante.value = "";
            buscarNombreSolicitante.value = "";

            // Ejecutar el filtrado únicamente por año
            buscarSolicitudes();

        });

    }

    // =====================================================
    // EVENTO: FILTRAR POR ESTADO
    // =====================================================

    if (filtroEstadoSolicitud) {

        filtroEstadoSolicitud.addEventListener("change", function () {

            // Limpiar los campos de búsqueda de texto
            buscarNumeroSolicitud.value = "";
            buscarNumeroExpediente.value = "";
            buscarDocumentoSolicitante.value = "";
            buscarNombreSolicitante.value = "";

            // Aplicar los filtros de año y estado
            buscarSolicitudes();

        });

    }

    // Buscar al presionar ENTER
    [
        buscarNumeroSolicitud,
        buscarNumeroExpediente,
        buscarDocumentoSolicitante,
        buscarNombreSolicitante
    ].forEach(input => {

        input.addEventListener("keydown", function (event) {

            if (event.key === "Enter") {
                event.preventDefault();
                buscarSolicitudes();
            }

        });

    });

    // =====================================================
    // INICIAR
    // =====================================================



    // EVENTO: ABRIR DETALLE DE UNA SOLICITUD
    tbodySolicitudes.addEventListener("click", function (event) {

        const boton = event.target.closest(".btn-ver-solicitud");

        if (!boton) return;

        const idSolicitudPub = boton.dataset.id;
        const solicitudSeleccionada = solicitudesOriginales.find(
            solicitud =>
                String(obtenerPropiedad(solicitud, "idSolicitudPub")) ===
                String(idSolicitudPub)
        );

        const numeroSolicitudPub = obtenerPropiedad(
            solicitudSeleccionada,
            "numeroSolicitudPub"
        );

        if (!idSolicitudPub) {
            Swal.fire({
                icon: "warning",
                title: "Solicitud no válida",
                text: "No se pudo identificar la solicitud seleccionada."
            });
            return;
        }

        consultarDetalleSolicitud(idSolicitudPub);

    });

    // =====================================================
    // EVENTO: SUBIR RESOLUCIÓN OFICIAL
    // =====================================================

    tbodySolicitudes.addEventListener("click", function (event) {

        const boton = event.target.closest(".btn-adjuntar-pdf-resolucion");

        if (!boton) return;

        const idSolicitudPub = boton.dataset.id;

        if (typeof window.seleccionarYAdjuntarPdf === "function") {

            window.seleccionarYAdjuntarPdf(idSolicitudPub);

        } else {

            Swal.fire({
                icon: "error",
                title: "Función no disponible",
                text: "No se encontró la función para subir la resolución."
            });
        }

    });


    // =====================================================
    // EVENTO: ANULAR TRÁMITE
    // =====================================================


    // =====================================================
    // EVENTO: ANULAR TRÁMITE
    // =====================================================

    tbodySolicitudes.addEventListener("click", async function (event) {

        const boton = event.target.closest(".btn-anular-tramite");

        if (!boton) return;

        const idSolicitudPub = boton.dataset.id;

        if (!idSolicitudPub) {
            Swal.fire({
                icon: "warning",
                title: "Solicitud no válida",
                text: "No se pudo identificar la solicitud seleccionada."
            });
            return;
        }

        // 1. CONFIRMAR ANULACIÓN

        const confirmacion = await Swal.fire({
            title: "¿ANULAR TRÁMITE?",

            customClass: {
                popup: "swal-resolucion-moderna"
            },

            html: `
        <div class="text-start">
            <div class="aviso-anulacion">
                <i class="bi bi-exclamation-triangle-fill"></i>
                <div>
                    <strong>ATENCIÓN</strong>
                    <p>
                        ¿Estás seguro de que deseas anular esta solicitud?
                        Esta acción no debe realizarse por error.
                    </p>
                </div>
            </div>

            <div class="mt-3">
                <label for="motivoAnulacionPub"
                       class="form-label fw-semibold">
                    MOTIVO DE ANULACIÓN
                </label>

                <textarea id="motivoAnulacionPub"
                          class="form-control"
                          rows="4"
                          maxlength="500"
                          placeholder="Ingrese el motivo de la anulación..."
                          required></textarea>
            </div>
        </div>
    `,

            showCancelButton: true,

            confirmButtonText: "SÍ, ANULAR",
            cancelButtonText: "CANCELAR",

            confirmButtonColor: "#dc3545",
            cancelButtonColor: "#6c757d",

            reverseButtons: true,

            buttonsStyling: false,

            customClass: {
                popup: "swal-resolucion-moderna",
                confirmButton: "btn-swal-anular",
                cancelButton: "btn-swal-cancelar"
            },

            preConfirm: () => {

                const motivo = document.getElementById(
                    "motivoAnulacionPub"
                ).value.trim();

                if (!motivo) {
                    Swal.showValidationMessage(
                        "Debe ingresar el motivo de la anulación."
                    );
                    return false;
                }

                if (motivo.length > 500) {
                    Swal.showValidationMessage(
                        "El motivo no puede superar los 500 caracteres."
                    );
                    return false;
                }

                return motivo;
            }
        });


        if (!confirmacion.isConfirmed) return;

        // 2. OBTENER TOKEN ANTIFORGERY
        const token =
            document.querySelector('input[name="__RequestVerificationToken"]')?.value ||
            document.querySelector('meta[name="__RequestVerificationToken"]')?.content;

        if (!token) {
            Swal.fire({
                icon: "error",
                title: "Error de seguridad",
                text: "No se encontró el token de seguridad para realizar la operación."
            });
            return;
        }

        // 3. EVITAR DOBLE ENVÍO
        boton.disabled = true;

        try {

            Swal.fire({
                title: "Anulando trámite...",
                text: "Por favor, espera mientras se procesa la solicitud.",
                allowOutsideClick: false,
                allowEscapeKey: false,
                didOpen: () => {
                    Swal.showLoading();
                }
            });

            // 4. ENVIAR SOLICITUD AL CONTROLADOR SISFRONT
            const respuesta = await fetch(
                `/Publicidad/VerSolicitud/AnularSolicitud/${encodeURIComponent(idSolicitudPub)}`,
                {
                    method: "PUT",
                    headers: {
                        "Accept": "application/json",
                        "Content-Type": "application/json",
                        "RequestVerificationToken": token
                    },
                    body: JSON.stringify({
                        MotivoAnulacionPub: confirmacion.value
                    }),
                    credentials: "same-origin"
                }
            );

            const resultado = await respuesta.json();

            if (!respuesta.ok || resultado.exito === false) {
                throw new Error(
                    resultado.mensaje ||
                    "No se pudo anular la solicitud."
                );
            }

            // 5. ACTUALIZAR LA LISTA INTERNA
            solicitudesOriginales = solicitudesOriginales.filter(solicitud => {
                const id = obtenerPropiedad(solicitud, "IdSolicitudPub");

                return Number(id) !== Number(idSolicitudPub);
            });

            // 6. OCULTAR INMEDIATAMENTE LA FILA
            const fila = boton.closest("tr");

            if (fila) {
                fila.remove();
            } else {
                console.warn(
                    "No se encontró la fila correspondiente a la solicitud:",
                    idSolicitudPub
                );
            }

            // 7. ACTUALIZAR LA NUMERACIÓN DE LAS FILAS
            const filasVisibles = tbodySolicitudes.querySelectorAll("tr");

            filasVisibles.forEach((filaVisible, indice) => {
                const primeraCelda = filaVisible.querySelector("td");

                if (primeraCelda) {
                    primeraCelda.textContent = indice + 1;
                }
            });

            // 8. ACTUALIZAR EL CONTADOR
            const cantidadVisible = tbodySolicitudes.querySelectorAll(
                ".btn-ver-solicitud"
            ).length;

            totalSolicitudes.textContent =
                `Total solicitudes: ${cantidadVisible}`;

            // 9. MOSTRAR MENSAJE SI YA NO QUEDAN SOLICITUDES
            if (cantidadVisible === 0) {

                tbodySolicitudes.innerHTML = `
                    <tr>
                        <td colspan="20" class="text-center py-4 text-muted">
                            <i class="bi bi-inbox me-2"></i>
                            No se encontraron solicitudes registradas.
                        </td>
                    </tr>
                `;

            }

            // 10. CONFIRMAR OPERACIÓN
            mostrarToast(
                "success",
                resultado.mensaje || "La solicitud se anuló correctamente."
            );

        }
        catch (error) {

            console.error("Error al anular el trámite:", error);

            Swal.fire({
                icon: "error",
                title: "NO SE PUDO ANULAR",
                text: error.message ||
                    "Ocurrió un error al intentar anular la solicitud.",
                confirmButtonText: "ACEPTAR"
            });

            // Habilitar nuevamente el botón si ocurrió un error
            boton.disabled = false;

        }

    });



    // =====================================================
    // EVENTO: ATENDER SOLICITUD
    // =====================================================

    // =====================================================
    // EVENTO: ATENDER SOLICITUD
    // =====================================================

    tbodySolicitudes.addEventListener("click", function (event) {

        const boton = event.target.closest(".btn-atender-resolucion");

        if (!boton) return;

        const idSolicitudPub = boton.dataset.id;

        if (!idSolicitudPub) {
            Swal.fire({
                icon: "warning",
                title: "Solicitud no válida",
                text: "No se pudo identificar la solicitud seleccionada."
            });
            return;
        }

        // Obtener la solicitud seleccionada desde la lista original
        const solicitudSeleccionada = solicitudesOriginales.find(
            solicitud =>
                String(obtenerPropiedad(solicitud, "idSolicitudPub")) ===
                String(idSolicitudPub)
        );

        // Obtener el número de solicitud
        const numeroSolicitudPub = obtenerPropiedad(
            solicitudSeleccionada,
            "numeroSolicitudPub"
        );

        if (!numeroSolicitudPub) {
            Swal.fire({
                icon: "warning",
                title: "Número de solicitud no disponible",
                text: "No se pudo obtener el número de la solicitud seleccionada."
            });
            return;
        }

        // Delegar el proceso al JavaScript de resoluciones
        if (typeof window.abrirAtencionResolucion === "function") {

            window.abrirAtencionResolucion(
                idSolicitudPub,
                numeroSolicitudPub
            );

        } else {

            console.error(
                "No se encontró la función abrirAtencionResolucion."
            );

            Swal.fire({
                icon: "error",
                title: "Error",
                text: "No se pudo cargar el módulo de atención de resoluciones."
            });

        }

    });

    // =====================================================
    // VISUALIZAR PDF DE LA RESOLUCIÓN
    // =====================================================

    tbodySolicitudes.addEventListener("click", function (event) {

        const boton = event.target.closest(".btn-ver-resolucion");

        if (!boton) return;

        const idSolicitudPub = boton.dataset.id;

        if (typeof window.verPdfResolucion === "function") {

            window.verPdfResolucion(
                idSolicitudPub,
                boton.dataset.numeroResolucion
            );

        } else {

            Swal.fire({
                icon: "error",
                title: "Función no disponible",
                text: "No se encontró la función para visualizar el PDF."
            });
        }

    });


    // EVENTO: VOLVER AL LISTADO
    btnVolverListado.addEventListener("click", function () {
        instanciaModalDetalle.hide();
    });


    // EVENTO: IMPRIMIR CONSTANCIA

    // =====================================================
    // EVENTO: EXPORTAR CONSTANCIA PDF
    // =====================================================


    // =====================================================
    btnImprimirDetalle.addEventListener("click", function () {

        const elementoFecha = document.getElementById(
            "detalleFechaImpresion"
        );

        const elementoUsuario = document.getElementById(
            "detalleUsuarioImpresion"
        );

        if (elementoFecha) {
            elementoFecha.textContent = new Date().toLocaleString("es-PE");
        }

        if (elementoUsuario) {
            elementoUsuario.textContent =
                window.usuarioImpresion || "Usuario no identificado";
        }

        window.print();

    });
    





    cargarSolicitudes();


    // =====================================================
    // NOTIFICACIONES TOAST
    // =====================================================

    function mostrarToast(icono, mensaje) {

        Swal.fire({
            toast: true,
            position: "top",
            icon: icono,
            title: mensaje,
            showConfirmButton: false,
            timer: 3000,
            timerProgressBar: true,
            background: "#ffffff",
            color: "#333333"
        });

    }

});
