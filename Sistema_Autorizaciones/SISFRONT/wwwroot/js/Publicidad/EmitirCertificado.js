
document.addEventListener("DOMContentLoaded", function () {

    // =====================================================
    // ELEMENTOS DEL DOM
    // =====================================================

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

    const btnExportarExcel = document.getElementById("btnExportarExcelSolicitudes");
    const btnExportarPdf = document.getElementById("btnExportarPdfSolicitudes");


    // =====================================================
    // MODAL VISUALIZACIÓN DE PLANTILLA
    // =====================================================

    const modalPlantillaCertificado = document.getElementById(
        "modalPlantillaCertificado"
    );

    const visorPlantillaCertificado = document.getElementById(
        "visorPlantillaCertificado"
    );

    const cargandoPlantillaCertificado = document.getElementById(
        "cargandoPlantillaCertificado"
    );

    const btnDescargarPlantillaCertificado = document.getElementById(
        "btnDescargarPlantillaCertificado"
    );

    const btnImprimirPlantillaCertificado = document.getElementById(
        "btnImprimirPlantillaCertificado"
    );

    let urlPdfPlantillaCertificado = null;
    let nombreArchivoPlantillaCertificado = "";

    // =====================================================
    // MODAL VISUALIZACIÓN DE DOCUMENTOS EMITIDOS
    // =====================================================

    const modalDocumentoCertificado = document.getElementById(
        "modalDocumentoCertificado"
    );

    const visorDocumentoCertificado = document.getElementById(
        "visorDocumentoCertificado"
    );

    const cargandoDocumentoCertificado = document.getElementById(
        "cargandoDocumentoCertificado"
    );

    const btnDescargarDocumentoCertificado = document.getElementById(
        "btnDescargarDocumentoCertificado"
    );

    const btnImprimirDocumentoCertificado = document.getElementById(
        "btnImprimirDocumentoCertificado"
    );

    const tituloModalDocumentoCertificado = document.getElementById(
        "tituloModalDocumentoCertificado"
    );

    const iconoModalDocumentoCertificado = document.getElementById(
        "iconoModalDocumentoCertificado"
    );

    let urlDocumentoCertificado = null;
    let nombreArchivoDocumentoCertificado = "";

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
    // Permite PascalCase o camelCase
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

    // =====================================================
    // FORMATEAR FECHA Y HORA
    // =====================================================

    function formatearFechaHora(fecha) {

        if (!fecha) {
            return "—";
        }

        const fechaConvertida = new Date(fecha);

        if (isNaN(fechaConvertida.getTime())) {
            return "—";
        }

        return fechaConvertida.toLocaleString("es-PE");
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

        if (
            tipo === "2" ||
            tipo === "juridica" ||
            tipo === "jurídica" ||
            tipo === "persona jurídica"
        ) {
            return "Persona jurídica";
        }

        return String(tipoPersona);
    }

    // =====================================================
    // MOSTRAR ESTADO DE AUTORIZACIÓN
    // =====================================================

    function obtenerEstadoTemporalidad(solicitud) {

        const estado = String(
            obtenerPropiedad(solicitud, "EstadoTemporalidadPub") || "SIN FECHAS"
        ).trim().toUpperCase();

        let clase = "bg-secondary";

        if (estado === "VIGENTE") {
            clase = "bg-success";
        }
        else if (estado === "VENCIDO") {
            clase = "bg-danger";
        }

        return `
        <span class="badge ${clase}">
            ${escaparHTML(estado)}
        </span>
    `;
    }

    // =====================================================
    // MOSTRAR TIPO DE TEMPORALIDAD
    // =====================================================

    function obtenerTipoTemporalidad(solicitud) {

        const tipo = String(
            obtenerPropiedad(solicitud, "TipoTemporalidadPub") || "—"
        ).trim().toUpperCase();

        let clase = "bg-secondary";

        if (tipo === "INDEFINIDO") {
            clase = "bg-primary";
        }
        else if (tipo === "TEMPORAL") {
            clase = "bg-info text-dark";
        }

        return `
        <span class="badge ${clase}">
            ${escaparHTML(tipo)}
        </span>
    `;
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

    // =====================================================
    // CARGAR AÑOS DE REGISTRO
    // =====================================================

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

        if (anios.includes(anioActual)) {
            filtroAnioRegistro.value = String(anioActual);
        } else {
            filtroAnioRegistro.value = "";
        }
    }

    // =====================================================
    // CARGAR SOLICITUDES DESDE EL BACKEND
    // =====================================================

    async function cargarSolicitudes() {

        tbodySolicitudes.innerHTML = `
            <tr>
                <td colspan="18" class="text-center py-4">
                    <div class="spinner-border spinner-border-sm text-primary me-2"
                         role="status">
                    </div>
                    Cargando solicitudes atendidas...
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

            // =====================================================
            // FILTRAR ÚNICAMENTE SOLICITUDES ATENDIDAS
            // =====================================================

            solicitudesOriginales = Array.isArray(datos)
                ? datos.filter(solicitud => {

                    const estado = String(
                        obtenerPropiedad(solicitud, "EstadoResolucionPub") || ""
                    ).trim().toUpperCase();

                    const tipoResolucion = String(
                        obtenerPropiedad(solicitud, "TipoResolucionPub") || ""
                    ).trim().toUpperCase();

                    return estado === "ATENDIDO" &&
                        tipoResolucion !== "IMPROCEDENTE";

                })
                : [];

            cargarAniosRegistro(solicitudesOriginales);

            buscarSolicitudes();

        }
        catch (error) {

            console.error("Error al cargar solicitudes:", error);

            tbodySolicitudes.innerHTML = `
                <tr>
                    <td colspan="18" class="text-center text-danger py-4">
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
    // MOSTRAR SOLICITUDES EN LA TABLA
    // =====================================================


    // =====================================================
    // MOSTRAR SOLICITUDES EN LA TABLA
    // =====================================================

    function mostrarSolicitudes(lista) {

        tbodySolicitudes.innerHTML = "";

        if (!lista || lista.length === 0) {

            tbodySolicitudes.innerHTML = `
            <tr>
                <td colspan="18" class="text-center py-4 text-muted">
                    <i class="bi bi-inbox me-2"></i>
                    No se encontraron solicitudes atendidas.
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

            const estadoCertificado = String(
                obtenerPropiedad(solicitud, "EstadoCertificadoPub") || "PENDIENTE"
            ).trim().toUpperCase();

            const certificadoEmitido = estadoCertificado === "EMITIDO";
            const certificadoAnulado = estadoCertificado === "ANULADO";

            let claseEstadoCertificado = "bg-warning text-dark";

            if (certificadoEmitido) {
                claseEstadoCertificado = "bg-success";
            }
            else if (certificadoAnulado) {
                claseEstadoCertificado = "bg-danger";
            }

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

            const numeroResolucion = obtenerPropiedad(
                solicitud,
                "NumeroResolucionPub"
            );

            const fechaResolucion = obtenerPropiedad(
                solicitud,
                "FechaResolucionPub"
            );

            const numeroAutorizacion = obtenerPropiedad(
                solicitud,
                "NumeroAutorizacionPub"
            );

            const fechaEmisionSistema = obtenerPropiedad(
                solicitud,
                "FechaEmisionSistemaPub"
            );

            const usuarioRegistro = obtenerPropiedad(
                solicitud,
                "UsuarioRegistraPub"
            );

            const fila = document.createElement("tr");

            fila.innerHTML = `

            <!-- N.º -->
            <td class="text-center">
                ${indice + 1}
            </td>

            <!-- ACCIONES -->
            <td class="text-center">
                <div class="contenedor-acciones-solicitud">

                    <!-- VER PLANTILLA -->
                    <button type="button"
                            class="btn btn-accion-solicitud btn-plantilla btn-ver-plantilla-certificado"
                            data-id="${escaparHTML(idSolicitud)}"
                            title="Ver plantilla del certificado">
                        <i class="bi bi-file-earmark-check"></i>
                    </button>

                   ${certificadoEmitido || certificadoAnulado ? `

    <!-- VER DOCUMENTOS -->
    <button type="button"
            class="btn btn-accion-solicitud btn-documentos btn-ver-documentos-certificado ${certificadoAnulado ? 'estado-anulado' : 'estado-emitido'}"
            data-id="${escaparHTML(idSolicitud)}"
            title="Ver certificado firmado y recibo de pago">
        <i class="bi bi-folder2-open"></i>
    </button>

    ${certificadoEmitido ? `
        <!-- ANULAR CERTIFICADO -->
        <button type="button"
                class="btn btn-accion-solicitud btn-anular btn-anular-certificado"
                data-id="${escaparHTML(idSolicitud)}"
                title="Anular certificado">
            <i class="bi bi-x-circle"></i>
        </button>
    ` : ''}

` : `

    <!-- EMITIR CERTIFICADO -->
    <button type="button"
            class="btn btn-accion-solicitud btn-emitir btn-emitir-certificado"
            data-id="${escaparHTML(idSolicitud)}"
            title="Emitir certificado">
        <i class="bi bi-file-earmark-medical"></i>
    </button>

`}

                </div>
            </td>

            <!-- N.º SOLICITUD -->
            <td class="fw-semibold">
                ${escaparHTML(numeroSolicitud || "—")}
            </td>

            <!-- N.º EXPEDIENTE -->
            <td>
                ${escaparHTML(numeroExpediente || "—")}
            </td>

            <!-- FECHA EXPEDIENTE -->
            <td class="text-center">
                ${formatearFecha(fechaExpediente)}
            </td>

            <!-- FECHA REGISTRO -->
            <td class="text-center">
                ${escaparHTML(formatearFechaHora(fechaRegistro))}
            </td>

            <!-- SOLICITANTE -->
            <td>
                ${escaparHTML(nombreSolicitante || "—")}
            </td>

            <!-- TIPO PERSONA -->
            <td class="text-center">
                ${escaparHTML(obtenerTipoPersona(tipoPersona))}
            </td>

            <!-- DNI -->
            <td class="text-center">
                ${escaparHTML(dni || "—")}
            </td>

            <!-- RUC -->
            <td class="text-center">
                ${escaparHTML(ruc || "—")}
            </td>

            <!-- TIPO TEMPORALIDAD -->
            <td class="text-center">
                ${obtenerTipoTemporalidad(solicitud)}
            </td>

            <!-- ESTADO AUTORIZACIÓN -->
            <td class="text-center">
                ${obtenerEstadoTemporalidad(solicitud)}
            </td>

            <!-- ESTADO CERTIFICADO -->
            <td class="text-center">
                <span class="badge ${claseEstadoCertificado}">
                    ${escaparHTML(estadoCertificado)}
                </span>
            </td>

            <!-- N.º RESOLUCIÓN -->
            <td class="text-center">
                ${escaparHTML(numeroResolucion || "—")}
            </td>

            <!-- FECHA RESOLUCIÓN -->
            <td class="text-center">
                ${formatearFecha(fechaResolucion)}
            </td>

            <!-- N.º AUTORIZACIÓN -->
            <td class="text-center">
                ${escaparHTML(numeroAutorizacion || "—")}
            </td>

            <!-- FECHA EMISIÓN -->
            <td class="text-center">
                ${escaparHTML(formatearFechaHora(fechaEmisionSistema))}
            </td>

            <!-- OPERADOR -->
            <td class="text-center">
                ${escaparHTML(usuarioRegistro || "—")}
            </td>

        `;

            fragmento.appendChild(fila);
        });

        tbodySolicitudes.appendChild(fragmento);

        totalSolicitudes.textContent =
            `Total solicitudes: ${lista.length}`;
    }




    // =====================================================
    // VER PLANTILLA DEL CERTIFICADO
    // =====================================================


    // =====================================================
    // VER PLANTILLA DEL CERTIFICADO EN MODAL
    // =====================================================

    async function verPlantillaCertificado(
        idSolicitud,
        numeroAutorizacion
    ) {

        try {

            // =====================================================
            // PREPARAR MODAL
            // =====================================================

            const modal = bootstrap.Modal.getOrCreateInstance(
                modalPlantillaCertificado
            );

            visorPlantillaCertificado.style.display = "none";

            visorPlantillaCertificado.src = "about:blank";

            cargandoPlantillaCertificado.style.display = "block";

            btnDescargarPlantillaCertificado.disabled = true;
            btnImprimirPlantillaCertificado.disabled = true;

            // =====================================================
            // NOMBRE DEL ARCHIVO
            // =====================================================

            const numeroAutorizacionArchivo =
                String(numeroAutorizacion || "SIN-NUMERO")
                    .trim()
                    .replace(/[\\/:*?"<>|]/g, "-");

            nombreArchivoPlantillaCertificado =
                `Certificado de autorización de anuncio publicitario N°. ${numeroAutorizacionArchivo}.pdf`;

            // =====================================================
            // MOSTRAR MODAL
            // =====================================================

            modal.show();

            // =====================================================
            // GENERAR PDF DESDE EL BACKEND
            // =====================================================

            const respuesta = await fetch(
                `/Publicidad/EmiteCertificado/GenerarCertificado/${encodeURIComponent(idSolicitud)}`,
                {
                    method: "GET",
                    headers: {
                        "Accept": "application/pdf"
                    },
                    credentials: "same-origin"
                }
            );

            if (!respuesta.ok) {

                let mensaje = "No se pudo generar el certificado.";

                try {
                    const error = await respuesta.json();
                    mensaje = error.mensaje || mensaje;
                }
                catch {
                    // Se conserva el mensaje predeterminado.
                }

                throw new Error(mensaje);
            }

            // =====================================================
            // OBTENER PDF
            // =====================================================

            const archivoPdf = await respuesta.blob();

            if (archivoPdf.size === 0) {
                throw new Error("El archivo PDF generado está vacío.");
            }

            // =====================================================
            // CREAR URL TEMPORAL
            // =====================================================

            if (urlPdfPlantillaCertificado) {
                URL.revokeObjectURL(urlPdfPlantillaCertificado);
            }

            urlPdfPlantillaCertificado = URL.createObjectURL(
                archivoPdf
            );

            // =====================================================
            // MOSTRAR PDF EN EL IFRAME
            // =====================================================

            visorPlantillaCertificado.onload = function () {

                cargandoPlantillaCertificado.style.display = "none";

                visorPlantillaCertificado.style.display = "block";

                btnDescargarPlantillaCertificado.disabled = false;
                btnImprimirPlantillaCertificado.disabled = false;

            };

            visorPlantillaCertificado.src =
                `${urlPdfPlantillaCertificado}#toolbar=0&navpanes=0&scrollbar=1`;

        }
        catch (error) {

            console.error(
                "Error al visualizar certificado:",
                error
            );

            bootstrap.Modal.getInstance(
                modalPlantillaCertificado
            )?.hide();

            Swal.fire({
                icon: "error",
                title: "Error al generar certificado",
                text: error.message
            });

        }
    }



    // =====================================================
    // DESCARGAR PLANTILLA DEL CERTIFICADO
    // =====================================================

    btnDescargarPlantillaCertificado.addEventListener(
        "click",
        function () {

            if (!urlPdfPlantillaCertificado) {
                return;
            }

            const enlace = document.createElement("a");

            enlace.href = urlPdfPlantillaCertificado;

            enlace.download = nombreArchivoPlantillaCertificado;

            document.body.appendChild(enlace);

            enlace.click();

            enlace.remove();

        }
    );


    // =====================================================
    // IMPRIMIR PLANTILLA DEL CERTIFICADO
    // =====================================================

    btnImprimirPlantillaCertificado.addEventListener(
        "click",
        function () {

            if (!visorPlantillaCertificado.contentWindow) {
                return;
            }

            visorPlantillaCertificado.contentWindow.focus();

            visorPlantillaCertificado.contentWindow.print();

        }
    );


    // =====================================================
    // LIBERAR URL AL CERRAR EL MODAL
    // =====================================================

    modalPlantillaCertificado.addEventListener(
        "hidden.bs.modal",
        function () {

            visorPlantillaCertificado.src = "about:blank";

            visorPlantillaCertificado.style.display = "none";

            cargandoPlantillaCertificado.style.display = "block";

            btnDescargarPlantillaCertificado.disabled = true;
            btnImprimirPlantillaCertificado.disabled = true;

            if (urlPdfPlantillaCertificado) {

                URL.revokeObjectURL(urlPdfPlantillaCertificado);

                urlPdfPlantillaCertificado = null;

            }

        }
    );



    // =====================================================
    // VER CERTIFICADO FIRMADO O RECIBO DE PAGO
    // =====================================================

    // =====================================================
    // VER CERTIFICADO FIRMADO O RECIBO DE PAGO EN MODAL
    // =====================================================

    async function verDocumentoCertificado(
        idSolicitud,
        tipoDocumento,
        numeroAutorizacion
    ) {

        try {

            // =====================================================
            // PREPARAR MODAL
            // =====================================================

            const modal = bootstrap.Modal.getOrCreateInstance(
                modalDocumentoCertificado
            );

            visorDocumentoCertificado.src = "about:blank";

            visorDocumentoCertificado.style.display = "none";

            cargandoDocumentoCertificado.style.display = "block";

            btnDescargarDocumentoCertificado.disabled = true;
            btnImprimirDocumentoCertificado.disabled = true;

            // =====================================================
            // CONFIGURAR TÍTULO
            // =====================================================

            const esCertificado = tipoDocumento === "CERTIFICADO";

            tituloModalDocumentoCertificado.textContent = esCertificado
                ? "CERTIFICADO FIRMADO"
                : "RECIBO DE PAGO";

            iconoModalDocumentoCertificado.className = esCertificado
                ? "bi bi-file-earmark-pdf fs-4"
                : "bi bi-receipt fs-4";

            // =====================================================
            // MOSTRAR MODAL
            // =====================================================

            modal.show();

            // =====================================================
            // OBTENER DOCUMENTO DESDE EL BACKEND
            // =====================================================

            const urlDocumento =
                `/Publicidad/EmiteCertificado/VerDocumentoCertificado/${encodeURIComponent(idSolicitud)}/${encodeURIComponent(tipoDocumento)}`;

            const respuesta = await fetch(
                urlDocumento,
                {
                    method: "GET",
                    headers: {
                        "Accept": "application/pdf, image/png, image/jpeg, image/webp"
                    },
                    credentials: "same-origin"
                }
            );

            if (!respuesta.ok) {

                let mensaje = "No se pudo obtener el documento.";

                try {
                    const error = await respuesta.json();
                    mensaje = error.mensaje || mensaje;
                }
                catch {
                    // Mantener mensaje predeterminado.
                }

                throw new Error(mensaje);
            }

            // =====================================================
            // OBTENER TIPO DE ARCHIVO
            // =====================================================

            const archivo = await respuesta.blob();

            if (archivo.size === 0) {
                throw new Error("El documento recibido está vacío.");
            }

            const tipoArchivo = archivo.type.toLowerCase();

            let extension = "";

            if (tipoArchivo.includes("pdf")) {
                extension = ".pdf";
            }
            else if (tipoArchivo.includes("png")) {
                extension = ".png";
            }
            else if (
                tipoArchivo.includes("jpeg") ||
                tipoArchivo.includes("jpg")
            ) {
                extension = ".jpg";
            }
            else if (tipoArchivo.includes("webp")) {
                extension = ".webp";
            }
            else {
                throw new Error(
                    "El formato del documento recibido no es compatible."
                );
            }


            if (esCertificado) {

                const numeroAutorizacionArchivo =
                    String(numeroAutorizacion || "SIN-NUMERO")
                        .trim()
                        .replace(/[\\/:*?"<>|]/g, "-");

                nombreArchivoDocumentoCertificado =
                    `Certificado de autorización de anuncio publicitario firmado N°. ${numeroAutorizacionArchivo}.pdf`;

            }
            else {

                nombreArchivoDocumentoCertificado =
                    `Recibo de pago - Solicitud ${idSolicitud}${extension}`;

            }


            if (urlDocumentoCertificado) {

                URL.revokeObjectURL(urlDocumentoCertificado);

            }

            urlDocumentoCertificado = URL.createObjectURL(archivo);

            // =====================================================
            // MOSTRAR DOCUMENTO
            // =====================================================

            // =====================================================
            // MOSTRAR DOCUMENTO
            // =====================================================

            if (tipoArchivo.includes("pdf")) {

                // VISUALIZAR PDF
                visorDocumentoCertificado.onload = function () {

                    cargandoDocumentoCertificado.style.display = "none";

                    visorDocumentoCertificado.style.display = "block";

                    btnDescargarDocumentoCertificado.disabled = false;
                    btnImprimirDocumentoCertificado.disabled = false;

                };

                visorDocumentoCertificado.src =
                    `${urlDocumentoCertificado}#toolbar=0&navpanes=0&scrollbar=1`;

            }
            else {

                // VISUALIZAR IMAGEN EN TAMAÑO ADAPTABLE
                visorDocumentoCertificado.onload = function () {

                    cargandoDocumentoCertificado.style.display = "none";

                    visorDocumentoCertificado.style.display = "block";

                    btnDescargarDocumentoCertificado.disabled = false;
                    btnImprimirDocumentoCertificado.disabled = false;

                };

                const documentoImagen = `
        <!DOCTYPE html>
        <html>
        <head>
            <meta name="viewport" content="width=device-width, initial-scale=1.0">

            <style>
                * {
                    box-sizing: border-box;
                }

                html, body {
                    margin: 0;
                    padding: 0;
                    width: 100%;
                    height: 100%;
                    overflow: auto;
                    background: #e9edf3;
                }

                body {
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    padding: 15px;
                }

                img {
                    display: block;
                    max-width: 100%;
                    max-height: calc(72vh - 30px);
                    width: auto;
                    height: auto;
                    object-fit: contain;
                    border-radius: 6px;
                    box-shadow: 0 2px 10px rgba(0,0,0,0.12);
                }
            </style>
        </head>

        <body>
            <img src="${urlDocumentoCertificado}" alt="Recibo de pago">
        </body>
        </html>
    `;

                visorDocumentoCertificado.srcdoc = documentoImagen;

            }

        }
        catch (error) {

            console.error(
                "Error al visualizar documento:",
                error
            );

            bootstrap.Modal.getInstance(
                modalDocumentoCertificado
            )?.hide();

            Swal.fire({
                icon: "error",
                title: "Error al visualizar documento",
                text: error.message
            });

        }
    }

    // =====================================================
    // DESCARGAR DOCUMENTO DEL CERTIFICADO
    // =====================================================

    btnDescargarDocumentoCertificado.addEventListener(
        "click",
        function () {

            if (!urlDocumentoCertificado) {
                return;
            }

            const enlace = document.createElement("a");

            enlace.href = urlDocumentoCertificado;

            enlace.download = nombreArchivoDocumentoCertificado;

            document.body.appendChild(enlace);

            enlace.click();

            enlace.remove();

        }
    );


    // =====================================================
    // IMPRIMIR DOCUMENTO DEL CERTIFICADO
    // =====================================================

    btnImprimirDocumentoCertificado.addEventListener(
        "click",
        function () {

            if (!visorDocumentoCertificado.contentWindow) {
                return;
            }

            visorDocumentoCertificado.contentWindow.focus();

            visorDocumentoCertificado.contentWindow.print();

        }
    );


    // =====================================================
    // LIBERAR URL AL CERRAR EL MODAL
    // =====================================================

    modalDocumentoCertificado.addEventListener(
        "hidden.bs.modal",
        function () {

            visorDocumentoCertificado.src = "about:blank";

            visorDocumentoCertificado.style.display = "none";

            cargandoDocumentoCertificado.style.display = "block";

            btnDescargarDocumentoCertificado.disabled = true;

            btnImprimirDocumentoCertificado.disabled = true;

            if (urlDocumentoCertificado) {

                URL.revokeObjectURL(urlDocumentoCertificado);

                urlDocumentoCertificado = null;

            }

        }
    );


    // =====================================================
    // MODAL PARA SELECCIONAR DOCUMENTO A VISUALIZAR
    // =====================================================

    // =====================================================
    // MODAL PARA SELECCIONAR DOCUMENTO A VISUALIZAR
    // =====================================================

    function abrirModalVerDocumentos(idSolicitud) {

        // Buscar la solicitud seleccionada
        const solicitudSeleccionada = solicitudesOriginales.find(
            solicitud =>
                String(obtenerPropiedad(solicitud, "idSolicitudPub")) ===
                String(idSolicitud)
        );

        // Obtener número de autorización
        const numeroAutorizacion = obtenerPropiedad(
            solicitudSeleccionada,
            "NumeroAutorizacionPub"
        );

        // VERIFICAR SI EXISTE RECIBO DE PAGO
        const nombreRecibo = obtenerPropiedad(
            solicitudSeleccionada,
            "NombreReciboPagoPub"
        );

        const tieneReciboPago =
            nombreRecibo !== null &&
            nombreRecibo !== undefined &&
            String(nombreRecibo).trim() !== "";

        Swal.fire({

            title: "DOCUMENTOS DEL CERTIFICADO",

            icon: "info",

            html: `
            <div class="d-grid gap-3 mt-3">

                <!-- VER CERTIFICADO FIRMADO -->
                <button type="button"
                        id="btnVerCertificadoFirmado"
                        class="btn btn-outline-primary py-3">

                    <i class="bi bi-award me-2"></i>

                    VER CERTIFICADO FIRMADO

                </button>

                ${tieneReciboPago ? `
                    <!-- VER RECIBO DE PAGO -->
                    <button type="button"
                            id="btnVerReciboPago"
                            class="btn btn-outline-success py-3">

                        <i class="bi bi-receipt me-2"></i>

                        VER RECIBO DE PAGO

                    </button>
                ` : ""}

            </div>
        `,

            width: "480px",

            showConfirmButton: false,

            showCancelButton: true,

            showCloseButton: true,

            cancelButtonText: "CERRAR",

            cancelButtonColor: "#6c757d",

            customClass: {
                popup: "swal-resolucion-moderna"
            },

            didOpen: () => {

                // VER CERTIFICADO FIRMADO
                document.getElementById("btnVerCertificadoFirmado")
                    .addEventListener("click", function () {

                        Swal.close();

                        verDocumentoCertificado(
                            idSolicitud,
                            "CERTIFICADO",
                            numeroAutorizacion
                        );

                    });

                // VER RECIBO DE PAGO (SOLO SI EXISTE)
                const btnVerReciboPago = document.getElementById(
                    "btnVerReciboPago"
                );

                if (btnVerReciboPago) {

                    btnVerReciboPago.addEventListener("click", function () {

                        Swal.close();

                        verDocumentoCertificado(
                            idSolicitud,
                            "RECIBO",
                            numeroAutorizacion
                        );

                    });

                }

            }

        });
    }

    // =====================================================
    // MODAL PARA EMITIR CERTIFICADO
    // =====================================================


    function abrirModalEmitirCertificado(idSolicitud) {

        Swal.fire({
            title: "EMITIR CERTIFICADO",

            customClass: {
                popup: "swal-resolucion-moderna"
            },

            html: `
            <div class="text-start">


             <!-- FILA 1: ARCHIVOS -->
<div class="row mb-3 fila-archivos-certificado">

    <div class="col-md-6">
        <label class="form-label fw-bold campo-obligatorio">
            CERTIFICADO (PDF)
        </label>

        <input id="archivoCertificado"
               type="file"
               class="form-control"
               accept=".pdf,application/pdf">
    </div>

    <div class="col-md-6">
        <label class="form-label fw-bold">
            RECIBO DE PAGO (OPCIONAL)
        </label>

        <input id="archivoReciboPago"
               type="file"
               class="form-control"
               accept=".pdf,.png,.jpg,.jpeg,.webp,application/pdf,image/png,image/jpeg,image/webp">
    </div>

</div>

                <!-- FILA 2: DATOS DEL PAGO -->
                <div class="row mb-3">

                    <div class="col-md-4">
                        <label class="form-label fw-bold campo-obligatorio">
                            N° DE RECIBO
                        </label>

                        <input id="numeroRecibo"
                               type="text"
                               class="form-control"
                               maxlength="50"
                               placeholder="Ingrese el número de recibo">
                    </div>

                    <div class="col-md-4">
                        <label class="form-label fw-bold campo-obligatorio">
                            MONTO PAGADO (S/)
                        </label>

                        <input id="montoPago"
                               type="number"
                               class="form-control input-monto-sin-flechas"
                               min="0.01"
                               step="0.01"
                               placeholder="Ingrese el monto">
                    </div>

                    <div class="col-md-4">
                        <label class="form-label fw-bold campo-obligatorio">
                            FECHA DE PAGO
                        </label>

                        <input id="fechaPago"
                               type="date"
                               class="form-control">
                    </div>

                </div>

            </div>
        `,

            width: "850px",

            icon: "info",

            showCancelButton: true,
            showCloseButton: true,

            confirmButtonText:
                '<i class="bi bi-save"></i> GUARDAR',

            cancelButtonText:
                '<i class="bi bi-x-circle"></i> CANCELAR',

            confirmButtonColor: "#198754",
            cancelButtonColor: "#6c757d",

            focusConfirm: false,

            preConfirm: () => {

                const certificado =
                    document.getElementById("archivoCertificado").files[0];

                const recibo =
                    document.getElementById("archivoReciboPago").files[0];

                const numeroRecibo =
                    document.getElementById("numeroRecibo").value.trim();

                const monto =
                    document.getElementById("montoPago").value;

                const fechaPago =
                    document.getElementById("fechaPago").value;


                if (!certificado) {
                    Swal.showValidationMessage(
                        "Debe adjuntar el certificado."
                    );
                    return false;
                }

                if (!certificado.name.toLowerCase().endsWith(".pdf") ||
                    (certificado.type &&
                        certificado.type !== "application/pdf")) {

                    Swal.showValidationMessage(
                        "El certificado debe ser un archivo PDF."
                    );
                    return false;
                }

                // VALIDAR RECIBO DE PAGO SOLO SI SE ADJUNTA
                if (recibo) {

                    const extensionesPermitidas = [
                        ".pdf",
                        ".png",
                        ".jpg",
                        ".jpeg",
                        ".webp"
                    ];

                    const extensionRecibo = recibo.name
                        .substring(recibo.name.lastIndexOf("."))
                        .toLowerCase();

                    const tiposPermitidos = [
                        "application/pdf",
                        "image/png",
                        "image/jpeg",
                        "image/webp"
                    ];

                    if (!extensionesPermitidas.includes(extensionRecibo)) {

                        Swal.showValidationMessage(
                            "El voucher debe ser PDF, PNG, JPG, JPEG o WEBP."
                        );

                        return false;
                    }

                    if (recibo.type && !tiposPermitidos.includes(recibo.type)) {

                        Swal.showValidationMessage(
                            "El formato del voucher no es válido."
                        );

                        return false;
                    }
                }

                if (!numeroRecibo) {
                    Swal.showValidationMessage(
                        "Debe ingresar el número de recibo."
                    );
                    return false;
                }

                if (!monto || !Number.isFinite(Number(monto)) ||
                    Number(monto) <= 0) {

                    Swal.showValidationMessage(
                        "Debe ingresar un monto válido mayor que cero."
                    );
                    return false;
                }

                if (!fechaPago) {
                    Swal.showValidationMessage(
                        "Debe seleccionar la fecha de pago."
                    );
                    return false;
                }

                return {
                    idSolicitud: idSolicitud,
                    certificado: certificado,
                    recibo: recibo,
                    numeroRecibo: numeroRecibo,
                    monto: Number(monto),
                    fechaPago: fechaPago
                };
            }


        }).then(async resultado => {

            if (!resultado.isConfirmed) return;

            try {

                const datos = resultado.value;

                // =====================================================
                // OBTENER TOKEN ANTIFORGERY
                // =====================================================

                const tokenAntiforgery = document.querySelector(
                    'input[name="__RequestVerificationToken"]'
                )?.value;

                if (!tokenAntiforgery) {
                    throw new Error(
                        "No se encontró el token de seguridad. Recargue la página e inténtelo nuevamente."
                    );
                }

                // =====================================================
                // CONSTRUIR FORM DATA
                // =====================================================

                const formData = new FormData();

                formData.append(
                    "idSolicitudPub",
                    datos.idSolicitud
                );

                formData.append(
                    "archivoCertificadoFirmadoPub",
                    datos.certificado
                );

                if (datos.recibo) {

                    formData.append(
                        "archivoReciboPagoPub",
                        datos.recibo
                    );

                }

                formData.append(
                    "numeroReciboPub",
                    datos.numeroRecibo
                );

                formData.append(
                    "montoPagoPub",
                    datos.monto.toString()
                );

                formData.append(
                    "fechaPagoPub",
                    datos.fechaPago
                );

                // =====================================================
                // MOSTRAR PROCESANDO
                // =====================================================

                Swal.fire({
                    title: "Registrando emisión...",
                    text: "Se están guardando el certificado firmado y el recibo de pago.",
                    allowOutsideClick: false,
                    allowEscapeKey: false,
                    didOpen: () => {
                        Swal.showLoading();
                    }
                });

                // =====================================================
                // ENVIAR AL CONTROLADOR MVC
                // =====================================================

                const respuesta = await fetch(
                    "/Publicidad/EmiteCertificado/EmitirCertificado",
                    {
                        method: "POST",

                        headers: {
                            "RequestVerificationToken": tokenAntiforgery,
                            "Accept": "application/json"
                        },

                        body: formData,

                        credentials: "same-origin"
                    }
                );

                // =====================================================
                // LEER RESPUESTA
                // =====================================================

                const contenido = await respuesta.text();

                let resultadoServidor;

                try {
                    resultadoServidor = JSON.parse(contenido);
                }
                catch {
                    throw new Error(
                        "El servidor devolvió una respuesta que no se pudo interpretar."
                    );
                }

                if (!respuesta.ok || resultadoServidor.exito === false) {

                    throw new Error(
                        resultadoServidor.mensaje ||
                        "No se pudo registrar la emisión del certificado."
                    );
                }

                // =====================================================
                // REGISTRO EXITOSO
                // =====================================================

                await Swal.fire({

                    title: "CERTIFICADO EMITIDO CORRECTAMENTE",

                    customClass: {
                        popup: "swal-resolucion-moderna"
                    },

                    html: `
        <div class="text-center">
            <p class="mb-0">
                ${resultadoServidor.mensaje ||
                        "Se registraron correctamente el certificado firmado y el recibo de pago."}
            </p>
        </div>
    `,

                    icon: "success",

                    confirmButtonText:
                        '<i class="bi bi-check-circle"></i> ACEPTAR',

                    confirmButtonColor: "#198754",

                    showCloseButton: true,

                    allowOutsideClick: false

                });

                // =====================================================
                // ACTUALIZAR TABLA
                // =====================================================

                await cargarSolicitudes();

            }
            catch (error) {

                console.error(
                    "Error al emitir certificado:",
                    error
                );

                Swal.fire({
                    icon: "error",
                    title: "Error al emitir certificado",
                    text: error.message ||
                        "Ocurrió un error al registrar la emisión."
                });
            }

        });

    }



    // =====================================================
    // ANULAR CERTIFICADO DE PUBLICIDAD
    // =====================================================


    async function anularCertificado(idSolicitud) {

        const confirmacion = await Swal.fire({

            title: "ANULAR CERTIFICADO",

            icon: "warning",

            customClass: {
                popup: "swal-resolucion-moderna",
                confirmButton: "btn-swal-anular",
                cancelButton: "btn-swal-cancelar"
            },

            html: `
            <div class="text-start">

                <div class="aviso-anulacion mb-3">
                    <i class="bi bi-exclamation-triangle-fill"></i>

                    <div>
                        <strong>ATENCIÓN: ANULACIÓN DE CERTIFICADO</strong>
                        <p>
                            Esta acción anulará el certificado de publicidad.
                            Indique el motivo correspondiente antes de continuar.
                        </p>
                    </div>
                </div>

                <label class="form-label campo-obligatorio">
                    MOTIVO DE LA ANULACIÓN
                </label>

                <textarea
                    id="motivoAnulacion"
                    class="form-control"
                    rows="4"
                    maxlength="1000"
                    placeholder="Ingrese el motivo de la anulación..."></textarea>

                <div class="d-flex justify-content-between align-items-center mt-2">
                    <small class="text-muted">
                        Explique brevemente el motivo de la anulación.
                    </small>

                    <small class="text-muted">
                        <span id="contadorMotivoAnulacion">0</span>/1000
                    </small>
                </div>

            </div>
        `,

            width: "550px",

            showCancelButton: true,
            showCloseButton: true,

            confirmButtonText: '<i class="bi bi-x-circle"></i> CONFIRMAR ANULACIÓN',
            cancelButtonText: '<i class="bi bi-arrow-left"></i> CANCELAR',

            buttonsStyling: true,

            focusConfirm: false,

            didOpen: () => {

                const textarea = document.getElementById("motivoAnulacion");
                const contador = document.getElementById("contadorMotivoAnulacion");

                textarea.focus();

                textarea.addEventListener("input", () => {
                    contador.textContent = textarea.value.length;
                });

            },

            preConfirm: () => {

                const motivo = document
                    .getElementById("motivoAnulacion")
                    .value.trim();

                if (!motivo) {
                    Swal.showValidationMessage(
                        "Debe ingresar el motivo de la anulación."
                    );
                    return false;
                }

                if (motivo.length > 1000) {
                    Swal.showValidationMessage(
                        "El motivo no puede superar los 1000 caracteres."
                    );
                    return false;
                }

                return motivo;
            }

        });

        if (!confirmacion.isConfirmed) return;

        try {

            const motivoAnulacion = confirmacion.value;

            // Obtener token antiforgery
            const tokenAntiforgery = document.querySelector(
                'input[name="__RequestVerificationToken"]'
            )?.value;

            if (!tokenAntiforgery) {
                throw new Error(
                    "No se encontró el token de seguridad. Recargue la página e inténtelo nuevamente."
                );
            }

            // Construir FormData
            const formData = new FormData();

            formData.append("idSolicitudPub", idSolicitud);
            formData.append("motivoAnulacion", motivoAnulacion);

            // Mostrar procesamiento
            Swal.fire({
                title: "Anulando certificado...",
                text: "Se está registrando la anulación del certificado.",
                allowOutsideClick: false,
                allowEscapeKey: false,
                didOpen: () => {
                    Swal.showLoading();
                }
            });

            // Enviar al controlador MVC
            const respuesta = await fetch(
                "/Publicidad/EmiteCertificado/AnularCertificado",
                {
                    method: "POST",

                    headers: {
                        "RequestVerificationToken": tokenAntiforgery,
                        "Accept": "application/json"
                    },

                    body: formData,

                    credentials: "same-origin"
                }
            );

            const contenido = await respuesta.text();

            let resultadoServidor;

            try {
                resultadoServidor = JSON.parse(contenido);
            }
            catch {
                throw new Error(
                    "El servidor devolvió una respuesta que no se pudo interpretar."
                );
            }

            if (!respuesta.ok || resultadoServidor.exito === false) {
                throw new Error(
                    resultadoServidor.mensaje ||
                    "No se pudo anular el certificado."
                );
            }

            // Confirmar anulación
            await Swal.fire({
                icon: "success",
                title: "CERTIFICADO ANULADO",
                text: resultadoServidor.mensaje ||
                    "El certificado se anuló correctamente.",
                confirmButtonText: "ACEPTAR",
                confirmButtonColor: "#198754",
                customClass: {
                    popup: "swal-resolucion-moderna"
                }
            });

            // Actualizar tabla
            await cargarSolicitudes();

        }
        catch (error) {

            console.error(
                "Error al anular certificado:",
                error
            );

            Swal.fire({
                icon: "error",
                title: "Error al anular certificado",
                text: error.message ||
                    "Ocurrió un error al intentar anular el certificado.",
                customClass: {
                    popup: "swal-resolucion-moderna"
                }
            });
        }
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

            const estadoCertificado = String(
                obtenerPropiedad(solicitud, "EstadoCertificadoPub") || "PENDIENTE"
            ).trim().toUpperCase();

            const estadoSeleccionado = filtroEstadoSolicitud
                ? filtroEstadoSolicitud.value.toUpperCase()
                : "";

            return (
                numero.includes(numeroSolicitud) &&
                expediente.includes(numeroExpediente) &&
                (
                    dni.includes(documento) ||
                    ruc.includes(documento)
                ) &&
                solicitante.includes(nombre) &&
                (
                    anioSeleccionado === "" ||
                    anioRegistro === anioSeleccionado
                ) &&
                (
                    estadoSeleccionado === "" ||
                    estadoCertificado === estadoSeleccionado
                )
            );
        });

        mostrarSolicitudes(resultados);
    }

    // =====================================================
    // LIMPIAR FILTROS
    // =====================================================

    function limpiarBusqueda() {

        buscarNumeroSolicitud.value = "";
        buscarNumeroExpediente.value = "";
        buscarDocumentoSolicitante.value = "";
        buscarNombreSolicitante.value = "";

        filtroAnioRegistro.value = "";
        filtroEstadoSolicitud.value = "";

        buscarSolicitudes();
    }

    // =====================================================
    // OBTENER DATOS VISIBLES PARA EXPORTAR
    // =====================================================


    // =====================================================
    // OBTENER DATOS VISIBLES PARA EXPORTAR
    // =====================================================

    function obtenerDatosTablaExportacion() {

        const tabla = document.getElementById("tablaSolicitudes");

        if (!tabla) {
            return { encabezados: [], datos: [] };
        }

        // Excluir únicamente ACCIONES (índice 1).
        const indicesExportar = [
            0, 2, 3, 4, 5, 6, 7, 8, 9,
            10, 11, 12, 13, 14, 15, 16, 17
        ];

        const encabezados = Array.from(
            tabla.querySelectorAll("thead th")
        )
            .filter((th, indice) => indicesExportar.includes(indice))
            .map(th => th.textContent.trim());

        const filas = Array.from(
            tabla.querySelectorAll("tbody tr")
        );

        const datos = filas
            .filter(fila => fila.cells.length === 18)
            .map(fila =>
                indicesExportar.map(indice =>
                    fila.cells[indice].textContent.trim()
                )
            );

        return { encabezados, datos };
    }


    // =====================================================
    // EXPORTAR A EXCEL
    // =====================================================

    function exportarSolicitudesExcel() {

        const { encabezados, datos } = obtenerDatosTablaExportacion();

        if (datos.length === 0) {
            Swal.fire({
                icon: "warning",
                title: "Sin registros",
                text: "No hay solicitudes atendidas para exportar."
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

        const contenidoExcel = [
            ["SOLICITUDES PARA EMITIR CERTIFICADO"],
            [`Fecha de exportación: ${new Date().toLocaleString("es-PE")}`],
            [],
            encabezados,
            ...datos
        ];

        const hoja = XLSX.utils.aoa_to_sheet(contenidoExcel);

        hoja["!cols"] = [
            { wch: 6 },   // N.º
            { wch: 18 },  // N.º solicitud
            { wch: 15 },  // N.º Exp.
            { wch: 13 },  // Fech. Exp.
            { wch: 20 },  // Fecha de registro
            { wch: 30 },  // Solicitante
            { wch: 17 },  // Tip. persona
            { wch: 13 },  // DNI
            { wch: 16 },  // RUC
            { wch: 18 },  // Tipo temporalidad
            { wch: 20 },  // Estado autorización
            { wch: 17 },  // Estado certificado
            { wch: 20 },  // N.º Resol.
            { wch: 18 },  // Fech. Resol.
            { wch: 20 },  // N.º Autorización
            { wch: 20 },  // Fech. Emisión
            { wch: 20 }   // OPERADOR
        ];

        hoja["!merges"] = [
            {
                s: { r: 0, c: 0 },
                e: { r: 0, c: 16 }
            },
            {
                s: { r: 1, c: 0 },
                e: { r: 1, c: 14 }
            }
        ];

        const libro = XLSX.utils.book_new();

        XLSX.utils.book_append_sheet(
            libro,
            hoja,
            "Emitir certificado"
        );

        const fechaArchivo = new Date()
            .toISOString()
            .slice(0, 10);

        XLSX.writeFile(
            libro,
            `Solicitudes_Emitir_Certificado_${fechaArchivo}.xlsx`
        );
    }

    // =====================================================
    // EXPORTAR A PDF
    // =====================================================

    function exportarSolicitudesPdf() {

        const { encabezados, datos } = obtenerDatosTablaExportacion();

        if (datos.length === 0) {
            Swal.fire({
                icon: "warning",
                title: "Sin registros",
                text: "No hay solicitudes atendidas para exportar."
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

        documento.setFontSize(15);
        documento.setFont("helvetica", "bold");

        documento.text(
            "SOLICITUDES PARA EMITIR CERTIFICADO",
            14,
            15
        );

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

        documento.autoTable({

            head: [encabezados],

            body: datos,

            startY: 32,

            theme: "grid",

            styles: {
                font: "helvetica",
                fontSize: 7,
                cellPadding: 1.5,
                overflow: "linebreak",
                valign: "middle",
                halign: "center"
            },

            headStyles: {
                fillColor: [33, 37, 41],
                textColor: 255,
                fontStyle: "bold",
                halign: "center",
                valign: "middle",
                fontSize: 7
            },

            columnStyles: {
                0: { cellWidth: 9 },   // N.º
                1: { cellWidth: 20 },  // N.º solicitud
                2: { cellWidth: 17 },  // N.º Exp.
                3: { cellWidth: 15 },  // Fech. Exp.
                4: { cellWidth: 22 },  // Fecha de registro
                5: { cellWidth: 35 },  // Solicitante
                6: { cellWidth: 19 },  // Tip. persona
                7: { cellWidth: 14 },  // DNI
                8: { cellWidth: 17 },  // RUC
                9: { cellWidth: 19 },  // Tipo temporalidad
                10: { cellWidth: 20 }, // Estado autorización
                11: { cellWidth: 18 }, // Estado certificado
                12: { cellWidth: 21 }, // N.º Resol.
                13: { cellWidth: 19 }, // Fech. Resol.
                14: { cellWidth: 21 }, // N.º Autorización
                15: { cellWidth: 21 }, // Fech. Emisión
                16: { cellWidth: 20 }  // OPERADOR
            },

            margin: {
                left: 8,
                right: 8
            },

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
            `Solicitudes_Emitir_Certificado_${fechaArchivo}.pdf`
        );
    }

    // =====================================================
    // EVENTOS
    // =====================================================

    btnBuscar.addEventListener("click", buscarSolicitudes);

    btnLimpiar.addEventListener("click", limpiarBusqueda);

    btnExportarExcel.addEventListener("click", exportarSolicitudesExcel);

    btnExportarPdf.addEventListener("click", exportarSolicitudesPdf);

    // =====================================================
    // VER PLANTILLA DEL CERTIFICADO
    // =====================================================


    tbodySolicitudes.addEventListener("click", function (event) {

        const boton = event.target.closest(
            ".btn-ver-plantilla-certificado"
        );

        if (!boton) {
            return;
        }

        const idSolicitud = boton.dataset.id;

        // Buscar la solicitud seleccionada
        const solicitudSeleccionada = solicitudesOriginales.find(
            solicitud =>
                String(obtenerPropiedad(solicitud, "idSolicitudPub")) ===
                String(idSolicitud)
        );

        // Obtener número de autorización
        const numeroAutorizacion = obtenerPropiedad(
            solicitudSeleccionada,
            "NumeroAutorizacionPub"
        );

        verPlantillaCertificado(
            idSolicitud,
            numeroAutorizacion
        );

    });


    // =====================================================
    // ABRIR MODAL PARA EMITIR CERTIFICADO
    // =====================================================

    tbodySolicitudes.addEventListener("click", function (event) {

        const boton = event.target.closest(".btn-emitir-certificado");

        if (!boton) {
            return;
        }

        const idSolicitud = boton.dataset.id;

        abrirModalEmitirCertificado(idSolicitud);

    });

    // =====================================================
    // ABRIR DOCUMENTOS DEL CERTIFICADO
    // =====================================================

    tbodySolicitudes.addEventListener("click", function (event) {

        const boton = event.target.closest(
            ".btn-ver-documentos-certificado"
        );

        if (!boton) {
            return;
        }

        const idSolicitud = boton.dataset.id;

        abrirModalVerDocumentos(idSolicitud);

    });

    // Filtrar por año
    if (filtroAnioRegistro) {

        filtroAnioRegistro.addEventListener("change", buscarSolicitudes);
    }

    if (filtroEstadoSolicitud) {
        filtroEstadoSolicitud.addEventListener("change", buscarSolicitudes);
    }

    // =====================================================
    // ANULAR CERTIFICADO
    // =====================================================

    tbodySolicitudes.addEventListener("click", function (event) {

        const boton = event.target.closest(
            ".btn-anular-certificado"
        );

        if (!boton) {
            return;
        }

        const idSolicitud = boton.dataset.id;

        anularCertificado(idSolicitud);

    });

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

    cargarSolicitudes();

});
