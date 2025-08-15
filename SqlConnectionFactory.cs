namespace ASP.NET_6_CORE_WEB_API_REST
{
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;

    public class SqlConnectionFactory
    {
        // Almacenar la cadena de conexión
        private readonly string _connectionString;

        // Constructor que recibe la configuración (appsettings.json)
        public SqlConnectionFactory(IConfiguration configuration)
        {
            // Obtener la cadena de conexión desde la configuración
            _connectionString = configuration.GetConnectionString("conectarse");
        }

        // Método para crear y abrir una conexión a la base de datos
        public IDbConnection CreateConnection()
        {
            // Crear una nueva conexión SQL
            var connection = new SqlConnection(_connectionString);

            // Abrir la conexión
            connection.Open();

            // Devolver la conexión abierta
            return connection;
        }
    }
}