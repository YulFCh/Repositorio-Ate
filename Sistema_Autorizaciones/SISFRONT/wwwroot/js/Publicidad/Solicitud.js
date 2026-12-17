
document.addEventListener("DOMContentLoaded", function () {

    let etapaActual = 1;

    const totalEtapas = 3;

    const numeroExpediente =
        document.getElementById("numeroSolicitudExpediente");

    const fechaExpediente =
        document.getElementById("fechaExpediente");

    const ubicacionFisica =
        document.getElementById("ubicacionFisica");

    const descripcionOtros =
        document.getElementById("descripcionUbicacionOtros");

    const contenedorOtros =
        document.getElementById("contenedorUbicacionOtros");

    const contenedorTipologias =
        document.getElementById("contenedorTipologias");

    const tipologia =
        document.getElementById("tipologiaPublicidad");

    const contenedorTipologiaOtros =
        document.getElementById("contenedorTipologiaOtros");

    const descripcionTipologiaOtros =
        document.getElementById("descripcionTipologiaOtros");

    const clasificacionTecnica =
        document.getElementById("clasificacionTecnica");

    const contenedorHorarioFuncionamiento =
        document.getElementById("contenedorHorarioFuncionamiento");

    const horarioFuncionamiento =
        document.getElementById("horarioFuncionamiento");

    const contenedorClasificacionOtros =
        document.getElementById("contenedorClasificacionOtros");

    const descripcionClasificacionOtros =
        document.getElementById("descripcionClasificacionOtros");

    const estructuraMarco =
        document.getElementById("estructuraMarco");

    const contenedorEstructuraOtros =
        document.getElementById("contenedorEstructuraOtros");

    const descripcionEstructuraOtros =
        document.getElementById("descripcionEstructuraOtros");

    const bloqueCamposAdicionales =
        document.getElementById("bloqueCamposAdicionales");

    const materialPredominante =
        document.getElementById("materialPredominante");

    const contenedorMaterialOtros =
        document.getElementById("contenedorMaterialOtros");

    const descripcionMaterialOtros =
        document.getElementById("descripcionMaterialOtros");

    const direccionGeografica =
        document.getElementById("direccionGeografica");

    const zonaUrbana =
        document.getElementById("zonaUrbana");

    const zonificacion =
        document.getElementById("zonificacion");

    const coordenadasPub =
        document.getElementById("coordenadasPub");

    const leyendaPub =
        document.getElementById("leyendaPub");

    const bloqueDimensiones =
        document.getElementById("bloqueDimensiones");

    const medidaBase =
        document.getElementById("medidaBase");

    const medidaAltura =
        document.getElementById("medidaAltura");

    const medidaArea =
        document.getElementById("medidaArea");

    const numeroCaras =
        document.getElementById("numeroCaras");

    // TEMPORALIDAD


    const fechaInicioTemporalidad =
        document.getElementById("fechaInicioTemporalidad");

    const fechaFinalTemporalidad =
        document.getElementById("fechaFinalTemporalidad");

    const numeroDiasTemporalidad =
        document.getElementById("numeroDiasTemporalidad");

    const tipoTemporalidad =
        document.getElementById("tipoTemporalidad");

    const contenedorFechasTemporalidad =
        document.getElementById("contenedorFechasTemporalidad");

    const bloqueLicenciaFuncionamiento =
        document.getElementById("bloqueLicenciaFuncionamiento");

    const bloqueLeyenda =
        document.getElementById("bloqueLeyenda");

    const numeroLicencia =
        document.getElementById("numeroLicencia");

    const anioLicencia =
        document.getElementById("anioLicencia");

    const distritoLicencia =
        document.getElementById("distritoLicencia");

    const bloqueViasLocales =
        document.getElementById("bloqueViasLocales");



    //ETAPA 2

    // =====================================================
    // ETAPA 2: REQUISITOS DEL EXPEDIENTE
    // =====================================================

    const bloqueRequisitosExpediente =
        document.getElementById("bloqueRequisitosExpediente");

    // CONTENEDORES DINÁMICOS
    const contenedorRequisitosBienesPrivado =
        document.getElementById("contenedorRequisitosBienesPrivado");

    const contenedorRequisitosEstructurales =
        document.getElementById("contenedorRequisitosEstructurales");

    const contenedorRequisitosElectricos =
        document.getElementById("contenedorRequisitosElectricos");

    const contenedorRequisitosTemporales =
        document.getElementById("contenedorRequisitosTemporales");

    const contenedorRequisitosViasLocales =
        document.getElementById("contenedorRequisitosViasLocales");

    const contenedorRequisitosEstructuralesViasLocales =
        document.getElementById("contenedorRequisitosEstructuralesViasLocales");

    const contenedorRequisitosElectricosViasLocales =
        document.getElementById("contenedorRequisitosElectricosViasLocales");

    // BLOQUES CONDICIONALES
    const bloqueRequisitosEstructurales =
        document.getElementById("bloqueRequisitosEstructurales");

    const bloqueRequisitosElectricos =
        document.getElementById("bloqueRequisitosElectricos");

    const bloqueRequisitosTemporales =
        document.getElementById("bloqueRequisitosTemporales");

    const bloqueRequisitosEstructuralesViasLocales =
        document.getElementById("bloqueRequisitosEstructuralesViasLocales");

    const bloqueRequisitosElectricosViasLocales =
        document.getElementById("bloqueRequisitosElectricosViasLocales");









    // BOTÓN CONTINUAR DE LA ETAPA 2
    const btnContinuarRequisitos = document.querySelector(
        '#etapa3 button[onclick="avanzarEtapa(3)"]'
    );



    const btnVerMapa =
        document.getElementById("btnVerMapa");

    const bloqueUbicacionGeografica =
        document.getElementById("bloqueUbicacionGeografica");


    const btnImprimirConstanciaSolicitud =
        document.getElementById("btnImprimirConstanciaSolicitud");

    if (btnImprimirConstanciaSolicitud) {
        btnImprimirConstanciaSolicitud.addEventListener("click", function () {
            window.print();
        });
    }



    // CONTROLAR ENLACE DEL MAPA


    // MOSTRAR MAPA EN VENTANA MODAL

    // MOSTRAR UBICACIÓN PREDEFINIDA EN GOOGLE MAPS
    // MOSTRAR GOOGLE MAPS DENTRO DEL MODAL

    const iframeMapa =
        document.getElementById("iframeMapa");

    if (btnVerMapa && iframeMapa) {

        btnVerMapa.addEventListener("click", function () {

            const urlMapa =


                "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62433.064777584485!2d-76.9309904128758!3d-12.038939528375593!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x9105c3d12afa9c23%3A0x8a9da7f852624412!2sAte!5e0!3m2!1ses-419!2spe!4v1794952290884!5m2!1ses-419!2spe";

            iframeMapa.src = urlMapa;

        });

    }





    const btnContinuarEtapa2 =
        document.getElementById("btnContinuarEtapa2");




    // =====================================================
    // CARGAR REQUISITOS DESDE EL CATÁLOGO
    // =====================================================

    async function cargarRequisitosCatalogo() {

        try {

            const response = await fetch(
                "/Publicidad/ListarRequisitos",
                {
                    method: "GET",
                    headers: {
                        "Accept": "application/json"
                    },
                    credentials: "same-origin"
                }
            );

            const respuesta = await response.json();

            if (!response.ok || !respuesta.exito) {

                throw new Error(
                    respuesta.mensaje ||
                    "No se pudo obtener el catálogo de requisitos."
                );
            }

            if (!Array.isArray(respuesta.data)) {

                throw new Error(
                    "La respuesta del catálogo no contiene una lista válida."
                );
            }

            // RELACIONAR CADA GRUPO CON SU CONTENEDOR
            const contenedores = {
                "BIENES_DOMINIO_PRIVADO":
                    contenedorRequisitosBienesPrivado,

                "REQUISITOS_TECNICOS_ESTRUCTURALES":
                    contenedorRequisitosEstructurales,

                "REQUISITOS_TECNICOS_ELECTRICOS":
                    contenedorRequisitosElectricos,

                "REQUISITOS_TEMPORALES":
                    contenedorRequisitosTemporales,

                "VIAS_LOCALES":
                    contenedorRequisitosViasLocales,

                "VIAS_LOCALES_ESTRUCTURALES":
                    contenedorRequisitosEstructuralesViasLocales,

                "VIAS_LOCALES_ELECTRICOS":
                    contenedorRequisitosElectricosViasLocales
            };

            // LIMPIAR CONTENEDORES
            Object.values(contenedores).forEach(contenedor => {
                if (contenedor) {
                    contenedor.replaceChildren();
                }
            });

            // GENERAR CHECKBOXES
            respuesta.data.forEach(requisito => {

                const grupo = requisito.grupoRequisitoPub;
                const codigo = requisito.codigoRequisitoPub;
                const descripcion = requisito.descripcionRequisitoPub;

                const contenedor = contenedores[grupo];

                if (!contenedor || !codigo || !descripcion) {
                    console.warn(
                        "Requisito omitido por datos incompletos:",
                        requisito
                    );
                    return;
                }

                // CONTENEDOR DEL CHECKBOX
                const div = document.createElement("div");
                div.className = "form-check mb-3";

                // CHECKBOX
                const checkbox = document.createElement("input");

                checkbox.type = "checkbox";
                checkbox.className = "form-check-input";
                checkbox.id = `requisito_${grupo}_${codigo}`;
                checkbox.value = codigo;
                checkbox.dataset.grupo = grupo;

                // ETIQUETA
                const label = document.createElement("label");

                label.className = "form-check-label";
                label.htmlFor = checkbox.id;
                label.textContent = descripcion;

                div.appendChild(checkbox);
                div.appendChild(label);

                contenedor.appendChild(div);

            });

            console.log(
                "Catálogo de requisitos cargado correctamente:",
                respuesta.data.length
            );

        } catch (error) {

            console.error(
                "Error al cargar el catálogo de requisitos:",
                error
            );

            mostrarMensajeSolicitante(
                error.message || "No se pudo cargar el catálogo de requisitos.",
                "error"
            );

            throw error;
        }
    }



    // MOSTRAR U OCULTAR ETAPAS
    function mostrarEtapa(numero) {

        // El expediente permanece siempre visible.
        document.querySelectorAll(".etapa-solicitud")
            .forEach(etapa => etapa.classList.add("d-none"));

        document.getElementById(`etapa${numero}`)
            .classList.remove("d-none");

        etapaActual = numero;

        const etapaProgreso = numero - 1;

        document.getElementById("numeroEtapa").textContent =
            `${etapaProgreso} de ${totalEtapas}`;

        // ACTUALIZAR INDICADOR VISUAL
        actualizarIndicador(etapaProgreso);

        const titulos = [
            "",
            "",
            "ETAPA 1: DETALLES DEL ELEMENTO DE PUBLICIDAD EXTERIOR",
            "ETAPA 2: REQUISITOS PRESENTADOS EN EL EXPEDIENTE",
            "ETAPA 3: REVISIÓN DE INFORMACIÓN"
        ];

        document.getElementById("textoEtapa").textContent =
            titulos[numero];

        if (numero === 4) {
            generarResumen();
        }

    }




    // =====================================================
    // BÚSQUEDA DEL SOLICITANTE PARA REGISTRAR SOLICITUD
    // =====================================================

    const btnBuscarSolicitante =
        document.getElementById("btnBuscarSolicitante");

    const buscarSolicitanteDni =
        document.getElementById("buscarSolicitanteDni");

    const buscarSolicitanteRuc =
        document.getElementById("buscarSolicitanteRuc");

    const idSolicitanteSeleccionado =
        document.getElementById("idSolicitanteSeleccionado");

    const resultadoBusquedaSolicitante =
        document.getElementById("resultadoBusquedaSolicitante");


    // Mostrar mensajes sin depender de funciones de otros archivos
    function mostrarMensajeSolicitante(mensaje, tipo = "info") {

        const Toast = Swal.mixin({
            toast: true,
            position: "top-end",
            showConfirmButton: false,
            timer: 3000,
            timerProgressBar: true
        });

        return Toast.fire({
            icon: tipo,
            title: mensaje
        });
    }


    // Limpiar los datos mostrados
    function limpiarResultadoSolicitante() {

        idSolicitanteSeleccionado.value = "";

        resultadoBusquedaSolicitante.classList.add("d-none");

        document.getElementById("resultadoTipoPersona").textContent = "";
        document.getElementById("resultadoNombreSolicitante").textContent = "";
        document.getElementById("resultadoDniSolicitante").textContent = "";
        document.getElementById("resultadoRucSolicitante").textContent = "";
        document.getElementById("resultadoTelefonoSolicitante").textContent = "";
        document.getElementById("resultadoDireccionSolicitante").textContent = "";
        document.getElementById("resultadoEmpresaSolicitante").textContent = "";
    }


    // Buscar solicitante
    async function buscarSolicitante() {

        const dni = buscarSolicitanteDni.value.trim();
        const ruc = buscarSolicitanteRuc.value.trim();

        if (!dni && !ruc) {

            mostrarMensajeSolicitante(
                "Ingrese un DNI/CE o un RUC para buscar al solicitante.",
                "warning"
            );

            return;
        }

        if (dni && ruc) {

            mostrarMensajeSolicitante(
                "Ingrese solamente DNI/CE o RUC, no ambos.",
                "warning"
            );

            return;
        }

        limpiarResultadoSolicitante();

        const parametros = new URLSearchParams();

        if (dni) parametros.append("dni", dni);
        if (ruc) parametros.append("ruc", ruc);

        try {

            btnBuscarSolicitante.disabled = true;

            btnBuscarSolicitante.dataset.textoOriginal =
                btnBuscarSolicitante.innerHTML;

            btnBuscarSolicitante.innerHTML =
                '<span class="spinner-border spinner-border-sm me-1"></span> Buscando...';


            // Consultar el endpoint MVC
            const response = await fetch(
                `/Publicidad/BuscarRegistros?${parametros.toString()}`,
                {
                    method: "GET",
                    headers: {
                        "Accept": "application/json"
                    },
                    credentials: "same-origin"
                }
            );

            const respuesta = await response.json();

            if (!response.ok) {

                throw new Error(
                    respuesta.mensaje ||
                    "No se pudo realizar la búsqueda del solicitante."
                );

            }


            // Admitir respuesta como array o como objeto con propiedad data
            const registros = Array.isArray(respuesta)
                ? respuesta
                : Array.isArray(respuesta.data)
                    ? respuesta.data
                    : [];


            if (registros.length === 0) {

                mostrarMensajeSolicitante(
                    respuesta.mensaje ||
                    "No se encontró ningún solicitante con el documento ingresado.",
                    "warning"
                );

                return;
            }


            // Tomar el primer registro encontrado
            const persona = registros[0];


            if (!persona.idSolicitante) {

                mostrarMensajeSolicitante(
                    "El registro encontrado no contiene el identificador del solicitante.",
                    "error"
                );

                return;
            }


            // Guardar el identificador del solicitante
            idSolicitanteSeleccionado.value = persona.idSolicitante;


            // Determinar si es persona natural o jurídica
            // Determinar si es persona natural o jurídica
            const tipoPersona = persona.tipo_persona || "";

            const esPersonaJuridica =
                tipoPersona.toUpperCase().includes("JURÍDICA");

            // El nombre siempre corresponde a la persona encontrada
            const nombreMostrar = persona.nombre || "";

            // La razón social solamente corresponde a personas jurídicas
            const empresaMostrar = esPersonaJuridica
                ? (persona.empresa_denominacion || "")
                : "";


            // Mostrar información encontrada
            document.getElementById("resultadoTipoPersona").textContent =
                tipoPersona;

            document.getElementById("resultadoNombreSolicitante").textContent =
                nombreMostrar;

            // Mostrar empresa solamente cuando sea persona jurídica
            const contenedorEmpresaSolicitante =
                document.getElementById("contenedorEmpresaSolicitante");

            document.getElementById("resultadoEmpresaSolicitante").textContent =
                empresaMostrar;

            contenedorEmpresaSolicitante.classList.toggle(
                "d-none",
                !esPersonaJuridica
            );

            document.getElementById("resultadoDniSolicitante").textContent =
                persona.nrodni || "-";

            document.getElementById("resultadoRucSolicitante").textContent =
                persona.nroruc || "-";

            document.getElementById("resultadoTelefonoSolicitante").textContent =
                persona.telefono || "-";

            document.getElementById("resultadoCorreoSolicitante").textContent =
                persona.correo || "-";

            document.getElementById("resultadoDireccionSolicitante").textContent =
                persona.direccion || "-";


            resultadoBusquedaSolicitante.classList.remove("d-none");


            mostrarMensajeSolicitante(
                "Solicitante encontrado correctamente.",
                "success"
            );


        } catch (error) {

            console.error("Error al buscar solicitante:", error);

            mostrarMensajeSolicitante(
                error.message || "No se pudo realizar la búsqueda del solicitante.",
                "error"
            );

        } finally {

            btnBuscarSolicitante.disabled = false;

            btnBuscarSolicitante.innerHTML =
                btnBuscarSolicitante.dataset.textoOriginal ||
                '<i class="bi bi-search me-1"></i> Buscar';

        }

    }


    // Evento del botón Buscar
    if (btnBuscarSolicitante) {

        btnBuscarSolicitante.addEventListener(
            "click",
            buscarSolicitante
        );

    }


    // Si cambia el DNI, limpiar el RUC y el resultado anterior
    if (buscarSolicitanteDni) {

        buscarSolicitanteDni.addEventListener("input", function () {

            buscarSolicitanteRuc.value = "";

            limpiarResultadoSolicitante();

        });

    }


    // Si cambia el RUC, limpiar el DNI y el resultado anterior
    if (buscarSolicitanteRuc) {

        buscarSolicitanteRuc.addEventListener("input", function () {

            buscarSolicitanteDni.value = "";

            limpiarResultadoSolicitante();

        });

    }

    // FIN: BÚSQUEDA DEL SOLICITANTE



    // ACTUALIZAR INDICADOR DE PROGRESO
    function actualizarIndicador(etapaActual) {

        for (let i = 1; i <= totalEtapas; i++) {

            const paso = document.getElementById(`paso${i}`);
            const circulo = document.getElementById(`circuloPaso${i}`);

            paso.classList.remove("actual", "completado");

            if (i < etapaActual) {

                // ETAPA COMPLETADA
                paso.classList.add("completado");

                circulo.innerHTML = `
    <svg xmlns="http://www.w3.org/2000/svg"
         width="20"
         height="20"
         viewBox="0 0 16 16"
         fill="none">
        <path d="M3 8.5L6.2 11.5L13 4.5"
              stroke="white"
              stroke-width="2"
              stroke-linecap="round"
              stroke-linejoin="round"/>
    </svg>
`;

            } else if (i === etapaActual) {

                // ETAPA ACTUAL
                paso.classList.add("actual");

                circulo.textContent = i;

            } else {

                // ETAPA PENDIENTE
                circulo.textContent = i;

            }

        }

    }

    // VALIDAR CAMPOS OBLIGATORIOS
    function validarCampos(contenedor) {

        const campos = contenedor.querySelectorAll(
            "input[required], select[required], textarea[required]"
        );

        let valido = true;

        campos.forEach(campo => {

            if (!campo.checkValidity()) {

                campo.reportValidity();
                valido = false;

            }

        });

        return valido;

    }


    function controlarTemporalidad() {

        const esTemporal = tipoTemporalidad.value === "TEMPORAL";

        contenedorFechasTemporalidad.classList.toggle(
            "d-none",
            !esTemporal
        );

        // Las fechas solamente son obligatorias cuando es temporal
        fechaInicioTemporalidad.required = esTemporal;
        fechaFinalTemporalidad.required = esTemporal;

        // Si selecciona indefinido, limpiar las fechas
        if (!esTemporal) {
            fechaInicioTemporalidad.value = "";
            fechaFinalTemporalidad.value = "";
            numeroDiasTemporalidad.value = "";
        }

        actualizarContinuar();
    }


    function calcularDiasTemporalidad() {

        const fechaInicio = fechaInicioTemporalidad.value;
        const fechaFinal = fechaFinalTemporalidad.value;

        if (!fechaInicio || !fechaFinal || fechaFinal < fechaInicio) {
            numeroDiasTemporalidad.value = "";
            return;
        }

        const inicio = new Date(fechaInicio + "T00:00:00");
        const final = new Date(fechaFinal + "T00:00:00");

        const diferencia = final.getTime() - inicio.getTime();

        const dias = Math.floor(diferencia / (1000 * 60 * 60 * 24)) + 1;

        numeroDiasTemporalidad.value = dias;
    }

    function calcularArea() {

        const base = Number(medidaBase.value);
        const altura = Number(medidaAltura.value);

        if (
            medidaBase.value === "" ||
            medidaAltura.value === "" ||
            base <= 0 ||
            altura <= 0
        ) {
            medidaArea.value = "";
            return;
        }

        const area = base * altura;

        medidaArea.value = area.toFixed(2);
    }


    function controlarHorarioFuncionamiento() {

        const requiereHorario =
            ["ILUMINADO", "LUMINOSO", "ESPECIAL"].includes(
                clasificacionTecnica.value
            ) &&
            [
                "PANEL MONUMENTAL",
                "PANEL MONUMENTAL UNIPOLAR"
            ].includes(tipologia.value);

        contenedorHorarioFuncionamiento.classList.toggle(
            "d-none",
            !requiereHorario
        );

        horarioFuncionamiento.required = requiereHorario;

        if (!requiereHorario) {
            horarioFuncionamiento.value = "";
        }

        actualizarContinuar();
    }



    function controlarRequisitosEstructurales() {

        const tipologiasRequierenRequisitos = [
            "TÓTEM",
            "PANEL SIMPLE",
            "PANEL MONUMENTAL",
            "PANEL MONUMENTAL UNIPOLAR",
            "CARTELERA O VALLAS",
            "PLANCHETA PUBLICITARIA"
        ];

        const mostrar = tipologiasRequierenRequisitos.includes(
            tipologia.value
        );

        bloqueRequisitosEstructurales.classList.toggle(
            "d-none",
            !mostrar
        );

        // ACTUALIZAR VALIDACIÓN DE LOS CHECKLISTS
        validarRequisitosExpediente();
    }

    function controlarRequisitosTemporales() {

        const tipologiasTemporales = [
            "AFICHE",
            "BANDEROLA DE CAMPAÑA",
            "BANDEROLA DE EVENTO TEMPORAL",
        ];

        const mostrar = tipologiasTemporales.includes(
            tipologia.value
        );

        bloqueRequisitosTemporales.classList.toggle(
            "d-none",
            !mostrar
        );

        validarRequisitosExpediente();
    }
    // VALIDAR CHECKLISTS DE REQUISITOS
    // VALIDAR LOS TRES CHECKLISTS



    function validarRequisitosExpediente() {

        // BIENES DE DOMINIO PRIVADO
        const principalSeleccionado =
            contenedorRequisitosBienesPrivado.querySelector(
                'input[type="checkbox"]:checked'
            ) !== null;

        // ESTRUCTURALES
        const estructuralesVisibles =
            !bloqueRequisitosEstructurales.classList.contains("d-none");

        const estructuralSeleccionado =
            contenedorRequisitosEstructurales.querySelector(
                'input[type="checkbox"]:checked'
            ) !== null;

        // ELÉCTRICOS
        const electricosVisibles =
            !bloqueRequisitosElectricos.classList.contains("d-none");

        const electricoSeleccionado =
            contenedorRequisitosElectricos.querySelector(
                'input[type="checkbox"]:checked'
            ) !== null;

        // TEMPORALES
        const temporalesVisibles =
            !bloqueRequisitosTemporales.classList.contains("d-none");

        const temporalSeleccionado =
            contenedorRequisitosTemporales.querySelector(
                'input[type="checkbox"]:checked'
            ) !== null;

        // VÍAS LOCALES
        // VÍAS LOCALES
        const esVialLocal =
            ubicacionFisica.value.trim().toUpperCase() === "VÍA LOCAL";

        const viasLocalesSeleccionado =
            contenedorRequisitosViasLocales.querySelector(
                'input[type="checkbox"]:checked'
            ) !== null;

        // ESTRUCTURALES DE VÍAS LOCALES
        const estructuralesViasLocalesVisibles =
            !bloqueRequisitosEstructuralesViasLocales.classList.contains("d-none");

        const estructuralViasLocalesSeleccionado =
            contenedorRequisitosEstructuralesViasLocales.querySelector(
                'input[type="checkbox"]:checked'
            ) !== null;

        // ELÉCTRICOS DE VÍAS LOCALES
        const electricosViasLocalesVisibles =
            !bloqueRequisitosElectricosViasLocales.classList.contains("d-none");

        const electricoViasLocalesSeleccionado =
            contenedorRequisitosElectricosViasLocales.querySelector(
                'input[type="checkbox"]:checked'
            ) !== null;

        // VALIDACIÓN GENERAL
        const requisitosValidos =
            principalSeleccionado &&
            (!estructuralesVisibles || estructuralSeleccionado) &&
            (!electricosVisibles || electricoSeleccionado) &&
            (!temporalesVisibles || temporalSeleccionado) &&
            (!esVialLocal || viasLocalesSeleccionado) &&
            (!estructuralesViasLocalesVisibles ||
                estructuralViasLocalesSeleccionado) &&
            (!electricosViasLocalesVisibles ||
                electricoViasLocalesSeleccionado);

        btnContinuarRequisitos.disabled = !requisitosValidos;
    }




    // CONTROLAR REQUISITOS TÉCNICOS ELÉCTRICOS
    function controlarRequisitosElectricos() {

        const clasificacionesElectricas = [
            "LUMINOSO",
            "ILUMINADO",
            "ESPECIAL"
        ];

        const mostrar = clasificacionesElectricas.includes(
            clasificacionTecnica.value
        );

        bloqueRequisitosElectricos.classList.toggle(
            "d-none",
            !mostrar
        );

        validarRequisitosExpediente();
    }


    function controlarViasLocales() {

        // REQUISITOS GENERALES DE BIENES DE DOMINIO PRIVADO
        const generalSeleccionado =
            contenedorRequisitosBienesPrivado.querySelector(
                'input[type="checkbox"]:checked'
            ) !== null;

        // BLOQUES ADICIONALES
        const bloquesAdicionales = [
            bloqueRequisitosEstructurales,
            bloqueRequisitosElectricos,
            bloqueRequisitosTemporales
        ];

        let adicionalesSeleccionados = true;

        bloquesAdicionales.forEach(bloque => {

            if (!bloque.classList.contains("d-none")) {

                const algunoSeleccionado =
                    bloque.querySelector(
                        'input[type="checkbox"]:checked'
                    ) !== null;

                if (!algunoSeleccionado) {
                    adicionalesSeleccionados = false;
                }
            }
        });

        // MOSTRAR U OCULTAR VÍAS LOCALES
        const mostrar =
            generalSeleccionado &&
            adicionalesSeleccionados;

        bloqueViasLocales.classList.toggle("d-none", !mostrar);
    }



    // =====================================================
    // EVENTOS DE CHECKBOXES DINÁMICOS
    // =====================================================

    bloqueRequisitosExpediente.addEventListener("change", function (event) {

        if (event.target.matches('input[type="checkbox"]')) {

            controlarViasLocales();

            validarRequisitosExpediente();

        }

    });






    function controlarRequisitosEstructuralesViasLocales() {

        const tipologiasEstructuralesViasLocales = [
            "TÓTEM",
            "PANEL SIMPLE",
            "PANEL MONUMENTAL",
            "PANEL MONUMENTAL UNIPOLAR",
            "PLANCHETA PUBLICITARIA"
        ];

        const mostrar = tipologiasEstructuralesViasLocales.includes(
            tipologia.value
        );

        bloqueRequisitosEstructuralesViasLocales.classList.toggle(
            "d-none",
            !mostrar
        );

        validarRequisitosExpediente();
    }


    function controlarRequisitosElectricosViasLocales() {

        const clasificacionesElectricas = [
            "LUMINOSO",
            "ILUMINADO",
            "ESPECIAL"
        ];

        const mostrar = clasificacionesElectricas.includes(
            clasificacionTecnica.value
        );

        bloqueRequisitosElectricosViasLocales.classList.toggle(
            "d-none",
            !mostrar
        );

        validarRequisitosExpediente();
    }

    clasificacionTecnica.addEventListener(
        "change",
        controlarRequisitosElectricosViasLocales
    );






    tipologia.addEventListener(
        "change",
        controlarRequisitosEstructuralesViasLocales
    );



    // AVANZAR DE ETAPA
    window.avanzarEtapa = function (numero) {

        const seccion = document.getElementById(`etapa${numero}`);

        if (!validarCampos(seccion)) {
            return;
        }

        if (numero === 2 && !validarUbicacion()) {
            return;
        }

        mostrarEtapa(numero + 1);

    };


    // RETROCEDER DE ETAPA
    window.retrocederEtapa = function (numero) {

        mostrarEtapa(numero - 1);

    };


    // CONTROLAR UBICACIÓN FÍSICA
    function validarUbicacion() {

        if (!ubicacionFisica.value) {
            ubicacionFisica.reportValidity();
            return false;
        }

        if (ubicacionFisica.value === "OTROS") {

            if (!descripcionOtros.value.trim()) {

                descripcionOtros.setCustomValidity(
                    "Debe especificar la ubicación."
                );

                descripcionOtros.reportValidity();
                return false;

            }

            descripcionOtros.setCustomValidity("");

        }

        if (!tipologia.value) {

            tipologia.reportValidity();
            return false;

        }

        if (tipologia.value === "OTROS") {

            if (!descripcionTipologiaOtros.value.trim()) {

                descripcionTipologiaOtros.setCustomValidity(
                    "Debe especificar otra tipología."
                );

                descripcionTipologiaOtros.reportValidity();
                return false;

            }

            descripcionTipologiaOtros.setCustomValidity("");

        }

        if (!clasificacionTecnica.value) {
            clasificacionTecnica.reportValidity();
            return false;
        }

        if (clasificacionTecnica.value === "OTROS") {

            if (!descripcionClasificacionOtros.value.trim()) {

                descripcionClasificacionOtros.setCustomValidity(
                    "Debe especificar otra clasificación técnica."
                );

                descripcionClasificacionOtros.reportValidity();
                return false;

            }

            descripcionClasificacionOtros.setCustomValidity("");

        }

        if (!estructuraMarco.value) {
            estructuraMarco.reportValidity();
            return false;
        }

        if (estructuraMarco.value === "OTROS") {

            if (!descripcionEstructuraOtros.value.trim()) {

                descripcionEstructuraOtros.setCustomValidity(
                    "Debe especificar otra estructura."
                );

                descripcionEstructuraOtros.reportValidity();
                return false;

            }

            descripcionEstructuraOtros.setCustomValidity("");

        }


        if (!materialPredominante.value) {
            materialPredominante.reportValidity();
            return false;
        }

        if (materialPredominante.value === "OTROS") {

            if (!descripcionMaterialOtros.value.trim()) {

                descripcionMaterialOtros.setCustomValidity(
                    "Debe especificar otro material."
                );

                descripcionMaterialOtros.reportValidity();
                return false;

            }

            descripcionMaterialOtros.setCustomValidity("");

        }

        if (!direccionGeografica.value.trim()) {
            direccionGeografica.reportValidity();
            return false;
        }

        if (!zonaUrbana.value.trim()) {
            zonaUrbana.reportValidity();
            return false;
        }

        if (!zonificacion.value.trim()) {
            zonificacion.reportValidity();
            return false;
        }

        if (!medidaBase.value || Number(medidaBase.value) <= 0) {
            medidaBase.reportValidity();
            return false;
        }

        if (!medidaAltura.value || Number(medidaAltura.value) <= 0) {
            medidaAltura.reportValidity();
            return false;
        }

        if (!numeroCaras.value || Number(numeroCaras.value) < 1 ||
            !Number.isInteger(Number(numeroCaras.value))) {
            numeroCaras.reportValidity();
            return false;
        }











        return true;

    }


    // MOSTRAR CAMPO OTROS
    ubicacionFisica.addEventListener("change", function () {

        const esOtros = ubicacionFisica.value === "OTROS";

        contenedorOtros.classList.toggle("d-none", !esOtros);

        if (!esOtros) {
            descripcionOtros.value = "";
            descripcionOtros.setCustomValidity("");
        }

        actualizarContinuar();
        validarRequisitosExpediente();

    });




    tipologia.addEventListener("change", function () {

        const esOtros = this.value === "OTROS";

        contenedorTipologiaOtros.classList.toggle(
            "d-none",
            !esOtros
        );

        descripcionTipologiaOtros.required = esOtros;

        if (!esOtros) {
            descripcionTipologiaOtros.value = "";
            descripcionTipologiaOtros.setCustomValidity("");
        }

        controlarRequisitosEstructurales();

        actualizarContinuar();

    });

    clasificacionTecnica.addEventListener("change", function () {

        const esOtros = this.value === "OTROS";

        contenedorClasificacionOtros.classList.toggle(
            "d-none",
            !esOtros
        );

        descripcionClasificacionOtros.required = esOtros;

        if (!esOtros) {
            descripcionClasificacionOtros.value = "";
            descripcionClasificacionOtros.setCustomValidity("");
        }

        actualizarContinuar();
    });

    // CONTROLAR ESTRUCTURA O MARCO
    estructuraMarco.addEventListener("change", function () {

        const esOtros = this.value === "OTROS";

        contenedorEstructuraOtros.classList.toggle(
            "d-none",
            !esOtros
        );

        descripcionEstructuraOtros.required = esOtros;

        if (!esOtros) {
            descripcionEstructuraOtros.value = "";
            descripcionEstructuraOtros.setCustomValidity("");
        }

        actualizarContinuar();

    });

    // CONTROLAR MATERIAL PREDOMINANTE
    materialPredominante.addEventListener("change", function () {

        const esOtros = this.value === "OTROS";

        contenedorMaterialOtros.classList.toggle(
            "d-none",
            !esOtros
        );

        descripcionMaterialOtros.required = esOtros;

        if (!esOtros) {
            descripcionMaterialOtros.value = "";
            descripcionMaterialOtros.setCustomValidity("");
        }

        actualizarContinuar();

    });


    descripcionMaterialOtros.addEventListener("input", function () {

        this.setCustomValidity("");

        actualizarContinuar();

    });


    // ACTUALIZAR VALIDACIÓN DE UBICACIÓN GEOGRÁFICA

    direccionGeografica.addEventListener("input", actualizarContinuar);
    zonaUrbana.addEventListener("input", actualizarContinuar);
    zonificacion.addEventListener("input", actualizarContinuar);
    leyendaPub.addEventListener("input", actualizarContinuar);

    medidaBase.addEventListener("input", function () {
        calcularArea();
        actualizarContinuar();
        controlarBloquesCampos();
    });

    medidaAltura.addEventListener("input", function () {
        calcularArea();
        actualizarContinuar();
        controlarBloquesCampos();
    });

    numeroCaras.addEventListener("input", function () {
        actualizarContinuar();
        controlarBloquesCampos();
    });



    tipoTemporalidad.addEventListener(
        "change",
        controlarTemporalidad
    );

    fechaInicioTemporalidad.addEventListener("change", function () {
        calcularDiasTemporalidad();
        actualizarContinuar();
    });

    fechaFinalTemporalidad.addEventListener("change", function () {
        calcularDiasTemporalidad();
        actualizarContinuar();
    });

    clasificacionTecnica.addEventListener(
        "change",
        function () {

            controlarHorarioFuncionamiento();

            controlarBloquesCampos();
        }
    );

    horarioFuncionamiento.addEventListener(
        "input",
        actualizarContinuar
    );








    descripcionEstructuraOtros.addEventListener("input", function () {

        this.setCustomValidity("");

        actualizarContinuar();

    });

    descripcionClasificacionOtros.addEventListener("input", function () {
        this.setCustomValidity("");
        actualizarContinuar();
    });

    // VALIDAR DESCRIPCIÓN DE OTRA TIPOLOGÍA
    descripcionTipologiaOtros.addEventListener("input", function () {

        this.setCustomValidity("");

        actualizarContinuar();

    });

    // VALIDAR DESCRIPCIÓN OTROS
    descripcionOtros.addEventListener("input", function () {

        this.setCustomValidity("");

        actualizarContinuar();

    });


    // ACTUALIZAR BOTÓN CONTINUAR
    tipologia.addEventListener("change", actualizarContinuar);

    function actualizarContinuar() {

        controlarBloquesCampos();

        const ubicacionValida =
            ubicacionFisica.value !== "" &&
            (
                ubicacionFisica.value !== "OTROS" ||
                descripcionOtros.value.trim() !== ""
            );

        const tipologiaValida =
            tipologia.value !== "" &&
            (
                tipologia.value !== "OTROS" ||
                descripcionTipologiaOtros.value.trim() !== ""
            );

        const clasificacionValida =
            clasificacionTecnica.value !== "" &&
            (
                clasificacionTecnica.value !== "OTROS" ||
                descripcionClasificacionOtros.value.trim() !== ""
            );

        const estructuraValida =
            estructuraMarco.value !== "" &&
            (
                estructuraMarco.value !== "OTROS" ||
                descripcionEstructuraOtros.value.trim() !== ""
            );

        const materialValido =
            materialPredominante.value !== "" &&
            (
                materialPredominante.value !== "OTROS" ||
                descripcionMaterialOtros.value.trim() !== ""
            );

        const ubicacionGeograficaValida =
            direccionGeografica.value.trim() !== "" &&
            zonaUrbana.value.trim() !== "" &&
            zonificacion.value.trim() !== "";

        const leyendaValida =
            !leyendaPub.required ||
            leyendaPub.value.trim() !== "";

        const dimensionesValidas =
            Number(medidaBase.value) > 0 &&
            Number(medidaAltura.value) > 0 &&
            Number.isInteger(Number(numeroCaras.value)) &&
            Number(numeroCaras.value) >= 1;


        const temporalidadValida =
            tipoTemporalidad.value === "INDEFINIDO" ||
            (
                tipoTemporalidad.value === "TEMPORAL" &&
                fechaInicioTemporalidad.value !== "" &&
                fechaFinalTemporalidad.value !== "" &&
                fechaFinalTemporalidad.value >= fechaInicioTemporalidad.value
            );


        const requiereHorario =
            ["ILUMINADO", "LUMINOSO", "ESPECIAL"].includes(
                clasificacionTecnica.value
            ) &&
            [
                "PANEL MONUMENTAL",
                "PANEL MONUMENTAL UNIPOLAR"
            ].includes(tipologia.value);

        const horarioFuncionamientoValido =
            !requiereHorario ||
            horarioFuncionamiento.value.trim() !== "";






        const todosLosCamposValidos =
            ubicacionValida &&
            tipologiaValida &&
            clasificacionValida &&
            estructuraValida &&
            materialValido &&
            ubicacionGeograficaValida && leyendaValida && dimensionesValidas && temporalidadValida && horarioFuncionamientoValido;

        btnContinuarEtapa2.disabled = !todosLosCamposValidos;


    }

    // CONTROLAR VISIBILIDAD DEL SEGUNDO BLOQUE

    // CONTROLAR VISIBILIDAD DE LOS BLOQUES
    function controlarBloquesCampos() {

        const ubicacionCompleta =
            ubicacionFisica.value !== "" &&
            (
                ubicacionFisica.value !== "OTROS" ||
                descripcionOtros.value.trim() !== ""
            );

        const tipologiaCompleta =
            tipologia.value !== "" &&
            (
                tipologia.value !== "OTROS" ||
                descripcionTipologiaOtros.value.trim() !== ""
            );

        const clasificacionCompleta =
            clasificacionTecnica.value !== "" &&
            (
                clasificacionTecnica.value !== "OTROS" ||
                descripcionClasificacionOtros.value.trim() !== ""
            );

        // PRIMER BLOQUE COMPLETO
        const primerBloqueCompleto =
            ubicacionCompleta &&
            tipologiaCompleta &&
            clasificacionCompleta;

        bloqueCamposAdicionales.classList.toggle(
            "d-none",
            !primerBloqueCompleto
        );

        const estructuraCompleta =
            estructuraMarco.value !== "" &&
            (
                estructuraMarco.value !== "OTROS" ||
                descripcionEstructuraOtros.value.trim() !== ""
            );

        const materialCompleto =
            materialPredominante.value !== "" &&
            (
                materialPredominante.value !== "OTROS" ||
                descripcionMaterialOtros.value.trim() !== ""
            );

        // SEGUNDO BLOQUE COMPLETO
        const segundoBloqueCompleto =
            primerBloqueCompleto &&
            estructuraCompleta &&
            materialCompleto;

        bloqueUbicacionGeografica.classList.toggle(
            "d-none",
            !segundoBloqueCompleto
        );


        // CONTROLAR CUARTO BLOQUE: DIMENSIONES

        const ubicacionGeograficaCompleta =
            direccionGeografica.value.trim() !== "" &&
            zonaUrbana.value.trim() !== "" &&
            zonificacion.value.trim() !== "";

        const tercerBloqueCompleto =
            segundoBloqueCompleto &&
            ubicacionGeograficaCompleta;

        bloqueDimensiones.classList.toggle(
            "d-none",
            !tercerBloqueCompleto
        );


        // Verificar que las dimensiones estén completas
        const dimensionesCompletas =
            Number(medidaBase.value) > 0 &&
            Number(medidaAltura.value) > 0 &&
            Number.isInteger(Number(numeroCaras.value)) &&
            Number(numeroCaras.value) >= 1;

        // Mostrar temporalidad únicamente cuando las dimensiones estén completas
        bloqueTemporalidad.classList.toggle(
            "d-none",
            !(tercerBloqueCompleto && dimensionesCompletas)
        );


        const temporalidadCompleta =
            tipoTemporalidad.value === "INDEFINIDO" ||
            (
                tipoTemporalidad.value === "TEMPORAL" &&
                fechaInicioTemporalidad.value !== "" &&
                fechaFinalTemporalidad.value !== "" &&
                fechaFinalTemporalidad.value >= fechaInicioTemporalidad.value
            );

        // VALIDAR SI LA CLASIFICACIÓN Y TIPOLOGÍA NECESITAN HORARIO
        const requiereHorario =
            ["ILUMINADO", "LUMINOSO", "ESPECIAL"].includes(
                clasificacionTecnica.value
            ) &&
            [
                "PANEL MONUMENTAL",
                "PANEL MONUMENTAL UNIPOLAR"
            ].includes(tipologia.value);

        // MOSTRAR HORARIO SOLO DESPUÉS DE COMPLETAR TEMPORALIDAD
        const mostrarHorario =
            tercerBloqueCompleto &&
            dimensionesCompletas &&
            temporalidadCompleta &&
            requiereHorario;

        contenedorHorarioFuncionamiento.classList.toggle(
            "d-none",
            !mostrarHorario
        );

        // EL HORARIO ES OBLIGATORIO SOLO CUANDO SE MUESTRA
        horarioFuncionamiento.required = mostrarHorario;

        if (!mostrarHorario) {
            horarioFuncionamiento.value = "";
        }

        // MOSTRAR LICENCIA DEBAJO DEL HORARIO
        // MOSTRAR LEYENDA Y LICENCIA DESPUÉS DE COMPLETAR LA TEMPORALIDAD
        const mostrarLeyendaLicencia =
            tercerBloqueCompleto &&
            dimensionesCompletas &&
            temporalidadCompleta &&
            (!requiereHorario || horarioFuncionamiento.value.trim() !== "");

        // MOSTRAR LEYENDA
        bloqueLeyenda.classList.toggle(
            "d-none",
            !mostrarLeyendaLicencia
        );

        // LA LEYENDA ES OBLIGATORIA SOLAMENTE CUANDO SE MUESTRA
        leyendaPub.required = mostrarLeyendaLicencia;

        // MOSTRAR LICENCIA DE FUNCIONAMIENTO
        bloqueLicenciaFuncionamiento.classList.toggle(
            "d-none",
            !mostrarLeyendaLicencia
        );


        controlarRequisitosEstructurales();

        controlarRequisitosElectricos();

        controlarRequisitosTemporales();

        controlarRequisitosEstructuralesViasLocales();

        controlarRequisitosElectricosViasLocales();



    }



    // GENERAR RESUMEN
    function generarResumen() {

        const ubicacion =
            ubicacionFisica.value === "OTROS"
                ? descripcionOtros.value.trim()
                : ubicacionFisica.value;

        const datos = [
            ["Número de solicitud", numeroExpediente.value],
            ["Fecha de expediente", fechaExpediente.value],
            ["Ubicación física", ubicacion],
            [
                "Tipología",
                tipologia.value === "OTROS"
                    ? descripcionTipologiaOtros.value.trim()
                    : tipologia.value
            ],
            [
                "Clasificación técnica",
                clasificacionTecnica.value === "OTROS"
                    ? descripcionClasificacionOtros.value.trim()
                    : clasificacionTecnica.value
            ],
            [
            "Estructura o marco",
            estructuraMarco.value === "OTROS"
                ? descripcionEstructuraOtros.value.trim()
                : estructuraMarco.value
            ],
            [
                "Material predominante",
                materialPredominante.value === "OTROS"
                    ? descripcionMaterialOtros.value.trim()
                    : materialPredominante.value
            ],
            ["Dirección", direccionGeografica.value],
            ["Zona urbana", zonaUrbana.value],
            ["Zonificación", zonificacion.value],
            ["Coordenadas", coordenadasPub?.value.trim()],
            ["Leyenda", leyendaPub?.value.trim()],
            ["Ubicación en el mapa", "Disponible para visualizar"]




        ];

        const resumen =
            document.getElementById("resumenSolicitud");

        resumen.innerHTML = "";

        datos.forEach(([titulo, valor]) => {

            const fila = document.createElement("div");

            fila.className =
                "d-flex justify-content-between border-bottom py-2 gap-3";

            const etiqueta = document.createElement("strong");
            etiqueta.textContent = titulo;

            const contenido = document.createElement("span");
            contenido.textContent = valor || "-";

            fila.appendChild(etiqueta);
            fila.appendChild(contenido);

            resumen.appendChild(fila);

        });

    }
    ////////////////////////////////////////////////////////////////////////////////



    // =====================================================
    // REGISTRAR SOLICITUD DE PUBLICIDAD
    // =====================================================

    const btnRegistrarSolicitud =
        document.getElementById("btnRegistrarSolicitud");

    let registrandoSolicitud = false;


    // =====================================================
    // RECOPILAR REQUISITOS PARA EL REGISTRO
    // =====================================================

    function agregarRequisitos(lista, grupo, contenedor, bloque = null) {

        // COMPROBAR QUE EL CONTENEDOR SEA UN ELEMENTO HTML
        if (!contenedor || typeof contenedor.querySelectorAll !== "function") {

            console.error(
                `Contenedor no válido para el grupo ${grupo}:`,
                contenedor
            );

            return;
        }

        // NO ENVIAR LOS REQUISITOS DE BLOQUES OCULTOS
        if (bloque && bloque.classList.contains("d-none")) {
            return;
        }

        // RECOPILAR CHECKBOXES
        const checkboxes = contenedor.querySelectorAll(
            'input[type="checkbox"]'
        );

        checkboxes.forEach(check => {

            lista.push({
                GrupoRequisitoPub: grupo,
                CodigoRequisitoPub: check.value,
                PresentadoPub: check.checked
            });

        });
    }


    // =====================================================
    // RECOPILAR TODOS LOS REQUISITOS APLICABLES
    // =====================================================

    function obtenerRequisitos() {

        const requisitos = [];

        // BIENES DE DOMINIO PRIVADO
        agregarRequisitos(
            requisitos,
            "BIENES_DOMINIO_PRIVADO",
            contenedorRequisitosBienesPrivado
        );

        // REQUISITOS TÉCNICOS ESTRUCTURALES
        agregarRequisitos(
            requisitos,
            "REQUISITOS_TECNICOS_ESTRUCTURALES",
            contenedorRequisitosEstructurales,
            bloqueRequisitosEstructurales
        );

        // REQUISITOS TÉCNICOS ELÉCTRICOS
        agregarRequisitos(
            requisitos,
            "REQUISITOS_TECNICOS_ELECTRICOS",
            contenedorRequisitosElectricos,
            bloqueRequisitosElectricos
        );

        // REQUISITOS TEMPORALES
        agregarRequisitos(
            requisitos,
            "REQUISITOS_TEMPORALES",
            contenedorRequisitosTemporales,
            bloqueRequisitosTemporales
        );

        // VÍAS LOCALES
        agregarRequisitos(
            requisitos,
            "VIAS_LOCALES",
            contenedorRequisitosViasLocales,
            bloqueViasLocales
        );

        // VÍAS LOCALES: ESTRUCTURALES
        agregarRequisitos(
            requisitos,
            "VIAS_LOCALES_ESTRUCTURALES",
            contenedorRequisitosEstructuralesViasLocales,
            bloqueRequisitosEstructuralesViasLocales
        );

        // VÍAS LOCALES: ELÉCTRICOS
        agregarRequisitos(
            requisitos,
            "VIAS_LOCALES_ELECTRICOS",
            contenedorRequisitosElectricosViasLocales,
            bloqueRequisitosElectricosViasLocales
        );

        return requisitos;
    }
   
    // =====================================================
    // MOSTRAR CONSTANCIA DE REGISTRO
    // =====================================================

    function mostrarConstanciaSolicitud(resultado) {

        // FORMATEAR FECHA Y HORA DE REGISTRO
        const fechaRegistro = resultado.fechaRegistroPub;

        if (!fechaRegistro) {
            throw new Error(
                "La solicitud se registró, pero no se recibió la fecha de registro."
            );
        }

        const fecha = new Date(fechaRegistro);

        const fechaFormateada = fecha.toLocaleDateString("es-PE", {
            day: "2-digit",
            month: "2-digit",
            year: "numeric",
            timeZone: "America/Lima"
        });

        const horaFormateada = fecha.toLocaleTimeString("es-PE", {
            hour: "2-digit",
            minute: "2-digit",
            second: "2-digit",
            hour12: false,
            timeZone: "America/Lima"
        });

        // RECUPERAR DATOS DEL SOLICITANTE
        const obtenerTexto = (id) =>
            document.getElementById(id)?.textContent.trim() || "-";

        // LLENAR DATOS DE LA CONSTANCIA
        document.getElementById("constanciaNumeroSolicitud").textContent =
            resultado.numeroSolicitudPub || "-";

        document.getElementById("constanciaFechaRegistro").textContent =
            `${fechaFormateada} - ${horaFormateada}`;

        document.getElementById("constanciaNumeroExpediente").textContent =
            numeroExpediente.value.trim() || "-";

        document.getElementById("constanciaFechaExpediente").textContent =
            fechaExpediente.value || "-";

        document.getElementById("constanciaTipoPersona").textContent =
            obtenerTexto("resultadoTipoPersona");

        document.getElementById("constanciaNombreSolicitante").textContent =
            obtenerTexto("resultadoNombreSolicitante");

        document.getElementById("constanciaDni").textContent =
            obtenerTexto("resultadoDniSolicitante");

        document.getElementById("constanciaCorreo").textContent =
            obtenerTexto("resultadoCorreoSolicitante");

        document.getElementById("constanciaRuc").textContent =
            obtenerTexto("resultadoRucSolicitante");

        document.getElementById("constanciaEmpresa").textContent =
            obtenerTexto("resultadoEmpresaSolicitante");

        document.getElementById("constanciaTelefono").textContent =
            obtenerTexto("resultadoTelefonoSolicitante");

        document.getElementById("constanciaDireccion").textContent =
            obtenerTexto("resultadoDireccionSolicitante");




        // OBTENER VALOR DE UN CAMPO DEL FORMULARIO
        const obtenerValorCampo = (id) => {
            const elemento = document.getElementById(id);

            if (!elemento) return "-";

            return elemento.value.trim() || "-";
        };

        // OBTENER VALOR CON DESCRIPCIÓN PARA LA OPCIÓN OTROS
        const obtenerValorConOtros = (idSelect, idDescripcion) => {
            const valor = obtenerValorCampo(idSelect);

            if (valor === "OTROS") {
                const descripcion = obtenerValorCampo(idDescripcion);

                return descripcion !== "-"
                    ? `OTROS: ${descripcion}`
                    : "OTROS";
            }

            return valor;
        };

        // OBTENER MEDIDAS CON UNIDAD
        const obtenerMedida = (id) => {
            const valor = obtenerValorCampo(id);

            return valor === "-" ? "-" : `${valor} m`;
        };



        // DATOS DEL ELEMENTO PUBLICITARIO

        document.getElementById("constanciaUbicacionFisica").textContent =
            obtenerValorConOtros(
                "ubicacionFisica",
                "descripcionUbicacionOtros"
            );

        document.getElementById("constanciaTipologia").textContent =
            obtenerValorConOtros(
                "tipologiaPublicidad",
                "descripcionTipologiaOtros"
            );

        document.getElementById("constanciaClasificacion").textContent =
            obtenerValorConOtros(
                "clasificacionTecnica",
                "descripcionClasificacionOtros"
            );

        document.getElementById("constanciaEstructura").textContent =
            obtenerValorConOtros(
                "estructuraMarco",
                "descripcionEstructuraOtros"
            );

        document.getElementById("constanciaMaterial").textContent =
            obtenerValorConOtros(
                "materialPredominante",
                "descripcionMaterialOtros"
            );

        document.getElementById("constanciaDireccionGeografica").textContent =
            obtenerValorCampo("direccionGeografica");

        document.getElementById("constanciaZonaUrbana").textContent =
            obtenerValorCampo("zonaUrbana");

        document.getElementById("constanciaZonificacion").textContent =
            obtenerValorCampo("zonificacion");

        document.getElementById("constanciaMedidaBase").textContent =
            obtenerMedida("medidaBase");

        document.getElementById("constanciaMedidaAltura").textContent =
            obtenerMedida("medidaAltura");

        document.getElementById("constanciaMedidaArea").textContent =
            obtenerValorCampo("medidaArea") === "-"
                ? "-"
                : `${obtenerValorCampo("medidaArea")} m²`;

        document.getElementById("constanciaNumeroCaras").textContent =
            obtenerValorCampo("numeroCaras");

        document.getElementById("constanciaTemporalidad").textContent =
            obtenerValorCampo("tipoTemporalidad");

        document.getElementById("constanciaFechaInicio").textContent =
            obtenerValorCampo("fechaInicioTemporalidad");

        document.getElementById("constanciaFechaFinal").textContent =
            obtenerValorCampo("fechaFinalTemporalidad");

        document.getElementById("constanciaHorario").textContent =
            obtenerValorCampo("horarioFuncionamiento");



        // OCULTAR FORMULARIO
        document.querySelector(".solicitud-publicidad").classList.add("d-none");

        // MOSTRAR CONSTANCIA
        document.getElementById("constanciaSolicitud").classList.remove("d-none");

        // DESPLAZAR AL INICIO DE LA CONSTANCIA
        window.scrollTo({
            top: 0,
            behavior: "smooth"
        });
    }


    // Evento del botón Registrar Solicitud
    if (btnRegistrarSolicitud) {

        btnRegistrarSolicitud.addEventListener("click", async function () {

            if (registrandoSolicitud) return;

            // VALIDAR SOLICITANTE
            const idSolicitante = Number(
                idSolicitanteSeleccionado.value
            );

            if (!idSolicitante || !Number.isInteger(idSolicitante)) {

                mostrarMensajeSolicitante(
                    "Primero debe buscar y seleccionar un solicitante.",
                    "warning"
                );

                return;
            }

            // VALIDAR EXPEDIENTE
            if (!numeroExpediente.value.trim()) {

                mostrarMensajeSolicitante(
                    "Ingrese el número de expediente.",
                    "warning"
                );

                mostrarEtapa(2);
                numeroExpediente.focus();

                return;
            }

            if (!fechaExpediente.value) {

                mostrarMensajeSolicitante(
                    "Ingrese la fecha del expediente.",
                    "warning"
                );

                mostrarEtapa(2);
                fechaExpediente.focus();

                return;
            }

            // OBTENER OPERADOR
            const operador = localStorage.getItem("loginNombre") || "";

            if (!operador.trim()) {

                mostrarMensajeSolicitante(
                    "No se pudo identificar al usuario. Inicie sesión nuevamente.",
                    "warning"
                );

                return;
            }

            // VALIDAR TEMPORALIDAD
            if (
                tipoTemporalidad.value === "TEMPORAL" &&
                (
                    !fechaInicioTemporalidad.value ||
                    !fechaFinalTemporalidad.value ||
                    fechaFinalTemporalidad.value < fechaInicioTemporalidad.value
                )
            ) {

                mostrarMensajeSolicitante(
                    "Verifique las fechas de inicio y finalización de la temporalidad.",
                    "warning"
                );

                mostrarEtapa(2);
                return;
            }

            // CONSTRUIR MODELO PARA EL BACKEND
            const model = {

                operador: operador.trim(),

                IdSolicitante: idSolicitante,

                NumeroExpedientePub: numeroExpediente.value.trim(),
                FechaExpedientePub: fechaExpediente.value,

                UbicacionFisicaPub: ubicacionFisica.value,
                DescripcionUbicacionOtrosPub:
                    descripcionOtros.value.trim() || null,

                TipologiaPublicidadPub: tipologia.value,
                DescripcionTipologiaOtrosPub:
                    descripcionTipologiaOtros.value.trim() || null,

                ClasificacionTecnicaPub: clasificacionTecnica.value,
                DescripcionClasificacionOtrosPub:
                    descripcionClasificacionOtros.value.trim() || null,

                EstructuraMarcoPub: estructuraMarco.value,
                DescripcionEstructuraOtrosPub:
                    descripcionEstructuraOtros.value.trim() || null,

                MaterialPredominantePub: materialPredominante.value,
                DescripcionMaterialOtrosPub:
                    descripcionMaterialOtros.value.trim() || null,

                DireccionGeograficaPub: direccionGeografica.value.trim(),
                ZonaUrbanaPub: zonaUrbana.value.trim(),
                ZonificacionPub: zonificacion.value.trim(),

                CoordenadasPub: coordenadasPub?.value.trim() || null,
                LeyendaPub: leyendaPub?.value.trim() || null,

                MedidaBasePub: Number(medidaBase.value),
                MedidaAlturaPub: Number(medidaAltura.value),
                NumeroCarasPub: parseInt(numeroCaras.value, 10),

                TipoTemporalidadPub: tipoTemporalidad.value,

                FechaInicioTemporalidadPub:
                    tipoTemporalidad.value === "TEMPORAL"
                        ? fechaInicioTemporalidad.value
                        : null,

                FechaFinalTemporalidadPub:
                    tipoTemporalidad.value === "TEMPORAL"
                        ? fechaFinalTemporalidad.value
                        : null,

                HorarioFuncionamientoPub:
                    horarioFuncionamiento.value.trim() || null,

                NumeroLicenciaPub:
                    numeroLicencia.value.trim() || null,

                AnioLicenciaPub:
                    anioLicencia.value.trim()
                        ? parseInt(anioLicencia.value, 10)
                        : null,

                DistritoLicenciaPub:
                    distritoLicencia.value.trim() || null,

                Requisitos: obtenerRequisitos()
            };


            // OBTENER TOKEN ANTIFORGERY
            const token = document.querySelector(
                'input[name="__RequestVerificationToken"]'
            )?.value;

            if (!token) {

                mostrarMensajeSolicitante(
                    "No se encontró el token de seguridad. Recargue la página.",
                    "error"
                );

                return;
            }


            // ENVIAR REGISTRO
            const textoOriginal = btnRegistrarSolicitud.innerHTML;

            try {

                registrandoSolicitud = true;
                btnRegistrarSolicitud.disabled = true;

                btnRegistrarSolicitud.innerHTML =
                    '<span class="spinner-border spinner-border-sm me-2"></span> Registrando...';

                const response = await fetch(
                    "/Publicidad/RegistrarSolicitud",
                    {
                        method: "POST",
                        headers: {
                            "Content-Type": "application/json",
                            "Accept": "application/json",
                            "RequestVerificationToken": token
                        },
                        credentials: "same-origin",
                        body: JSON.stringify(model)
                    }
                );

                const resultado = await response.json();

                console.log("RESPUESTA DEL REGISTRO:", resultado);
                console.log("FECHA DE REGISTRO:", resultado.fechaRegistroPub);

                if (!response.ok || !resultado.exito) {

                    throw new Error(
                        resultado.mensaje ||
                        "No se pudo registrar la solicitud."
                    );
                }


                // REGISTRO EXITOSO

                mostrarMensajeSolicitante(
                    "¡Solicitud registrada correctamente!",
                    "success"
                );

                // REGISTRO EXITOSO
                mostrarConstanciaSolicitud(resultado);

                // No limpiar el formulario automáticamente.

            } catch (error) {

                console.error(
                    "Error al registrar solicitud:",
                    error
                );

                mostrarMensajeSolicitante(
                    error.message || "Ocurrió un error al registrar la solicitud.",
                    "error"
                );

            } finally {

                registrandoSolicitud = false;
                btnRegistrarSolicitud.disabled = false;
                btnRegistrarSolicitud.innerHTML = textoOriginal;

            }

        });

    }



    // =====================================================
    // INICIALIZAR FORMULARIO
    // =====================================================

    async function inicializarFormulario() {

        try {

            // ESPERAR A QUE SE CARGUEN LOS REQUISITOS
            await cargarRequisitosCatalogo();

            // ACTUALIZAR CONTROLES Y VALIDACIONES
            actualizarContinuar();

            controlarViasLocales();

            validarRequisitosExpediente();

        } catch (error) {

            console.error(
                "No se pudo inicializar el catálogo de requisitos.",
                error
            );

            btnContinuarRequisitos.disabled = true;

        }

        // MOSTRAR LA ETAPA INICIAL
        mostrarEtapa(2);
    }

    inicializarFormulario();


});

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
