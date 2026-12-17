
(function () {
    "use strict";

    const URL_REGISTRAR_RESOLUCION =
        "/Publicidad/VerSolicitud/RegistrarResolucion";

    const URL_CONSULTAR_RESOLUCION =
        "/Publicidad/VerSolicitud/ObtenerResolucionPorSolicitud/";

    const URL_MODIFICAR_RESOLUCION =
        "/Publicidad/VerSolicitud/ModificarResolucion";

    const URL_DESCARGAR_WORD =
        "/Publicidad/VerSolicitud/DescargarWordResolucion/";

    const URL_ADJUNTAR_PDF =
        "/Publicidad/VerSolicitud/AdjuntarPdfResolucion";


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

    /**
     * Consulta si la solicitud ya tiene una resolución registrada.
     */
    async function consultarResolucion(idSolicitudPub) {

        const respuesta = await fetch(
            URL_CONSULTAR_RESOLUCION + encodeURIComponent(idSolicitudPub),
            {
                method: "GET",
                headers: {
                    "Accept": "application/json"
                },
                credentials: "same-origin"
            }
        );

        if (respuesta.status === 404) {
            return null;
        }

        if (!respuesta.ok) {

            const contenido = await respuesta.text();

            let resultadoApi = null;

            try {
                resultadoApi = contenido
                    ? JSON.parse(contenido)
                    : null;
            } catch {
                resultadoApi = null;
            }

            throw new Error(
                resultadoApi?.mensaje ||
                resultadoApi?.message ||
                contenido ||
                "No se pudo consultar la resolución."
            );
        }

        const contenido = await respuesta.text();

        if (!contenido || contenido.trim() === "null") {
            return null;
        }

        const resultadoApi = JSON.parse(contenido);

        return resultadoApi?.datos ?? resultadoApi;
    }

    /**
     * Abre el formulario para iniciar la atención de una resolución.
     * Esta función es invocada desde el botón ATENDER de la tabla.
     */


    window.abrirAtencionResolucion = async function (idSolicitudPub, numeroSolicitudPub) {

        if (!idSolicitudPub || Number(idSolicitudPub) <= 0) {
            Swal.fire({
                icon: "warning",
                title: "Solicitud no válida",
                text: "No se pudo identificar la solicitud seleccionada."
            });
            return;
        }

        try {


            const resolucion = await consultarResolucion(idSolicitudPub);


            // =============================================
            // CASO 1: TODAVÍA NO EXISTE UNA RESOLUCIÓN
            // =============================================
            if (!resolucion) {

                const resultado = await Swal.fire({
                    title: "ATENDER SOLICITUD",
                    customClass: {
                        popup: "swal-resolucion-moderna"
                    },
                    html: `
                    <div class="text-start">
                        <label class="form-label fw-bold campo-obligatorio">
                            TIPO DE RESOLUCIÓN
                        </label>

                        <select id="tipoResolucionPub"
                                class="form-select mb-3 select-tipo-resolucion">
                            <option value="">Seleccione</option>
                            <option value="PROCEDENTE">PROCEDENTE</option>
                            <option value="IMPROCEDENTE">IMPROCEDENTE</option>
                        </select>

                        <div class="row mb-3">

    <!-- NÚMERO DE INFORME -->
    <div class="col-md-6">
        <label class="form-label fw-bold campo-obligatorio">
            N° DE INFORME
        </label>

        <input id="numeroInformeEspecialistaPub"
               type="text"
               class="form-control"
               maxlength="50"
               placeholder="Ingrese el número de informe">
    </div>

    <!-- FECHA DEL INFORME -->
    <div class="col-md-6">
        <label class="form-label fw-bold campo-obligatorio">
            FECHA DEL INFORME
        </label>

        <input id="fechaInformeEspecialistaPub"
               type="date"
               class="form-control">
    </div>

</div>

                    </div>
                `,
                    icon: "info",
                    showCancelButton: true,
                    // GENERAR RESOLUCIÓN
                    confirmButtonText: '<i class="bi bi-file-earmark-word-fill"></i> GENERAR RESOLUCIÓN',

                    // CANCELAR
                    cancelButtonText: '<i class="bi bi-x-circle"></i> CANCELAR',

                    // COLORES
                    confirmButtonColor: "#198754",
                    cancelButtonColor: "#6c757d",
                    showCloseButton: true,

                    didOpen: () => {

                        const select = document.getElementById("tipoResolucionPub");

                        const actualizarColor = () => {

                            select.classList.remove(
                                "select-procedente",
                                "select-improcedente"
                            );

                            if (select.value === "PROCEDENTE") {
                                select.classList.add("select-procedente");
                            }
                            else if (select.value === "IMPROCEDENTE") {
                                select.classList.add("select-improcedente");
                            }
                        };

                        select.addEventListener("change", actualizarColor);

                        // Aplicar color inicial si corresponde
                        actualizarColor();

                    },


                    preConfirm: () => {

                        const tipo = document
                            .getElementById("tipoResolucionPub").value;

                        const numeroInforme = document
                            .getElementById("numeroInformeEspecialistaPub")
                            .value.trim();

                        const fechaInforme = document
                            .getElementById("fechaInformeEspecialistaPub")
                            .value;


                        if (!tipo) {
                            Swal.showValidationMessage(
                                "Debe seleccionar el tipo de resolución."
                            );
                            return false;
                        }

                        if (!numeroInforme) {
                            Swal.showValidationMessage(
                                "Debe ingresar el número de informe."
                            );
                            return false;
                        }

                        if (!fechaInforme) {
                            Swal.showValidationMessage(
                                "Debe ingresar la fecha del informe."
                            );
                            return false;
                        }

                        return {
                            tipoResolucionPub: tipo,
                            numeroInformeEspecialistaPub: numeroInforme,
                            fechaInformeEspecialistaPub: fechaInforme
                        };
                    }
                });

                if (!resultado.isConfirmed) return;

                await registrarResolucion(
                    idSolicitudPub,
                    resultado.value,
                    numeroSolicitudPub
                );

                return;
            }

            // =============================================
            // CASO 2: LA RESOLUCIÓN YA ESTÁ ANULADA
            // =============================================
            const estado = String(
                resolucion.estadoResolucionPub || ""
            ).trim().toUpperCase();

            if (estado === "ANULADO") {

                await Swal.fire({
                    icon: "warning",
                    title: "RESOLUCIÓN ANULADA",
                    text: "Esta resolución se encuentra anulada y no puede modificarse.",
                    confirmButtonText: "ENTENDIDO"
                });

                return;
            }




            const fechaInforme = resolucion.fechaInformeEspecialistaPub
                ? String(resolucion.fechaInformeEspecialistaPub).substring(0, 10)
                : "";

            // NUEVOS CAMPOS: NÚMERO Y FECHA DE RESOLUCIÓN
            const numeroResolucion = String(
                resolucion.numeroResolucionPub || ""
            );

            const fechaResolucion = resolucion.fechaResolucionPub
                ? String(resolucion.fechaResolucionPub).substring(0, 10)
                : "";

            const resultado = await Swal.fire({
                title: "MODIFICAR RESOLUCIÓN",

                customClass: {
                    popup: "swal-resolucion-moderna"
                },


                html: `
    <div class="text-start">

        <div class="alert alert-info aviso-resolucion">
    <div class="d-flex align-items-start gap-2">
        <i class="bi bi-info-circle-fill"></i>

        <div>
            <strong>RESOLUCIÓN REGISTRADA</strong>

            <p class="mb-0">
                Ya existe una resolución registrada.
                Puede modificar sus datos y generar nuevamente
                el documento Word.
            </p>
        </div>
    </div>
</div>

        <label class="form-label fw-bold campo-obligatorio">
            TIPO DE RESOLUCIÓN
        </label>

        <select id="tipoResolucionPub"
                class="form-select mb-3 select-tipo-resolucion">

            <option value="PROCEDENTE"
                ${resolucion.tipoResolucionPub === "PROCEDENTE" ? "selected" : ""}>
                PROCEDENTE
            </option>

            <option value="IMPROCEDENTE"
                ${resolucion.tipoResolucionPub === "IMPROCEDENTE" ? "selected" : ""}>
                IMPROCEDENTE
            </option>

        </select>

        <div class="row mb-3">

    <!-- NÚMERO DE INFORME -->
    <div class="col-md-6">
        <label class="form-label fw-bold campo-obligatorio">
            N° DE INFORME
        </label>

        <input id="numeroInformeEspecialistaPub"
               type="text"
               class="form-control"
               maxlength="50"
               value="${String(resolucion.numeroInformeEspecialistaPub || "").replace(/&/g, "&amp;").replace(/"/g, "&quot;").replace(/</g, "&lt;").replace(/>/g, "&gt;")}">
    </div>

    <!-- FECHA DEL INFORME -->
    <div class="col-md-6">
        <label class="form-label fw-bold campo-obligatorio">
            FECHA DEL INFORME
        </label>

        <input id="fechaInformeEspecialistaPub"
               type="date"
               class="form-control"
               value="${fechaInforme}">
    </div>

</div>

        <label class="form-label fw-bold campo-obligatorio">
            MOTIVO DE LA MODIFICACIÓN
        </label>

        <textarea id="motivoModificacionPub"
                  class="form-control"
                  rows="3"
                  maxlength="1000"
                  placeholder="Explique el motivo de la modificación"></textarea>

        <small class="text-muted">
            El motivo de modificación es obligatorio.
        </small>

    </div>
`,

                icon: "warning",
                showCancelButton: true,
                showDenyButton: true,
                showCloseButton: true,

                // GUARDAR Y GENERAR WORD
                confirmButtonText: '<i class="bi bi-floppy-fill"></i> GUARDAR',

                // DESCARGAR WORD
                denyButtonText: '<i class="bi bi-download"></i> DESCARGAR WORD',

                // CANCELAR
                cancelButtonText: '<i class="bi bi-x-circle"></i> CANCELAR',

                // COLORES
                confirmButtonColor: "#198754",
                denyButtonColor: "#2878C7",
                cancelButtonColor: "#6c757d",

                didOpen: () => {

                    const select = document.getElementById("tipoResolucionPub");

                    const actualizarColor = () => {

                        select.classList.remove(
                            "select-procedente",
                            "select-improcedente"
                        );

                        if (select.value === "PROCEDENTE") {
                            select.classList.add("select-procedente");
                        }
                        else if (select.value === "IMPROCEDENTE") {
                            select.classList.add("select-improcedente");
                        }
                    };

                    select.addEventListener("change", actualizarColor);

                    // Aplicar color según el valor que ya tiene al abrir el modal
                    actualizarColor();
                },

                preConfirm: () => {

                    const tipo = document
                        .getElementById("tipoResolucionPub").value;

                    const numeroInforme = document
                        .getElementById("numeroInformeEspecialistaPub")
                        .value.trim();

                    const fecha = document
                        .getElementById("fechaInformeEspecialistaPub")
                        .value;

                    const motivo = document
                        .getElementById("motivoModificacionPub")
                        .value.trim();


                    if (!tipo) {
                        Swal.showValidationMessage(
                            "Debe seleccionar el tipo de resolución."
                        );
                        return false;
                    }

                    if (!numeroInforme) {
                        Swal.showValidationMessage(
                            "Debe ingresar el número de informe."
                        );
                        return false;
                    }

                    if (!fecha) {
                        Swal.showValidationMessage(
                            "Debe ingresar la fecha del informe."
                        );
                        return false;
                    }

                    if (!motivo) {
                        Swal.showValidationMessage(
                            "Debe ingresar el motivo de la modificación."
                        );
                        return false;
                    }

                    return {
                        tipoResolucionPub: tipo,
                        numeroInformeEspecialistaPub: numeroInforme,
                        fechaInformeEspecialistaPub: fecha,

                        // Se conservan los datos de la resolución ya registrada.
                        numeroResolucionPub: numeroResolucion,
                        fechaResolucionPub: fechaResolucion,

                        motivoModificacionPub: motivo
                    };
                }
            });

            // DESCARGAR WORD SIN MODIFICAR LOS DATOS
            if (resultado.isDenied) {

                await descargarWordResolucion(idSolicitudPub, numeroSolicitudPub);
                return;
            }


            // CANCELAR
            if (!resultado.isConfirmed) return;

            // MODIFICAR Y GENERAR NUEVO WORD
            await modificarResolucion(
                idSolicitudPub,
                resultado.value,
                numeroSolicitudPub
            );

        } catch (error) {

            Swal.close();

            console.error(
                "Error al consultar o atender la resolución:",
                error
            );

            Swal.fire({
                icon: "error",
                title: "Error",
                text: error.message ||
                    "No se pudo consultar la información de la resolución."
            });
        }
    };



    /**
     * Registra la primera etapa de la resolución.
     */

    /**
     * Registra la primera etapa de la resolución y descarga el Word.
     */
    async function registrarResolucion(idSolicitudPub, datos, numeroSolicitudPub) {

        const token = obtenerTokenAntiforgery();

        if (!token) {
            Swal.fire({
                icon: "error",
                title: "Error de seguridad",
                text: "No se encontró el token de validación del formulario."
            });
            return;
        }

        const modelo = {
            IdSolicitudPub: Number(idSolicitudPub),

            TipoResolucionPub: datos.tipoResolucionPub,

            NumeroInformeEspecialistaPub:
                datos.numeroInformeEspecialistaPub,

            FechaInformeEspecialistaPub:
                datos.fechaInformeEspecialistaPub
        };

        try {


            const respuesta = await fetch(
                URL_REGISTRAR_RESOLUCION,
                {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "RequestVerificationToken": token
                    },
                    credentials: "same-origin",
                    body: JSON.stringify(modelo)
                }
            );

            // Si existe un error, leer la respuesta JSON
            if (!respuesta.ok) {

                const contenido = await respuesta.text();

                let resultadoApi = null;

                try {
                    resultadoApi = contenido
                        ? JSON.parse(contenido)
                        : null;
                } catch {
                    resultadoApi = null;
                }

                const mensaje =
                    resultadoApi?.mensaje ||
                    resultadoApi?.message ||
                    contenido ||
                    "No se pudo generar la resolución.";

                throw new Error(mensaje);
            }

            // Recibir el documento Word
            const archivo = await respuesta.blob();

            if (!archivo || archivo.size === 0) {
                throw new Error(
                    "El documento Word recibido está vacío."
                );
            }

            // Obtener el nombre del archivo desde la respuesta HTTP
            // Nombre del archivo vinculado al número de solicitud
            const nombreArchivo = `Resolución ${numeroSolicitudPub}.docx`;

            // Preparar descarga del documento
            const urlArchivo = window.URL.createObjectURL(archivo);

            const enlace = document.createElement("a");

            enlace.href = urlArchivo;
            enlace.download = nombreArchivo;

            document.body.appendChild(enlace);

            enlace.click();

            enlace.remove();

            window.URL.revokeObjectURL(urlArchivo);

            // ACTUALIZAR LOS DATOS DE LA SOLICITUD EN LA TABLA
            if (typeof window.actualizarDatosSolicitud === "function") {

                await window.actualizarDatosSolicitud(idSolicitudPub);

            }

            // CONFIRMAR GENERACIÓN Y REGISTRO
            mostrarToast(
                "success",
                "La resolución fue registrada correctamente. Estado: EN PROCESO."
            );

        } catch (error) {

            console.error(
                "Error al generar la resolución:",
                error
            );

            Swal.fire({
                icon: "error",
                title: "No se pudo generar",
                text: error.message ||
                    "Ocurrió un error al generar la resolución."
            });
        }
    }



    // =====================================================
    // MODIFICAR RESOLUCIÓN Y GENERAR NUEVO WORD
    // =====================================================

    async function modificarResolucion(idSolicitudPub, datos, numeroSolicitudPub) {

        const token = obtenerTokenAntiforgery();

        if (!token) {
            Swal.fire({
                icon: "error",
                title: "Error de seguridad",
                text: "No se encontró el token de seguridad del formulario."
            });
            return;
        }

        const modelo = {
            IdSolicitudPub: Number(idSolicitudPub),

            TipoResolucionPub: datos.tipoResolucionPub,

            NumeroInformeEspecialistaPub:
                datos.numeroInformeEspecialistaPub,

            FechaInformeEspecialistaPub:
                datos.fechaInformeEspecialistaPub,

            NumeroResolucionPub:
                datos.numeroResolucionPub,

            FechaResolucionPub:
                datos.fechaResolucionPub,

            MotivoModificacionPub:
                datos.motivoModificacionPub
        };

        try {


            const respuesta = await fetch(URL_MODIFICAR_RESOLUCION, {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": token
                },
                credentials: "same-origin",
                body: JSON.stringify(modelo)
            });

            if (!respuesta.ok) {

                const contenido = await respuesta.text();

                let mensaje = contenido;

                try {
                    const resultadoApi = contenido
                        ? JSON.parse(contenido)
                        : null;

                    mensaje =
                        resultadoApi?.mensaje ||
                        resultadoApi?.message ||
                        contenido;

                } catch {
                    // Se conserva el mensaje recibido.
                }

                throw new Error(
                    mensaje || "No se pudo modificar la resolución."
                );
            }

            const archivo = await respuesta.blob();

            if (!archivo || archivo.size === 0) {
                throw new Error(
                    "El documento Word generado está vacío."
                );
            }

            // Obtener nombre del archivo enviado por el servidor.
            let nombreArchivo = `Resolución ${numeroSolicitudPub}.docx`;

            

            // Descargar el nuevo documento Word.
            const urlArchivo = window.URL.createObjectURL(archivo);

            const enlace = document.createElement("a");
            enlace.href = urlArchivo;
            enlace.download = nombreArchivo;

            document.body.appendChild(enlace);
            enlace.click();
            enlace.remove();

            window.URL.revokeObjectURL(urlArchivo);


            // Actualizar los datos de la solicitud en la tabla.
            if (typeof window.actualizarDatosSolicitud === "function") {

                await window.actualizarDatosSolicitud(idSolicitudPub);

            }

            // CONFIRMAR MODIFICACIÓN
            mostrarToast(
                "success",
                "Los cambios se guardaron y se generó el nuevo documento Word."
            );

        } catch (error) {

            Swal.close();

            console.error(
                "Error al modificar la resolución:",
                error
            );

            Swal.fire({
                icon: "error",
                title: "Error al modificar",
                text: error.message ||
                    "No se pudo modificar la resolución."
            });
        }
    }

    /**
     * Obtiene el token antiforgery generado por ASP.NET Core.
     */
    function obtenerTokenAntiforgery() {

        const elemento = document.querySelector(
            'input[name="__RequestVerificationToken"]'
        );

        if (elemento) {
            return elemento.value;
        }

        const meta = document.querySelector(
            'meta[name="RequestVerificationToken"]'
        );

        return meta ? meta.content : null;
    }




    async function descargarWordResolucion(idSolicitudPub, numeroSolicitudPub) {

        try {


            const respuesta = await fetch(
                URL_DESCARGAR_WORD + encodeURIComponent(idSolicitudPub),
                {
                    method: "GET",
                    credentials: "same-origin"
                }
            );

            if (!respuesta.ok) {

                const contenido = await respuesta.text();

                let mensaje = contenido;

                try {
                    const resultadoApi = contenido
                        ? JSON.parse(contenido)
                        : null;

                    mensaje =
                        resultadoApi?.mensaje ||
                        resultadoApi?.message ||
                        contenido;

                } catch {
                    // Conservar el mensaje original.
                }

                throw new Error(
                    mensaje || "No se pudo generar el documento Word."
                );
            }

            const archivo = await respuesta.blob();

            if (!archivo || archivo.size === 0) {
                throw new Error("El documento Word está vacío.");
            }

            let nombreArchivo = `Resolución ${numeroSolicitudPub}.docx`;


            const urlArchivo = window.URL.createObjectURL(archivo);

            const enlace = document.createElement("a");
            enlace.href = urlArchivo;
            enlace.download = nombreArchivo;

            document.body.appendChild(enlace);
            enlace.click();
            enlace.remove();

            window.URL.revokeObjectURL(urlArchivo);


            // CONFIRMAR DESCARGA
            mostrarToast(
                "success",
                "La resolución Word se descargó correctamente."
            );

        } catch (error) {

            Swal.close();

            console.error(
                "Error al descargar nuevamente el Word:",
                error
            );

            Swal.fire({
                icon: "error",
                title: "Error",
                text: error.message ||
                    "No se pudo descargar el documento Word."
            });
        }
    }


    // =====================================================
    // SELECCIONAR PDF OFICIAL DE LA RESOLUCIÓN
    // =====================================================
    window.seleccionarYAdjuntarPdf = async function (idSolicitudPub) {

        const resultado = await Swal.fire({
            title: "ADJUNTAR RESOLUCIÓN OFICIAL",
            customClass: {
                popup: "swal-resolucion-moderna"
            },
            html: `
            <div class="text-start">

               <div class="row mb-3">

    <!-- NÚMERO DE RESOLUCIÓN -->
    <div class="col-md-6">
        <label class="form-label fw-bold campo-obligatorio">
            NÚMERO DE RESOLUCIÓN
        </label>

        <input id="numeroResolucionPub"
               type="text"
               class="form-control"
               maxlength="150"
               placeholder="Ingrese el número">
    </div>

    <!-- FECHA DE RESOLUCIÓN -->
    <div class="col-md-6">
        <label class="form-label fw-bold campo-obligatorio">
            FECHA DE RESOLUCIÓN
        </label>

        <input id="fechaResolucionPub"
               type="date"
               class="form-control">
    </div>

</div>

                <label class="form-label fw-bold campo-obligatorio">
                    SELECCIONE EL PDF FIRMADO
                </label>

                <input id="archivoPdfResolucion"
                       type="file"
                       class="form-control"
                       accept=".pdf,application/pdf">

                <small class="text-muted d-block mt-2">
                    El archivo no debe superar los 20 MB.
                </small>

            </div>
        `,
            icon: "info",
            showCancelButton: true,
            confirmButtonText: '<i class="bi bi-file-earmark-pdf-fill"></i> ADJUNTAR PDF',
            cancelButtonText: '<i class="bi bi-x-circle"></i> CANCELAR',
            showCloseButton: true,
            confirmButtonColor: "#198754",
            cancelButtonColor: "#6c757d",

            preConfirm: () => {

                const numeroResolucion = document.getElementById(
                    "numeroResolucionPub"
                ).value.trim();

                const fechaResolucion = document.getElementById(
                    "fechaResolucionPub"
                ).value;

                const archivo = document.getElementById(
                    "archivoPdfResolucion"
                ).files[0];

                // VALIDAR NÚMERO
                if (!numeroResolucion) {
                    Swal.showValidationMessage(
                        "Debe ingresar el número de resolución."
                    );
                    return false;
                }

                // VALIDAR FECHA
                if (!fechaResolucion) {
                    Swal.showValidationMessage(
                        "Debe ingresar la fecha de resolución."
                    );
                    return false;
                }

                // VALIDAR ARCHIVO
                if (!archivo) {
                    Swal.showValidationMessage(
                        "Debe seleccionar un archivo PDF."
                    );
                    return false;
                }

                if (!archivo.name.toLowerCase().endsWith(".pdf")) {
                    Swal.showValidationMessage(
                        "El archivo seleccionado debe tener extensión PDF."
                    );
                    return false;
                }

                const tamanioMaximo = 20 * 1024 * 1024;

                if (archivo.size > tamanioMaximo) {
                    Swal.showValidationMessage(
                        "El archivo PDF no puede superar los 20 MB."
                    );
                    return false;
                }

                if (archivo.size === 0) {
                    Swal.showValidationMessage(
                        "El archivo seleccionado está vacío."
                    );
                    return false;
                }

                return {
                    numeroResolucionPub: numeroResolucion,
                    fechaResolucionPub: fechaResolucion,
                    archivoPdf: archivo
                };
            }
        });

        if (!resultado.isConfirmed) {
            return;
        }

        await enviarPdfResolucion(
            idSolicitudPub,
            resultado.value
        );
    };


    // =====================================================
    // ENVIAR PDF OFICIAL AL SERVIDOR
    // =====================================================
    async function enviarPdfResolucion(idSolicitudPub, datos) {

        const token = obtenerTokenAntiforgery();

        if (!token) {
            Swal.fire({
                icon: "error",
                title: "Error de seguridad",
                text: "No se encontró el token de validación del formulario."
            });
            return;
        }

        try {


            // PREPARAR DATOS MULTIPART
            const formulario = new FormData();

            formulario.append(
                "idSolicitudPub",
                Number(idSolicitudPub)
            );

            // NÚMERO DE RESOLUCIÓN
            formulario.append(
                "numeroResolucionPub",
                datos.numeroResolucionPub
            );

            // FECHA DE RESOLUCIÓN
            formulario.append(
                "fechaResolucionPub",
                datos.fechaResolucionPub
            );

            // ARCHIVO PDF
            formulario.append(
                "archivoPdf",
                datos.archivoPdf,
                datos.archivoPdf.name
            );

            // ENVIAR AL CONTROLADOR SISFRONT
            const respuesta = await fetch(
                URL_ADJUNTAR_PDF,
                {
                    method: "POST",
                    headers: {
                        "RequestVerificationToken": token
                    },
                    credentials: "same-origin",
                    body: formulario
                }
            );

            const contenido = await respuesta.text();

            let resultadoApi = null;

            try {
                resultadoApi = contenido
                    ? JSON.parse(contenido)
                    : null;
            } catch {
                resultadoApi = null;
            }

            if (
                !respuesta.ok ||
                resultadoApi?.exito === false
            ) {
                throw new Error(
                    resultadoApi?.mensaje ||
                    resultadoApi?.message ||
                    contenido ||
                    "No se pudo adjuntar el PDF de la resolución."
                );
            }

            // ACTUALIZAR ESTADO EN LA TABLA SIN RECARGAR
            // ACTUALIZAR TODOS LOS DATOS DE LA SOLICITUD EN LA TABLA
            if (typeof window.actualizarDatosSolicitud === "function") {

                await window.actualizarDatosSolicitud(idSolicitudPub);

            }

            // CONFIRMAR OPERACIÓN
            mostrarToast(
                "success",
                `La resolución oficial N° ${datos.numeroResolucionPub} se adjuntó correctamente. Estado: ATENDIDO.`
            );

        } catch (error) {

            Swal.close();

            console.error(
                "Error al adjuntar el PDF de la resolución:",
                error
            );

            Swal.fire({
                icon: "error",
                title: "Error al adjuntar PDF",
                text: error.message ||
                    "Ocurrió un error al guardar el PDF de la resolución."
            });
        }
    }


    // =====================================================
    // VISUALIZAR PDF OFICIAL DE LA RESOLUCIÓN
    // =====================================================
    // =====================================================
    // VISUALIZAR PDF OFICIAL DE LA RESOLUCIÓN EN MODAL
    // =====================================================

    let urlPdfResolucionActual = null;
    let solicitudPdfEnCurso = 0;
    let numeroResolucionActual = "";

    const modalPdfResolucion = document.getElementById(
        "modalPdfResolucion"
    );

    const visorPdfResolucion = document.getElementById(
        "visorPdfResolucion"
    );

    const cargandoPdfResolucion = document.getElementById(
        "cargandoPdfResolucion"
    );




    const btnDescargarPdfResolucion = document.getElementById(
        "btnDescargarPdfResolucion"
    );

    const btnImprimirPdfResolucion = document.getElementById(
        "btnImprimirPdfResolucion"
    );

    const instanciaModalPdfResolucion =
        modalPdfResolucion && window.bootstrap
            ? window.bootstrap.Modal.getOrCreateInstance(modalPdfResolucion)
            : null;



    // LIMPIAR EL VISOR CUANDO SE CIERRA EL MODAL
    if (modalPdfResolucion) {

        modalPdfResolucion.addEventListener("hidden.bs.modal", () => {

            // Invalidar cualquier consulta que siga en curso.
            solicitudPdfEnCurso++;

            visorPdfResolucion.src = "about:blank";

            visorPdfResolucion.style.display = "none";

            cargandoPdfResolucion.style.display = "block";

            // Liberar la URL temporal del PDF.
            if (urlPdfResolucionActual) {

                URL.revokeObjectURL(urlPdfResolucionActual);

                urlPdfResolucionActual = null;
            }

            btnDescargarPdfResolucion.disabled = true;
            btnImprimirPdfResolucion.disabled = true;
        });
    }


    window.verPdfResolucion = async function (idSolicitudPub, numeroResolucionPub) {

        if (!idSolicitudPub || Number(idSolicitudPub) <= 0) {

            Swal.fire({
                icon: "warning",
                title: "Solicitud no válida",
                text: "No se pudo identificar la solicitud."
            });

            return;
        }

        if (
            !modalPdfResolucion ||
            !visorPdfResolucion ||
            !cargandoPdfResolucion ||
            !instanciaModalPdfResolucion
        ) {

            Swal.fire({
                icon: "error",
                title: "Modal no disponible",
                text: "No se encontró el visor de la resolución firmada."
            });

            return;
        }

        // Identificar esta consulta para evitar respuestas anteriores.
        const numeroConsulta = ++solicitudPdfEnCurso;

        try {
            numeroResolucionActual = numeroResolucionPub || "";

            // Preparar el modal.
            visorPdfResolucion.src = "about:blank";

            visorPdfResolucion.style.display = "none";

            cargandoPdfResolucion.style.display = "block";

            btnDescargarPdfResolucion.disabled = true;
            btnImprimirPdfResolucion.disabled = true;

            // Liberar una URL anterior, si existe.
            if (urlPdfResolucionActual) {

                URL.revokeObjectURL(urlPdfResolucionActual);

                urlPdfResolucionActual = null;
            }

            // Mostrar el modal.
            instanciaModalPdfResolucion.show();

            // Consultar el PDF firmado.
            const respuesta = await fetch(
                `/Publicidad/VerSolicitud/VerPdfResolucion/${encodeURIComponent(idSolicitudPub)}`,
                {
                    method: "GET",
                    credentials: "same-origin",
                    headers: {
                        "Accept": "application/pdf"
                    }
                }
            );

            if (!respuesta.ok) {

                const contenido = await respuesta.text();

                let resultadoApi = null;

                try {
                    resultadoApi = contenido
                        ? JSON.parse(contenido)
                        : null;
                } catch {
                    resultadoApi = null;
                }

                throw new Error(
                    resultadoApi?.mensaje ||
                    resultadoApi?.message ||
                    contenido ||
                    "No se pudo obtener el PDF de la resolución."
                );
            }

            const archivo = await respuesta.blob();

            // Ignorar una respuesta anterior si se inició otra consulta.
            if (numeroConsulta !== solicitudPdfEnCurso) {
                return;
            }

            if (!archivo || archivo.size === 0) {
                throw new Error("El archivo PDF está vacío.");
            }

            if (archivo.type !== "application/pdf") {
                throw new Error("El archivo recibido no es un PDF válido.");
            }

            // Crear URL temporal para visualizar el PDF.
            urlPdfResolucionActual = URL.createObjectURL(archivo);

            // Mostrar el documento dentro del iframe.
            visorPdfResolucion.src =
                urlPdfResolucionActual + "#toolbar=0&navpanes=0&scrollbar=0&view=Fit";

            visorPdfResolucion.style.display = "block";

            cargandoPdfResolucion.style.display = "none";

            btnDescargarPdfResolucion.disabled = false;
            btnImprimirPdfResolucion.disabled = false;

        } catch (error) {

            // No mostrar errores de consultas anteriores.
            if (numeroConsulta !== solicitudPdfEnCurso) {
                return;
            }

            console.error(
                "Error al visualizar el PDF:",
                error
            );

            instanciaModalPdfResolucion.hide();

            Swal.fire({
                icon: "error",
                title: "Error al visualizar",
                text: error.message ||
                    "No se pudo abrir el PDF de la resolución."
            });
        }
    };


    // =====================================================
    // DESCARGAR RESOLUCIÓN FIRMADA
    // =====================================================

    btnDescargarPdfResolucion.addEventListener("click", function () {

        if (!urlPdfResolucionActual) return;

        const numero = String(
            numeroResolucionActual || ""
        ).trim();

        const nombreArchivo = numero
            ? `Resolución firmada N° ${numero}.pdf`
            : "Resolución firmada N°.pdf";

        const enlace = document.createElement("a");

        enlace.href = urlPdfResolucionActual;
        enlace.download = nombreArchivo;

        document.body.appendChild(enlace);
        enlace.click();
        enlace.remove();
    });


    // =====================================================
    // IMPRIMIR RESOLUCIÓN FIRMADA
    // =====================================================

    btnImprimirPdfResolucion.addEventListener("click", function () {

        if (!urlPdfResolucionActual) return;

        const ventanaImpresion = window.open(
            urlPdfResolucionActual,
            "_blank"
        );

        if (!ventanaImpresion) {

            Swal.fire({
                icon: "warning",
                title: "Ventana bloqueada",
                text: "Permita las ventanas emergentes para imprimir la resolución."
            });

            return;
        }

        ventanaImpresion.addEventListener("load", function () {

            ventanaImpresion.focus();
            ventanaImpresion.print();

        });
    });




})();
