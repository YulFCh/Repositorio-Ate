
using Microsoft.Data.SqlClient;
using SISLICBACK.Model.Publicidad;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace SISLICBACK.Services.Publicidad
{
    public class PersonaService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public PersonaService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task<(bool Exito, string Mensaje, int? Id)>
            RegistrarPersona(RegistroPersonaModel model, string operador)
        {
            // Normalizar datos
            string dni = model.nrodni.Trim();
            string apellidoPat = model.apellido_pat.Trim();
            string apellidoMat = model.apellido_mat.Trim();
            string nombres = model.nombres.Trim();

            string departamento = model.departamento.Trim();
            string provincia = model.provincia.Trim();
            string distrito = model.distrito.Trim();
            string direccion = model.direccion.Trim();
            string telefono = model.telefono.Trim();
            string correo = model.correo.Trim();

            string? ruc = model.nroruc?.Trim();
            string? partida = model.nropartida_e?.Trim();
            string? asiento = model.nroAsiento_sunarp?.Trim();
            string? empresa_denominacion = model.empresa_denominacion?.Trim();

            operador = operador.Trim();

            // Validaciones de persona jurídica
            if (model.tipo_persona == 2)
            {
                if (string.IsNullOrWhiteSpace(ruc) ||
                    string.IsNullOrWhiteSpace(partida) ||
                    string.IsNullOrWhiteSpace(asiento) ||
                    string.IsNullOrWhiteSpace(empresa_denominacion))
                {
                    return (false,
                        "Para persona jurídica debe ingresar RUC, denominación, partida electrónica y asiento SUNARP.",
                        null);
                }
            }

            // Validación de RUC para persona natural (opcional)
            if (model.tipo_persona == 1 &&
                !string.IsNullOrWhiteSpace(ruc) &&
                (ruc.Length != 11 || !ruc.All(char.IsDigit)))
            {
                return (false,
                    "El RUC de la persona natural debe contener exactamente 11 dígitos.",
                    null);
            }

            if (string.IsNullOrWhiteSpace(operador))
            {
                return (false, "No se pudo identificar al usuario que realiza el registro.", null);
            }

            string nombre = $"{apellidoPat} {apellidoMat} {nombres}";

            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException("No existe la cadena de conexión ConexionSQL.");


            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            await using var transaction =
                (SqlTransaction)await connection.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // Validar duplicidad
                string sqlValidacion = model.tipo_persona == 1
                    ? @"
        SELECT COUNT(1)
        FROM [Autorizacion].[Solicitante_AUT]
        WHERE tipo_persona = 1
          AND LTRIM(RTRIM(nrodni)) = @nrodni"
                    : @"
        SELECT COUNT(1)
        FROM [Autorizacion].[Solicitante_AUT]
        WHERE tipo_persona = 2
          AND LTRIM(RTRIM(nroruc)) = @nroruc
          AND LTRIM(RTRIM(nrodni)) = @nrodni";

                await using (var cmdValidacion =
                    new SqlCommand(sqlValidacion, connection, transaction))
                {
                    cmdValidacion.Parameters.Add("@nrodni",
                        SqlDbType.VarChar, 15).Value = dni;

                    if (model.tipo_persona == 2)
                    {
                        cmdValidacion.Parameters.Add("@nroruc",
                            SqlDbType.VarChar, 13).Value = ruc!;
                    }

                    int existe = Convert.ToInt32(
                        await cmdValidacion.ExecuteScalarAsync());

                    if (existe > 0)
                    {
                        await transaction.RollbackAsync();

                        return (false,
                            model.tipo_persona == 1
                                ? "El DNI ya se encuentra registrado como persona natural."
                                : "El representante ya se encuentra registrado para esta empresa.",
                            null);
                    }
                }

                // Insertar solicitante
                string sqlInsert = @"
                    INSERT INTO [Autorizacion].[Solicitante_AUT]
                    (
                        tipo_persona,
                        nrodni,
                        apellido_pat,
                        apellido_mat,
                        nombres,
                        nombre,
                        nropartida_e,
                        nroAsiento_sunarp,
                        nroruc,
                        empresa_denominacion,
                        departamento,
                        provincia,
                        distrito,
                        direccion,
                        telefono,
                        correo,
                        fecharegistro,
                        operador,
                        estado,
                        tipo_doc,
                        tipo_ingreso
                    )
                    VALUES
                    (
                        @tipo_persona,
                        @nrodni,
                        @apellido_pat,
                        @apellido_mat,
                        @nombres,
                        @nombre,
                        @nropartida_e,
                        @nroAsiento_sunarp,
                        @nroruc,
                        @empresa_denominacion,
                        @departamento,
                        @provincia,
                        @distrito,
                        @direccion,
                        @telefono,
                        @correo,
                        GETDATE(),
                        @operador,
                        1,
                        @tipo_doc,
                        2
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int idSolicitante;

                await using (var cmdInsert =
                    new SqlCommand(sqlInsert, connection, transaction))
                {
                    cmdInsert.Parameters.Add("@tipo_persona",
                        SqlDbType.Int).Value = model.tipo_persona;

                    cmdInsert.Parameters.Add("@nrodni",
                        SqlDbType.VarChar, 15).Value = dni;

                    cmdInsert.Parameters.Add("@apellido_pat",
                        SqlDbType.VarChar, 100).Value = apellidoPat;

                    cmdInsert.Parameters.Add("@apellido_mat",
                        SqlDbType.VarChar, 100).Value = apellidoMat;

                    cmdInsert.Parameters.Add("@nombres",
                        SqlDbType.VarChar, 100).Value = nombres;

                    cmdInsert.Parameters.Add("@nombre",
                        SqlDbType.VarChar, -1).Value = nombre;

                    cmdInsert.Parameters.Add("@nropartida_e",
                        SqlDbType.VarChar, 100).Value =
                        (object?)partida ?? DBNull.Value;

                    cmdInsert.Parameters.Add("@nroAsiento_sunarp",
                        SqlDbType.VarChar, 100).Value =
                        (object?)asiento ?? DBNull.Value;

                    cmdInsert.Parameters.Add("@nroruc",
                        SqlDbType.VarChar, 13).Value =
                        (object?)ruc ?? DBNull.Value;

                    cmdInsert.Parameters.Add("@empresa_denominacion",
                        SqlDbType.VarChar, -1).Value =
                        (object?)empresa_denominacion ?? DBNull.Value;

                    cmdInsert.Parameters.Add("@departamento",
                        SqlDbType.VarChar, 100).Value = departamento;

                    cmdInsert.Parameters.Add("@provincia",
                        SqlDbType.VarChar, 100).Value = provincia;

                    cmdInsert.Parameters.Add("@distrito",
                        SqlDbType.VarChar, 100).Value = distrito;

                    cmdInsert.Parameters.Add("@direccion",
                        SqlDbType.VarChar, -1).Value = direccion;

                    cmdInsert.Parameters.Add("@telefono",
                        SqlDbType.VarChar, 60).Value = telefono;

                    cmdInsert.Parameters.Add("@correo",
                        SqlDbType.VarChar, 50).Value = correo;

                    cmdInsert.Parameters.Add("@operador",
                        SqlDbType.VarChar, 100).Value = operador;

                    cmdInsert.Parameters.Add("@tipo_doc",
                        SqlDbType.Int).Value = model.tipo_doc;

                    idSolicitante = Convert.ToInt32(
                        await cmdInsert.ExecuteScalarAsync());
                }

                await transaction.CommitAsync();

                return (true,
                    "Solicitante registrado correctamente.",
                    idSolicitante);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }





        private async Task<XDocument> ConsultarSunatSoap(
    string operacion,
    string ruc)
        {
            string endpoint = _configuration["ApiPide:Sunat:SoapUrl"]
                ?? throw new InvalidOperationException("No está configurado SoapUrl.");

            string rucSeguro = System.Security.SecurityElement.Escape(ruc)!;

            string soap = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soapenv:Envelope
    xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/""
    xmlns:ser=""http://service.consultaruc.registro.servicio2.sunat.gob.pe"">
    <soapenv:Header/>
    <soapenv:Body>
        <ser:{operacion}>
            <numruc>{rucSeguro}</numruc>
        </ser:{operacion}>
    </soapenv:Body>
</soapenv:Envelope>";

            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);

            request.Content = new StringContent(
                soap,
                Encoding.UTF8,
                "text/xml");

            request.Headers.TryAddWithoutValidation(
                "SOAPAction",
                operacion);

            using var response = await _httpClient.SendAsync(request);

            string contenido = await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();

            var documento = XDocument.Parse(contenido);

            var fault = documento.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "Fault");

            if (fault != null)
                throw new Exception(fault.Value);

            return documento;
        }

        private static string? ObtenerValor(XElement elemento, string nombre)
        {
            return elemento.Elements()
                .FirstOrDefault(x => x.Name.LocalName == nombre)?
                .Value.Trim();
        }


        public async Task<ConsultaRucModel> ConsultarRuc(string ruc)
        {
            // 1. Representantes legales
            var xmlRepresentantes = await ConsultarSunatSoap("getRepLegales", ruc);

            var representantes = xmlRepresentantes.Descendants()
                .Where(x => x.Name.LocalName == "multiRef")
                .Select(x => new RepresentanteLegalModel
                {
                    rso_nombre = ObtenerValor(x, "rso_nombre"),
                    desc_docide = ObtenerValor(x, "desc_docide"),
                    rso_nrodoc = ObtenerValor(x, "rso_nrodoc")
                })
                .Where(x => !string.IsNullOrWhiteSpace(x.rso_nombre))
                .ToList();

            // 2. Datos registrales
            var xmlRegistrales = await ConsultarSunatSoap("getDatosT1144", ruc);

            var registrales = xmlRegistrales.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "multiRef");

            // 3. Datos principales
            var xmlPrincipales = await ConsultarSunatSoap("getDatosPrincipales", ruc);

            var principales = xmlPrincipales.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "multiRef");


            string? valorActivo = ObtenerValor(
                principales ?? new XElement("empty"), "esActivo");

            // Obtener denominación o razón social
            string? denominacion = ObtenerValor(
                principales ?? new XElement("empty"), "ddp_nombre");


            bool.TryParse(valorActivo, out bool activo);

            // 4. Respuesta consolidada
            return new ConsultaRucModel
            {
                Ruc = ruc,

                ddp_nombre = denominacion,

                Representantes = representantes,

                des_parreg = ObtenerValor(
                    registrales ?? new XElement("empty"), "des_parreg"),

                des_asiento = ObtenerValor(
                    registrales ?? new XElement("empty"), "des_asiento"),

                esActivo = activo
            };
        }




        public async Task<ConsultaDniModel?> ConsultarDni(string dni)
        {
            string url = _configuration["ApiPide:Reniec:Url"]!;

            string dniUsuario = _configuration["ApiPide:Reniec:DniUsuario"]!;
            string rucUsuario = _configuration["ApiPide:Reniec:RucUsuario"]!;
            string password = _configuration["ApiPide:Reniec:Password"]!;

            var parametros = new Dictionary<string, string>
            {
                ["nuDniConsulta"] = dni,
                ["nuDniUsuario"] = dniUsuario,
                ["nuRucUsuario"] = rucUsuario,
                ["password"] = password,
                ["out"] = "json"
            };

            string query = string.Join("&", parametros.Select(p =>
                $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));

            using var response = await _httpClient.GetAsync($"{url}?{query}");

            string contenido = await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();

            using var documento = JsonDocument.Parse(contenido);

            var datosPersona = documento.RootElement
                .GetProperty("consultarResponse")
                .GetProperty("return")
                .GetProperty("datosPersona");

            return JsonSerializer.Deserialize<ConsultaDniModel>(
                datosPersona.GetRawText()
            );
        }



        public async Task<List<VerPersonasModel>> ListarRegistros()
        {
            var lista = new List<VerPersonasModel>();

            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            string sql = @"
        SELECT
            nombre,
            nrodni,
            correo,
            telefono,
            nroruc,
            direccion,

            CASE tipo_persona
                WHEN 1 THEN 'PERSONA NATURAL'
                WHEN 2 THEN 'PERSONA JURÍDICA'
                ELSE 'NO IDENTIFICADO'
            END AS tipo_persona,

            CASE tipo_doc
                WHEN 1 THEN 'DNI'
                WHEN 2 THEN 'CARNÉ DE EXTRANJERÍA'
                WHEN 3 THEN 'PASAPORTE'
                WHEN 4 THEN 'RUC'
                ELSE 'NO IDENTIFICADO'
            END AS tipo_doc,

            nropartida_e,
            nroAsiento_sunarp,
            empresa_denominacion,
            operador,
            fecharegistro

        FROM [Autorizacion].[Solicitante_AUT]
        WHERE tipo_ingreso = 2
        ORDER BY fecharegistro DESC;";

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new VerPersonasModel
                {
                    nombre = reader["nombre"]?.ToString() ?? "",
                    nrodni = reader["nrodni"]?.ToString() ?? "",
                    correo = reader["correo"]?.ToString() ?? "",
                    telefono = reader["telefono"]?.ToString() ?? "",
                    nroruc = reader["nroruc"]?.ToString() ?? "",
                    direccion = reader["direccion"]?.ToString() ?? "",
                    tipo_persona = reader["tipo_persona"]?.ToString() ?? "",
                    tipo_doc = reader["tipo_doc"]?.ToString() ?? "",
                    nropartida_e = reader["nropartida_e"]?.ToString() ?? "",
                    nroAsiento_sunarp = reader["nroAsiento_sunarp"]?.ToString() ?? "",
                    empresa_denominacion = reader["empresa_denominacion"]?.ToString() ?? "",
                    operador = reader["operador"]?.ToString() ?? "",
                    fecharegistro = reader["fecharegistro"] == DBNull.Value
                        ? DateTime.MinValue
                        : Convert.ToDateTime(reader["fecharegistro"])
                });
            }

            return lista;
        }


        public async Task<List<VerPersonasModel>> BuscarRegistros(
            string? dni,
            string? ruc,
            string? nombrePersona,
            string? nombreEmpresa)
        {
            var lista = new List<VerPersonasModel>();

            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            string sql = @"
        SELECT
            idSolicitante,
            nombre,
            nrodni,
            correo,
            telefono,
            nroruc,
            direccion,

            CASE tipo_persona
                WHEN 1 THEN 'PERSONA NATURAL'
                WHEN 2 THEN 'PERSONA JURÍDICA'
                ELSE 'NO IDENTIFICADO'
            END AS tipo_persona,

            CASE tipo_doc
                WHEN 1 THEN 'DNI'
                WHEN 2 THEN 'CARNÉ DE EXTRANJERÍA'
                WHEN 3 THEN 'PASAPORTE'
                WHEN 4 THEN 'RUC'
                ELSE 'NO IDENTIFICADO'
            END AS tipo_doc,

            nropartida_e,
            nroAsiento_sunarp,
            empresa_denominacion,
            operador,
            fecharegistro

        FROM [Autorizacion].[Solicitante_AUT]

        WHERE tipo_ingreso = 2

          AND (@dni IS NULL OR nrodni LIKE '%' + @dni + '%')

          AND (@ruc IS NULL OR nroruc LIKE '%' + @ruc + '%')

          AND (@nombrePersona IS NULL OR nombre LIKE '%' + @nombrePersona + '%')

          AND (@nombreEmpresa IS NULL OR empresa_denominacion LIKE '%' + @nombreEmpresa + '%')

        ORDER BY fecharegistro DESC;";

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@dni", SqlDbType.VarChar, 15).Value =
                string.IsNullOrWhiteSpace(dni) ? DBNull.Value : dni.Trim();

            command.Parameters.Add("@ruc", SqlDbType.VarChar, 13).Value =
                string.IsNullOrWhiteSpace(ruc) ? DBNull.Value : ruc.Trim();

            command.Parameters.Add("@nombrePersona", SqlDbType.VarChar, 200).Value =
                string.IsNullOrWhiteSpace(nombrePersona) ? DBNull.Value : nombrePersona.Trim();

            command.Parameters.Add("@nombreEmpresa", SqlDbType.VarChar, 500).Value =
                string.IsNullOrWhiteSpace(nombreEmpresa) ? DBNull.Value : nombreEmpresa.Trim();

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new VerPersonasModel
                {
                    IdSolicitante = Convert.ToInt32(reader["idSolicitante"]),
                    nombre = reader["nombre"]?.ToString() ?? "",
                    nrodni = reader["nrodni"]?.ToString() ?? "",
                    correo = reader["correo"]?.ToString() ?? "",
                    telefono = reader["telefono"]?.ToString() ?? "",
                    nroruc = reader["nroruc"]?.ToString() ?? "",
                    direccion = reader["direccion"]?.ToString() ?? "",
                    tipo_persona = reader["tipo_persona"]?.ToString() ?? "",
                    tipo_doc = reader["tipo_doc"]?.ToString() ?? "",
                    nropartida_e = reader["nropartida_e"]?.ToString() ?? "",
                    nroAsiento_sunarp = reader["nroAsiento_sunarp"]?.ToString() ?? "",
                    empresa_denominacion = reader["empresa_denominacion"]?.ToString() ?? "",
                    operador = reader["operador"]?.ToString() ?? "",
                    fecharegistro = reader["fecharegistro"] == DBNull.Value
                        ? DateTime.MinValue
                        : Convert.ToDateTime(reader["fecharegistro"])
                });
            }

            return lista;
        }


    }
}
