
using Microsoft.Data.SqlClient;
using SISLICBACK.Model.Publicidad;

namespace SISLICBACK.Services.Publicidad
{
    public class CatalogosService
    {
        private readonly IConfiguration _configuration;

        public CatalogosService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ObtenerConexion()
        {
            return _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión de Licencia.");
        }

        public async Task<List<CatalogosModel>> ListarTipoPersona()
        {
            var lista = new List<CatalogosModel>();

            string sql = @"
                SELECT
                    tipo_persona AS id,
                    desc_tipoPersona AS descripcion
                FROM [Autorizacion].[TipoPersona]
                ORDER BY tipo_persona;";

            await using var connection = new SqlConnection(ObtenerConexion());
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new CatalogosModel
                {
                    id = reader.GetInt32(reader.GetOrdinal("id")),
                    descripcion = reader.GetString(
                        reader.GetOrdinal("descripcion"))
                });
            }

            return lista;
        }

        public async Task<List<CatalogosModel>> ListarTipoDocumento()
        {
            var lista = new List<CatalogosModel>();

            string sql = @"
                SELECT
                    tipo_doc AS id,
                    desc_tipoDoc AS descripcion
                FROM [Autorizacion].[TipoDocumento]
                ORDER BY tipo_doc;";

            await using var connection = new SqlConnection(ObtenerConexion());
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new CatalogosModel
                {
                    id = reader.GetInt32(reader.GetOrdinal("id")),
                    descripcion = reader.GetString(
                        reader.GetOrdinal("descripcion"))
                });
            }

            return lista;
        }
    }
}
